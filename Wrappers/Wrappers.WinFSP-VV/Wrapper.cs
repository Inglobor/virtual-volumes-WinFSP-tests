using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using System.Runtime.Loader;
using System.Runtime.Versioning;

using WW.VV.Adapters.WinFSP;
using WW.VV.Adapters.WinFSP.Loader;
using WW.VV.Common.Paths;
using WW.VV.Core;
using WW.VV.Layers.Factory;
using WW.VV.Wrappers.NTFS;
using WW.VV.Wrappers.VV;

namespace WW.VV.Wrappers.WinFSP_VV
{
    [SupportedOSPlatform("windows")]

    public class WinFSP_VVFileSystemWrapper : WindowsFileSystemWrapperBase
    {
        private Adapter m_Adapter;

        public override string ID => "WinFSP";

        /// <summary>
        /// Creates a WinFSP wrapper on top of VV one.
        /// </summary>
        public static WinFSP_VVFileSystemWrapper Create(VvApiContentAdapter baseWrapper, string suffix, object? tag = null, ILogger? logger = null)
        {
            Resolver pseudoResolver = new();

            pseudoResolver.BindLoadContext(AssemblyLoadContext.Default);

            var contents = baseWrapper.Decompose();
            var wrapper = new WinFSP_VVFileSystemWrapper(suffix, contents.Volume, contents.ObjectNameProvider, logger, tag ?? baseWrapper.Tag);

            //wrapper.WaitForInit();

            return wrapper;
        }

        //private void WaitForInit()
        //{
        //    while (true)
        //    {
        //        int res = GetVolumeInformation(out string _);

        //        if (res == 0)
        //        {
        //            return;
        //        }

        //        if (res == 995)
        //        {
        //            Thread.Yield();
        //        }
        //        else
        //        {
        //            System.Diagnostics.Debugger.Break();
        //        }
        //    }
        //}

        private readonly static string TempPathRoot = Path.GetTempPath();

        public WinFSP_VVFileSystemWrapper(string testSpaceRootSuffix, WW.VV.Adapters.Common.IAdapterVolume volume, IObjectNameProvider objectNameProvider, ILogger? logger, object? tag = null) :
            base($"{TempPathRoot}VV_Debug\\WinFSP{testSpaceRootSuffix}", tag, logger: logger)
        {
            Logger.LogInformation("WinFSP volume: initializing...");

            System.Diagnostics.Debug.Assert(testSpaceRootSuffix != null);

            m_Adapter = new Adapter(m_TestSpaceRoot, volume, objectNameProvider, new DummyLoggerFactory(Logger));
            m_Adapter.AdapterFailure += OnAdapterFailure;

            Logger.LogInformation("WinFSP volume: adapter initializing...");

            m_Adapter.WaitForInit();

            Logger.LogInformation("WinFSP volume: initialized.");
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Logger.LogInformation("WinFSP volume: disposing...");

                m_Adapter.AdapterFailure -= OnAdapterFailure;
                m_Adapter?.Dispose();
                m_Adapter = null!;

                Logger.LogInformation("WinFSP volume: adapter disposed.");
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// <see cref="WindowsFileSystemWrapperBase.Restart"/>
        /// </summary>
        /// <remarks>
        /// Implemented by shutting down the WinFSP volume completely, serializing internal VV volume, deserializing it again, and creating new WinFSP volume around it.
        /// </remarks>
        public override void Restart()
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
                UseCache = this.m_Adapter.VV_UseCache,
                CacheSize = m_Adapter.VV_MaximumCacheSize,
                StorePath = m_Adapter.VV_StorePath,
                VolumeConfig = m_Adapter.GetVolumeConfiguration()
            };
        }
    }

    class DummyLoggerFactory(ILogger logger) : ILoggerFactory
    {
        public void AddProvider(ILoggerProvider provider)
        {
        }

        public ILogger CreateLogger(string categoryName)
        {
            return logger;
        }

        public void Dispose()
        {
        }
    }

    // TODO: Just a hack
    public class RestartSettings
    {
        public bool UseCache { get; set; }
        public uint CacheSize { get; set; }
        public string StorePath { get; set; }
        public WW.VV.Common.Configuration.Volume VolumeConfig { get; set; }
    }
}