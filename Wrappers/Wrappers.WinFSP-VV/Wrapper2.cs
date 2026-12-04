using Microsoft.Extensions.Logging;

using System.Runtime.Loader;
using System.Runtime.Versioning;

using WW.VV.Adapters.WinFSP;
using WW.VV.Adapters.WinFSP.Loader;
using WW.VV.Api.InProc;
using WW.VV.Common.Paths;
using WW.VV.Core;
using WW.VV.Layers.Factory;
using WW.VV.Tests.Common;
using WW.VV.Wrappers.Common;
using WW.VV.Wrappers.VV;

namespace WW.VV.Wrappers.WinFSP_VV
{
    [SupportedOSPlatform("windows")]
    public class WinFSP_VVFileSystemWrapper2 : Tmp_ContentLayer, IDisposable
    {
        private Adapter m_Adapter;

        // public override string ID => "WinFSP";
        protected readonly string m_TestSpaceRoot;

        public string Root => m_TestSpaceRoot;

        public virtual string ID => "NTFS-base";

        public object? Tag { get; private set; }

        public ILogger Logger { get; init; }

        private readonly string? m_RestartStoragePath;
        private readonly Cache? m_RestartCache;

        /// <summary>
        /// Creates a WinFSP wrapper on top of VV one.
        /// </summary>
        public static WinFSP_VVFileSystemWrapper2 Create(VvFileSystemWrapper baseWrapper, string suffix, object? tag = null, ILogger? logger = null)
        {
            Resolver pseudoResolver = new();

            pseudoResolver.BindLoadContext(AssemblyLoadContext.Default);

            var contents = baseWrapper.Decompose();
            var wrapper = new WinFSP_VVFileSystemWrapper2(suffix, contents.Volume, contents.ObjectNameProvider, logger, tag ?? baseWrapper.Tag, storagePath: baseWrapper.StorePath, cache: contents.Cache);

            //wrapper.WaitForInit();

            return wrapper;
        }
        public static WinFSP_VVFileSystemWrapper2 Create(VvApiContentAdapter baseWrapper, string suffix, object? tag = null, ILogger? logger = null)
        {
            Resolver pseudoResolver = new();

            pseudoResolver.BindLoadContext(AssemblyLoadContext.Default);

            var contents = baseWrapper.Decompose();
            var wrapper = new WinFSP_VVFileSystemWrapper2(suffix, contents.Volume, contents.ObjectNameProvider, logger, tag ?? baseWrapper.Tag, storagePath: baseWrapper.StoragePath, cache: contents.Cache);

            //wrapper.WaitForInit();

            return wrapper;
        }

        private readonly static string TempPathRoot = Path.GetTempPath();

        public WinFSP_VVFileSystemWrapper2(string testSpaceRootSuffix, WW.VV.Adapters.Common.IAdapterVolume volume, IObjectNameProvider objectNameProvider, ILogger? logger, object? tag = null, string? storagePath = null, Cache? cache = null)
        {
            Logger = logger ?? Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance;
            m_TestSpaceRoot = $"{TempPathRoot}VV_Debug\\WinFSP{testSpaceRootSuffix}";

            m_RestartCache = cache;
            m_RestartStoragePath = storagePath;

            if (true)
            {
                DeleteTestRoot();
            }

            Tag = tag;


            Logger.LogInformation("WinFSP volume: initializing...");

            System.Diagnostics.Debug.Assert(testSpaceRootSuffix != null);

            m_Adapter = new Adapter(m_TestSpaceRoot, volume, objectNameProvider, new DummyLoggerFactory(Logger));
            m_Adapter.AdapterFailure += OnAdapterFailure;

            Logger.LogInformation("WinFSP volume: adapter initializing...");

            m_Adapter.WaitForInit();

            Logger.LogInformation("WinFSP volume: initialized.");
        }


        public event IFileSystemWrapper.WrapperFailureDelegate WrapperFailure;

        protected void OnAdapterFailure(string message)
        {
            WrapperFailure?.Invoke($"Inner component failed: '{message}'");
        }


