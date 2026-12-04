using System.Diagnostics;
using System.Text;

using WW.VV.Wrappers.Common;
using WW.VV.Tests.Common;
using WW.VV.Tests.Common.Attributes;
using Microsoft.Extensions.Logging;
using WW.VV.Api.InProc;
using WW.VV.Wrappers.NTFS;

namespace WW.VV.Tests.Integration.WinFSP
{
    [TestClass]
    public class GitBuild : TestCaseBase
    {
        class PocketDimension : TestCaseBase
        {
            public string TestSpaceRoot { get; private set; }

            public string TestPayloadFile { get; private set; }
            public byte[] TestPayload { get; private set; }

            public PocketDimension()
            {
                TestSpaceRoot = $"{Path.GetTempPath()}\\VV_Debug\\Construction{GetTestSpecificPath()}";

                if (Directory.Exists(TestSpaceRoot))
                {
                    Directory.Delete(TestSpaceRoot, true);
                }

                Directory.CreateDirectory(TestSpaceRoot);

                // Construct test content
                TestPayloadFile = $"{TestSpaceRoot}Source\\payload";
                TestPayload = CreatePayload(1024 * 1024 * 16 + 7654);            // Larger than default cache size

                string dir = Path.GetDirectoryName(TestPayloadFile)!;

                Directory.CreateDirectory(dir);
                File.WriteAllBytes(TestPayloadFile, TestPayload);
            }
        }

        [TestSetup(ContentPlatform = ContentSource.PhysicalFileSystem, ExplicitTestsOnly = true)]
        [SetupProvision($"{nameof(GitBuild)}")]
        public static WinApiContentAdapter ConstructWinApiContentLayer()
        {
            if (PurifyNtfsWorkspace(out string baseWorkingDir) == false)
            {
                return null;
            }

            WinApiContentAdapter wrapper = new(baseWorkingDir, treatAsAbsolutePath: true, deleteContents: false);

            return wrapper;
        }
        private static bool PurifyNtfsWorkspace(out string baseWorkingDir)
        {
            baseWorkingDir = @"c:\git-sdk-64\";

            string cleanupScriptPath = @$"{Environment.CurrentDirectory}\purify.bat";

            ProcessStartInfo info = new($@"cmd.exe", $"/C {cleanupScriptPath}")
            {
                WorkingDirectory = baseWorkingDir,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };

            using Process? script = Process.Start(info);

            if (script == null)
            {
                Assert.Fail("Infrastructure: failed to create a process.");

                return false;
            }

            StringBuilder stdout = new(), stderr = new();

            script.OutputDataReceived += (sender, e) =>
            {
                if (e.Data != null)
                {
                    stdout.Append(e.Data);
                }
            };
            script.ErrorDataReceived += (sender, e) =>
            {
                if (e.Data != null)
                {
                    stderr.Append(e.Data);
                }
            };

            script.BeginOutputReadLine();
            script.BeginErrorReadLine();
            script!.WaitForExit();

            Assert.IsGreaterThanOrEqualTo(0, script.ExitCode);

            return true;
        }

        [TestMethod(DisplayName = "[NTFS] Purge NTFS Git build temp space and run Git build script there without errors")]
        public void GitBuild_NTFS()
        {
            RunTest(RunGitBuildScript, () => NtfsFileSystemWrapperX.Construct(ConstructWinApiContentLayer));
        }

        [TestMethod(DisplayName = "[WinFSP] Run Git build script with mirrored pristine Git content without errors")]
        public void GitBuild_WinFSP()
        {
            RunTestNoCheck(RunGitBuildScript, ConstructWinFSPWrapper);
        }

        public static IFileSystemWrapper ConstructWinFSPWrapper()
        {
            ILogger logger = Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance;

            var builder = InProcVolumeBuilder.CreateBuilder();

            builder
                .WithCacheBlockCount(256 * 1024)
                .WithLogger(logger)
                .WithEmptyLocalLayer()
                .WithLocalMirrorLayer("lm1", string.Empty, @"c:\git-sdk-64_pristine\")
                .WithLocalMirrorLayer("lm2", string.Empty, @$"{GetSolutionRootDirectory()}\Tests\Integration\Default\Script\")
                .WithMountPath($"{Path.GetTempPath()}VV_Debug\\WinFSP{TestCaseBase.GetTestSpecificPath()}");

            var volume = builder.BuildVolume();

            return Wrappers.WinFSP_VV.WindowsVolumeFileSystemWrapper.Create(volume, logger);
        }

        public static void RunGitBuildScript(IFileSystemWrapper fileSystem)
        {
            string installerPath = $"{Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}\\Git-0-test-64-bit.exe";

            File.Delete(installerPath);

            string vvPath = GetSolutionRootDirectory();
            string buildScriptPath = @$"{fileSystem.Root}\.build_git-and-installer.sh";

            ProcessStartInfo info = new($@"{fileSystem.Root}\git-bash.exe", buildScriptPath)
            {
                WorkingDirectory = fileSystem.Root,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };

            using var script = Process.Start(info);

            if (script == null)
            {
                Assert.Fail("Infrastructure: failed to create a process.");

                return;
            }

            StringBuilder stdout = new(), stderr = new();

            script.OutputDataReceived += (sender, e) =>
            {
                if (e.Data != null)
                {
                    stdout.Append(e.Data);
                }
            };
            script.ErrorDataReceived += (sender, e) =>
            {
                if (e.Data != null)
                {
                    stderr.Append(e.Data);
                }
            };

            script.BeginOutputReadLine();
            script.BeginErrorReadLine();
            script!.WaitForExit();

            Assert.AreEqual(0, script.ExitCode);
            Assert.IsTrue(string.IsNullOrWhiteSpace(stderr.ToString()));
            Assert.IsTrue(File.Exists(installerPath));
        }

        public void CreatePausedVolume_WinFSP()
        {
            RunPausedTest(ConstructWinFSPWrapper);
        }
    }
}
