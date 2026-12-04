using Microsoft.VisualStudio.TestTools.UnitTesting;

using System.Diagnostics;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text;

using WW.VV.Tests.Common;
using WW.VV.Tests.Common.Attributes;
using WW.VV.Tests.Integration.Default.Support;
using WW.VV.Wrappers.Common;

namespace WW.VV.Tests.Integration.WinFSP
{
    [TestClass]
    public class P4ContentSourceSerialization: TestCaseBase
    {
        [TestMethod(DisplayName = "[WinFSP] Run test with de-serialized content source")]
        public void RunUAT_Examples_Building_AsyncData_Cache()
        {
            EnableLogging();

            P4TestContext3Factory factory = new(Logger)
            {
                AllowDeserialize = false
            };

            // HACK to short-circuit the first exec
            factory.AllowDeserialize = true;

            using (var context = factory.BuildTestContext())
            {
                if (AllowFunctionalityRequiringInteractiveUser)
                {
                    Console.WriteLine("Initial context constructed. Press any key to proceed with actual test.");
                    Console.ReadKey();
                }

                var wrapper = context.GetFileSystem();

                DoTest(wrapper);
            }

            factory.AllowNodeQueries = false;
            factory.AllowDeserialize = true;

            using (var context = factory.BuildTestContext())
            {
                var wrapper = context.GetFileSystem();

                DoTest(wrapper);
            }
        }

        public static void DoTest(IFileSystemWrapper fileSystem)
        {
            string binaryPath = $@"{fileSystem.Root}\Engine\Binaries\DotNET\AutomationTool\AutomationTool.exe";

            {
                Assert.IsFalse(File.Exists(binaryPath));
            }

            // Run the batch
            StringBuilder stdout = new(), stderr = new();

            {
                ProcessStartInfo info = new("cmd.exe", $"/C \"{fileSystem.Root}\\Engine\\Build\\BatchFiles\\BuildUAT.bat\" ")
                {
                    WorkingDirectory = fileSystem.Root,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };

                List<string> offendingEnv = info.Environment.Keys.Where(key => key.StartsWith("CORECLR_") || key.StartsWith("COR_")).ToList();

                foreach (string env in offendingEnv)
                {
                    info.Environment.Remove(env);
                }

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

                Assert.AreEqual(0, process.ExitCode, $"Exit code non-zero ({process.ExitCode})! Test outputs:\r\n{stdout}\r\n{stderr}");
            }
            
            if (AllowFunctionalityRequiringInteractiveUser)
            {
                Console.WriteLine("Test build completed. Inspect the context if desirable. Then press any key to continue.");
                Console.ReadKey();
            }

            // Validate batch output
            {
                Assert.IsTrue(File.Exists(binaryPath), $"Target binary '{binaryPath}' does not exist! Test outputs:\r\n{stdout}\r\n{stderr}");
            }
        }

        [TestMethod(DisplayName = "[NTFS] Run BuildUAT.bat")]
        public void RunUAT_Examples_Building_NTFS()
        {
            EnableLogging();

            var factory = new NtfsP4TestContextFactory(Logger);

            using var context = factory.BuildTestContext();
            var wrapper = context.GetFileSystem();

            DoTest(wrapper);
        }
    }
}
