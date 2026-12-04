using Microsoft.VisualStudio.TestTools.UnitTesting;

using System.Diagnostics;
using System.Reflection.Emit;
using System.Text;

using WW.VV.Content.Perforce.Api.Managed;
using WW.VV.Content.Perforce.ContentServer;
using WW.VV.Content.Perforce.ContentServer.Standard;
using WW.VV.Core;
using WW.VV.Tests.Common;
using WW.VV.Tests.Common.Attributes;
using WW.VV.Tests.Integration.Default.Support;
using WW.VV.Wrappers.Common;

namespace WW.VV.Tests.Integration.WinFSP
{
    [TestClass]
    public partial class P4UeBuildGraph: TestCaseBase
    {
        [TestMethod(DisplayName = "[WinFSP] Run Unreal Automation Tool on BG sample - properties; no async content source")]
        public void RunUAT_Examples_Properties_NoAsyncData()
        {
            RunTest((fileSystem) => RunBuildUATBatch(fileSystem, "Engine/Build/Graph/Examples/Properties.xml", "Property Examples"), new P4TestContext3Factory(Logger!, false, allowImageCache: false));
        }

        [TestMethod(DisplayName = "[WinFSP] Run Unreal Automation Tool on BG sample - properties; async content source")]
        public void RunUAT_Examples_Properties_AsyncData()
        {
            RunTest((fileSystem) => RunBuildUATBatch(fileSystem, "Engine/Build/Graph/Examples/Properties.xml", "Property Examples"), new P4TestContext3Factory(Logger!, true, allowImageCache: false));
        }

        [TestMethod(DisplayName = "[WinFSP] Run Unreal Automation Tool on BG sample - properties; async content source, usage of cached data from previous runs, if any")]
        public void RunUAT_Examples_Properties_AsyncData_Cache()
        {
            RunTest((fileSystem) => RunBuildUATBatch(fileSystem, "Engine/Build/Graph/Examples/Properties.xml", "Property Examples"), new P4TestContext3Factory(Logger!, true) { AllowDeserialize = true });
        }

        [TestMethod(DisplayName = "[API] Run Unreal Automation Tool on BG sample - properties; async content source, usage of cached data from previous runs, if any")]
        public void RunUAT_Examples_Properties_AsyncData_Cache_API()
        {
            RunTest((fileSystem) => RunBuildUATBatch(fileSystem, "Engine/Build/Graph/Examples/Properties.xml", "Property Examples"), new P4TestContext3Factory(Logger!, true) { AllowDeserialize = true });
        }

        [TestMethod(DisplayName = "[WinFSP] Run Unreal Automation Tool on BG sample - tags and files; async content source, usage of cached data from previous runs, if any")]
        public void RunUAT_Examples_TagsAndFiles_AsyncData_Cache()
        {
            RunTest((fileSystem) => RunBuildUATBatch(fileSystem, "Engine/Build/Graph/Examples/TagsAndFiles.xml", "Tag and File Examples"), new P4TestContext3Factory(Logger!, true) { AllowDeserialize = true });
        }

        [TestMethod(DisplayName = "[WinFSP] Run Unreal Automation Tool on BG sample - building; async content source, usage of cached data from previous runs, if any")]
        public void RunUAT_Examples_Building_AsyncData_Cache()
        {
            EnableLogging();

            RunTest((fileSystem) => RunBuildUATBatch(fileSystem, "Engine/Build/Graph/Examples/Building.xml", "Building Examples"), new P4TestContext3Factory(Logger!, true, useShortMountPath: true) { AllowDeserialize = true });
        }

        // Do not use this for test auto-gen
        //[TestCase(Label = "Run UAT batch to build UAT")]
        //[SetupRequirement(SetupRequirements.IsWinAPICompatible)]
        public static void RunBuildUATBatch(IFileSystemWrapper fileSystem, string scriptPath, string targetName)
        {
            string binaryPath = $@"{fileSystem.Root}\Engine\Binaries\DotNET\AutomationTool\AutomationTool.exe";

            {
                Assert.IsFalse(File.Exists(binaryPath));
            }

            // Run the batch
            {
                ProcessStartInfo info = new("cmd.exe", $"/C {fileSystem.Root}\\Engine\\Build\\BatchFiles\\RunUAT.bat BuildGraph -Script={scriptPath} -Target=\"{targetName}\" ")
                {
                    WorkingDirectory = fileSystem.Root,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                var process = Process.Start(info);

                Assert.IsNotNull(process);

                StringBuilder stdout = new(), stderr = new();

                process.OutputDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        stdout.AppendLine(e.Data);
                    }
                };
                process.ErrorDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        stderr.AppendLine(e.Data);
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
    }
}
