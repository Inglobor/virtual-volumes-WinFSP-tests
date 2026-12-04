using Microsoft.Extensions.Logging;

using Perforce.P4;

using WW.VV.Api.Factories;
using WW.VV.Api.InProc;
using WW.VV.Api.Tests.Factories;
using WW.VV.Common.Cache2;
using WW.VV.Content.Perforce.Api.Managed;
using WW.VV.Content.Perforce.Api.Managed.Sources;
using WW.VV.Content.Perforce.ContentServer;
using WW.VV.Core;
using WW.VV.Layers.Perforce.Workspace;
using WW.VV.Tests.Common;
using WW.VV.Wrappers.Common;

using WW.VV.Adapters.WinFSP.API;
using WW.VV.Wrappers.WinFSP_VV;


namespace WW.VV.Tests.Integration.WinFSP.Support
{
    class P4WorkspaceTestContext : TestContextBase
    {
        private readonly IFileSystemWrapper m_FileSystemWrapper;
        private readonly ILowLevelContentServer m_ContentServer;
        private readonly Cache m_Cache;
        private readonly Adapters.Common.IVirtualVolume m_Volume;

        private readonly bool m_AllowSerialize = true;

        // private const string P4ServerUrl = Constants.LocalP4Server;
        // private const string P4User = "vv-test";
        private const string P4ServerUrl = "lk-srv-nuc:1660";
        private const string P4User = "lobo";

        private readonly string m_ClientName;

        public virtual object? GetObject(string? tag)
        {
            return m_Volume;
        }

        public P4WorkspaceTestContext(ILogger logger, bool _, bool allowNodeQueries, bool allowDeserialize, IUnbufferedDiskContentCache2? p4ImageCache, bool RequireCachedContent, bool useShortMountPath = false, string workspaceLayerPrefix = "")
        {
            string mountPath = $"{Path.GetTempPath()}VV_Debug\\WinFSP{TestCaseBase.GetTestSpecificPath()}";

            // Create P4 workspace
            string workspaceRoot = Path.Combine(mountPath, workspaceLayerPrefix);

            m_ClientName = Guid.NewGuid().ToString();
            CreateP4Client(workspaceRoot);

            // Use the workspace as a layer here
            m_Cache = new(new VV.Common.Configuration.Cache() { BlockCount = 256 * 1024 }, logger);

            var csBuilder = new ContentServerBuilder()
                .UseContentRoot($"{WW.VV.Layers.PerforceMirror.Tests.Constants.TestContentRoot}\\Cs\\Root")
                .UseRequireCachedContent(RequireCachedContent)
                .UseAllowNodeQueries(allowNodeQueries)
                .UseAllowDeserialize(allowDeserialize);

            if (p4ImageCache != null)
            {
                csBuilder.UseP4ImageCache(p4ImageCache);
            }

            m_ContentServer = csBuilder.Build();

            if (allowDeserialize)
            {
                m_ContentServer.TryDeserialize();
            }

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
                // TODO: prefix below is subject to be customizeable
                .WithPerforceWorkspaceLayer(new(P4ServerUrl, P4User, null), m_ClientName, "ws", workspacePrefix: null)
                .WithMountPath(mountPath)
                .UseRequireCachedContent(RequireCachedContent)
                .WithServerInformationSource(P4ServerUrl, P4User)
                .UseAllowDeserialize(allowDeserialize);
            builder
                .UseP4ImageCache(p4ImageCache)
                // .UseSubTreeAtChangeListContentSource(P4ServerUrl, P4User, "//unreal_engine/ops", 10000)
                // .WithPerforceWorkspaceContentSource(P4ServerUrl, P4User, m_ClientName, tickets: null)
                .WithTestCaseStorageRoot()
                .WithLogger(logger);

            m_Volume = builder.BuildVolume();
            m_FileSystemWrapper = Wrappers.WinFSP_VV.WindowsVolumeFileSystemWrapper.Create(m_Volume, logger);
        }

        private void CreateP4Client(string workspaceRoot)
        {
            ServerAddress address = new(P4ServerUrl);
            Server server = new(address);
            using Repository repository = new(server);

            Connection connection = repository.Connection;

            connection.UserName = P4User;
            connection.Connect(null);

            Client newClient = new()
            {
                ClientType = ClientType.writeable,
                Name = m_ClientName,
                Stream = "//unreal_engine/ops",
                Root = workspaceRoot,
                OwnerName = P4User
            };

            newClient.Initialize(connection);
            connection.SetClient(m_ClientName);

            repository.CreateClient(newClient);

            // Sync it to depot path head
            newClient.SyncFiles(new Options(SyncFilesCmdFlags.ServerOnly), new FileSpec[] { new(new DepotPath("//..."), new HeadRevision()) });
        }

        public override IFileSystemWrapper GetFileSystem()
        {
            return m_FileSystemWrapper;
        }

        protected override void Dispose(bool disposing)
        {
            // Delete P4 workspace
            DeleteWorkspace();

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

        private void DeleteWorkspace()
        {
            ServerAddress address = new(P4ServerUrl);
            Server server = new(address);

            using Repository repository = new(server);

            Connection connection = repository.Connection;

            connection.UserName = P4User;
            connection.Connect(null);

            Client newClient = new()
            {
                Name = m_ClientName
            };

            repository.DeleteClient(newClient, new Options(ClientCmdFlags.Delete));
        }

        internal void WaitForInit()
        {
            // m_ContentServer?.WaitForPendingSourceConstructions();
        }
    }
}
