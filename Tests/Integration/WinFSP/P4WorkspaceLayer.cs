using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using System.Diagnostics;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Text;

using WW.VV.Content.Perforce.Api.Managed;
using WW.VV.Content.Perforce.ContentServer;
using WW.VV.Content.Perforce.ContentServer.Standard;
using WW.VV.Core;
using WW.VV.Layers.Perforce.Workspace;
using WW.VV.Layers.Perforce.Workspace.Components;
using WW.VV.Tests.Common;
using WW.VV.Tests.Common.Attributes;
using WW.VV.Tests.Integration.Default.Support;
using WW.VV.Tests.Integration.WinFSP.Support;
using WW.VV.Wrappers.Common;


namespace WW.VV.Tests.Integration.WinFSP
{
    [TestClass]
    [SupportedOSPlatform("windows")]
    public partial class P4WorkspaceLayer : TestCaseBase
    {
        [TestMethod(DisplayName = "[WinFSP] Construct volume using variants of P4 workspace layer and local layer")]
        public void StreamFile_AsyncData_Cache()
        {
            RunTest((fileSystem) => Temp_Test1(fileSystem, "/Engine/Binaries/ThirdParty/DotNet/6.0.302/windows/sdk/6.0.302/Microsoft.DotNet.InternalAbstractions.dll"), new P4WorkspaceTestContextFactory(Logger!) { AllowDeserialize = true });
        }

        // Do not use this for test auto-gen
        //[TestCase(Label = "Run UAT batch to build UAT")]
        //[SetupRequirement(SetupRequirements.IsWinAPICompatible)]
        public static void Temp_Test1(ITestContext context, string filePath)
        {
            IFileSystemWrapper fileSystem = context.GetFileSystem();

            // Force-sync a file or just overwrite it
            string targetPath = $@"{fileSystem.Root}{filePath}";
            byte[] content1 = File.ReadAllBytes(targetPath);

            File.SetAttributes(targetPath, FileAttributes.Normal);

            // Overwrite it to create local content
            File.WriteAllBytes(targetPath, content1);

            // Get the volume and force a volume sync
            Adapters.Common.IVirtualVolume? volume = context.GetObject(null) as Adapters.Common.IVirtualVolume;

            if (volume is Adapters.WinFSP.VirtualVolume winFspVolume)
            {
                winFspVolume.Volume.SynchronizeVolume(null, Logger);
            }
        }
    }
}
