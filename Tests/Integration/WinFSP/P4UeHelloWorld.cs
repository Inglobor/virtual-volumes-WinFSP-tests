using Microsoft.VisualStudio.TestTools.UnitTesting;

using System.Diagnostics;
using System.Reflection.Emit;
using System.Text;

using WW.VV.Api;
using WW.VV.Api.Factories;
using WW.VV.Api.InProc;
using WW.VV.Api.Tests.Factories;
using WW.VV.Content.Perforce.ContentServer;
using WW.VV.Content.Perforce.ContentServer.Standard;
using WW.VV.Core;
using WW.VV.Tests.Common;
using WW.VV.Tests.Common.Attributes;
using WW.VV.Wrappers.Common;

using WW.VV.Adapters.WinFSP.API;
using WW.VV.Wrappers.WinFSP_VV;

namespace WW.VV.Tests.Integration.WinFSP
{
    [TestClass]
    public class P4UeHelloWorld: TestCaseBase
    {
        // private const string P4ServerUrl = Constants.LocalP4Server;
        // private const string P4User = "vv-test";
        private const string P4ServerUrl = "lk-srv-nuc:1660";
        private const string P4User = "lobo";

        public static IFileSystemWrapper ConstructCompatibleWrapper()
        {
            var contentServer = new ContentServerBuilder()
                .UseContentRoot($"{WW.VV.Layers.PerforceMirror.Tests.Constants.TestContentRoot}\\Cs\\Root")
                .UseLogger(TestCaseBase.Logger)
                .UseAllowNodeQueries(true)
                .Build();
            string mountPath = $"{Path.GetTempPath()}VV_Debug\\WinFSP{TestCaseBase.GetTestSpecificPath()}";
            var builder = InProcVolumeBuilder.CreateBuilder();

            builder
                .WithWinFspPluginAdapter()
                .UseWinFSPAdapter();

            builder
                .UseContentServer(contentServer)
                .WithCacheBlockCount(256 * 1024)
                .WithEmptyLocalLayer()
                .WithP4Credentials(P4ServerUrl, P4User, null)
                .WithPerforceMirrorLayer("cfg1", "//unreal_engine/ops", 10000)
                .WithMountPath(mountPath)
                .WithTestCaseStorageRoot()
                .WithLogger(TestCaseBase.Logger);

            var volume = builder
                .BuildVolume();

            return Wrappers.WinFSP_VV.WindowsVolumeFileSystemWrapper.Create(volume, TestCaseBase.Logger);
        }

        [TestMethod(DisplayName = "[WinFSP] Build Unreal Automation Tool")]
        public void BuildUAT()
        {
            RunTest(RunBuildUATBatch, ConstructCompatibleWrapper);
        }

        // Do not use this for test auto-gen
        //[TestCase(Label = "Run UAT batch to build UAT")]
        //[SetupRequirement(SetupRequirements.IsWinAPICompatible)]
        public static void RunBuildUATBatch(IFileSystemWrapper fileSystem)
        {
            string binaryPath = $@"{fileSystem.Root}\Engine\Binaries\DotNET\AutomationTool\AutomationTool.exe";

            {
                Assert.IsFalse(File.Exists(binaryPath));
            }

            // Run the batch
            {
                StringBuilder stdout = new(), stderr = new();
                ProcessStartInfo info = new("cmd.exe", $"/C \"{fileSystem.Root}\\Engine\\Build\\BatchFiles\\BuildUAT.bat\" ")
                {
                    WorkingDirectory = fileSystem.Root,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };

                var process = Process.Start(info);

                process.OutputDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        stdout.Append(e.Data);
                    }
                };
                process.ErrorDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        stderr.Append(e.Data);
                    }
                };

                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                process!.WaitForExit();

                Assert.AreEqual(0, process.ExitCode);
            }

            // Validate batch output
            {
                Assert.IsTrue(File.Exists(binaryPath));
            }
        }

        [TestMethod(DisplayName = "[WinFSP] Checks for presence of specific files in the depot")]
        public void CheckStreamContent()
        {
            RunTest(CheckStreamContent, ConstructCompatibleWrapper);
        }

        public static void CheckStreamContent(IFileSystemWrapper fileSystem)
        {
            Assert.IsTrue(File.Exists($@"{fileSystem.Root}\Engine\Binaries\ThirdParty\DotNet\6.0.302\windows\dotnet.exe"));
        }
    }
}