        protected void DeleteTestRoot()
        {
            if (Directory.Exists(m_TestSpaceRoot))
            {
                DirectoryInfo info = new(m_TestSpaceRoot);

                if (info.Attributes.HasFlag(FileAttributes.ReparsePoint))
                {
                    info.Delete();
                }
                else
                {
                    try
                    {
                        foreach (var file in Directory.EnumerateFiles(m_TestSpaceRoot, String.Empty, SearchOption.AllDirectories))
                        {
                            File.SetAttributes(file, FileAttributes.Normal);
                        }
                    }
                    catch (DirectoryNotFoundException)
                    {
                    }

                    Directory.Delete(m_TestSpaceRoot, true);
                }
            }
        }


        protected bool m_DisposedValue;

        ~WinFSP_VVFileSystemWrapper2()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: false);
        }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }


        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Logger.LogInformation("WinFSP volume: disposing...");

                m_Adapter.AdapterFailure -= OnAdapterFailure;
                m_Adapter?.Dispose();
                m_Adapter = null!;

                Logger.LogInformation("WinFSP volume: adapter disposed.");
            }

            // base.Dispose(disposing);
        }

        /// <summary>
        /// <see cref="WindowsFileSystemWrapperBase.Restart"/>
        /// </summary>
        /// <remarks>
        /// Implemented by shutting down the WinFSP volume completely, serializing internal VV volume, deserializing it again, and creating new WinFSP volume around it.
        /// </remarks>
        public void Restart()
        {
            //Thread.Sleep(10000);

            var settings = GetRestartSettings();

            ILogger? logger = m_Adapter.Logger;

            Stop();
            StartFromSettings(settings, logger);
        }

        public void Stop()
        {
            m_Adapter.AdapterFailure -= OnAdapterFailure;
            m_Adapter.Dispose();
            m_Adapter = null!;
        }

        public void StartFromSettings(RestartSettings settings, ILogger logger)
        {
            Cache newCache = (settings.UseCache ? new(new WW.VV.Common.Configuration.Cache() { BlockCount = settings.CacheSize }, logger) : new(new WW.VV.Common.Configuration.Cache() { BlockCount = 128 }, logger));
            var objectNameProvider = new DefaultObjectNameProvider();

            WW.VV.Core.Stores.OnDemandStore newStore = new(settings.StorePath, fromScratch: false);

            using var factory = new LayerFactory();

            factory.RegisterFactory(new WW.VV.Layers.Perforce.Workspace.Factory());

            var volume = new Volume(settings.VolumeConfig, objectNameProvider, newCache, newStore, logger);

            volume.Initialize(settings.VolumeConfig, factory);

            m_Adapter = new(m_TestSpaceRoot, volume, objectNameProvider, new DummyLoggerFactory(logger));
            m_Adapter.AdapterFailure += OnAdapterFailure;
            m_Adapter.WaitForInit();
        }

        public RestartSettings GetRestartSettings()
        {
            return new RestartSettings()
            {
                UseCache = m_RestartCache != null,
                CacheSize = m_RestartCache?.MaximumCacheSize ?? 4 * 1024,
                StorePath = m_RestartStoragePath ?? "",
                VolumeConfig = m_Adapter.GetVolumeConfiguration()
            };
        }
    }

    public static class VolumeBuilderTestingExtensions
    {
        [SupportedOSPlatform("windows")]
        public static IInProcVolumeBuilder WithWinFspPluginAdapter(this IInProcVolumeBuilder instance)
        {
            // string path = Path.Combine(TestCaseBase.GetSolutionRootDirectory(), "Artifacts", "Server", "Plugins", "Adapters");
            var adapter = new WW.VV.Core.Plugins.Adapters.Manager(new Microsoft.Extensions.Logging.Abstractions.NullLogger<WW.VV.Core.Plugins.Adapters.Manager>(), String.Empty);

            adapter.RegisterAdapter(new WW.VV.Adapters.WinFSP.Loader.Resolver());

            return instance.UseAdapterManager(adapter);
        }
    }
}