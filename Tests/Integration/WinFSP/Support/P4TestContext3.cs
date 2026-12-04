using Microsoft.Extensions.Logging;

using WW.VV.Api.Factories;
using WW.VV.Api.InProc;
using WW.VV.Api.Tests.Factories;
using WW.VV.Common.Cache2;
using WW.VV.Content.Perforce.ContentServer;
using WW.VV.Core;
using WW.VV.Tests.Common;
using WW.VV.Wrappers.Common;

using WW.VV.Adapters.WinFSP.API;
using WW.VV.Wrappers.WinFSP_VV;

namespace WW.VV.Tests.Integration.Default.Support
{
    class P4TestContext3 : TestContextBase
    {
        private readonly IFileSystemWrapper m_FileSystemWrapper;
        private ILowLevelContentServer m_ContentServer;
        private Cache m_Cache;

        private bool m_AllowSerialize = true;

        // private const string P4ServerUrl = Constants.LocalP4Server;
        // private const string P4User = "vv-test";
        private const string P4ServerUrl = "lk-srv-nuc:1660";
        private const string P4User = "lobo";

        public P4TestContext3(ILogger logger, bool asyncContentSource, bool allowNodeQueries, bool allowDeserialize, UnbufferedDiskContentCache2 p4ImageCache, bool RequireCachedContent, bool useShortMountPath = false)
        {
            m_Cache = new(new WW.VV.Common.Configuration.Cache() { BlockCount = 256 * 1024 }, logger);
            m_ContentServer = new ContentServerBuilder()
                .UseContentRoot($"{WW.VV.Layers.PerforceMirror.Tests.Constants.TestContentRoot}\\Cs\\Root")
                .UseRequireCachedContent(RequireCachedContent)
                .UseAllowNodeQueries(allowNodeQueries)
                .UseAllowDeserialize(allowDeserialize)
                .UseP4ImageCache(p4ImageCache)
                // .UseSubTreeAtChangeListContentSource(P4ServerUrl, P4User, "//unreal_engine/ops", 10000)
                .Build();

            if (allowDeserialize)
            {
                m_ContentServer.TryDeserialize();
            }

            string mountPath = $"{Path.GetTempPath()}VV_Debug\\WinFSP{TestCaseBase.GetTestSpecificPath()}";

            if (useShortMountPath)
            {
                mountPath = $"c:\\tmx{TestCaseBase.GetTestSpecificPath()}";
            }

            var builder = InProcVolumeBuilder.CreateBuilder();

            builder
                .WithWinFspPluginAdapter()
                .UseWinFSPAdapter();

            builder
                .UseContentServer(m_ContentServer)
                //.WithCacheBlockCount(256 * 1024)
                .WithCache(m_Cache)
                .WithEmptyLocalLayer()
                .WithP4Credentials(P4ServerUrl, P4User, null)
                .WithPerforceMirrorLayer("cfg1", "//unreal_engine/ops", 10000)
                .WithMountPath(mountPath)
                .UseRequireCachedContent(RequireCachedContent)
                .WithServerInformationSource(P4ServerUrl, P4User)
                .UseAllowDeserialize(allowDeserialize);

            builder
                .UseP4ImageCache(p4ImageCache)
                .UseSubTreeAtChangeListContentSource(P4ServerUrl, P4User, "//unreal_engine/ops", 10000)
                .WithTestCaseStorageRoot()
                .WithLogger(logger);

            var volume = builder.BuildVolume();

            m_FileSystemWrapper = Wrappers.WinFSP_VV.WindowsVolumeFileSystemWrapper.Create(volume, logger);
        }

        public override IFileSystemWrapper GetFileSystem()
        {
            return m_FileSystemWrapper;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (m_AllowSerialize)
                {
                    m_ContentServer.Serialize();
                }

                m_FileSystemWrapper.Dispose();
                m_ContentServer.Dispose();
                m_Cache.Dispose();
            }
        }

        internal void WaitForInit()
        {
            // m_ContentServer?.WaitForPendingSourceConstructions();
        }
    }
}
