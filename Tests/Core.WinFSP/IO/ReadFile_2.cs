using Microsoft.VisualStudio.TestTools.UnitTesting;

using WW.VV.Wrappers.Common;

using WW.VV.Tests.Common;
using WW.VV.Tests.Common.Attributes;
using WW.VV.Api.Tests.Factories;
using WW.VV.Api.InProc;
using WW.VV.Wrappers.NTFS;
using WW.VV.Wrappers.VV;

namespace WW.VV.Tests.Core.WinFSP.IO
{
    /// <summary>
    /// Test case working with larger-than-cache content & "more advanced" features.
    /// </summary>
    public class ReadFile_2: TestCaseBase
    {
        class PocketDimension : TestCaseBase
        {
            public string TestSpaceRoot { get; private set; }

            public string TestPayloadFile { get; private set; }
            public byte[] TestPayload { get; private set; }

            public PocketDimension()
            {
                TestSpaceRoot = Path.Combine(Path.GetTempPath(), "VV_Debug", "Construction") + GetTestSpecificPath();

                if (Directory.Exists(TestSpaceRoot))
                {
                    Directory.Delete(TestSpaceRoot, true);
                }

                Directory.CreateDirectory(TestSpaceRoot);

                // Construct test content
                TestPayloadFile = Path.Combine(TestSpaceRoot, "Source", "payload");
                TestPayload = CreatePayload(1024 * 1024 * 16 + 7654);            // Larger than default cache size

                string dir = Path.GetDirectoryName(TestPayloadFile)!;

                Directory.CreateDirectory(dir);
                File.WriteAllBytes(TestPayloadFile, TestPayload);
            }
        }

        [TestSetup(PlatformTag = "[VV]", ContentPlatform = ContentSource.VV)]
        [SetupProvision($"{nameof(ReadFile_2)}+{nameof(PocketDimension)}")]
        public static VvApiContentAdapter ConstructVVWrapper()
        {
            PocketDimension tag = new();
            IInProcVolumeBuilder builder = WW.VV.Api.InProc.InProcVolumeBuilder.CreateBuilder();

            builder
               .WithStaticLayer("cfg1", "/a/b",
                    new VV.Layers.Static.DirConfigurationBuilder()
                    .WithSelf("", 1)
                    .WithExternalFile("c", 2, tag.TestPayloadFile)
                    .Construct())
               .WithTestCaseLogger()
               .WithTestCaseStorageRoot()
               .WithTag(tag);

            return builder
               .BuildInternalContentAdapter();
        }

        [TestSetup(PlatformTag = "[NTFS]", ContentPlatform = ContentSource.PhysicalFileSystem)]
        [SetupProvision($"{nameof(ReadFile_2)}+{nameof(PocketDimension)}")]
        public static WinApiContentAdapter ConstructNtfsWrapper()
        {
            PocketDimension tag = new();
            WinApiContentAdapter wrapper = new(GetTestSpecificPath(), tag: tag);

            Directory.CreateDirectory(Path.Combine(wrapper.Root, "a", "b"));
            File.Copy(tag.TestPayloadFile, Path.Combine(wrapper.Root, "a", "b", "c"));

            return wrapper;
        }

        [TestCase(Label = "Read")]
        [SetupRequirement($"{nameof(ReadFile_2)}+{nameof(PocketDimension)}")]
        public static void ReadFileContent(IFileSystemWrapper fileSystem)
        {
            PocketDimension sideContent = (fileSystem.Tag as PocketDimension)!;
            using var handle = fileSystem.CreateFile("/a/b/c", DesiredAccess.Read, DesiredShare.Read, CreationDisposition.OpenAlways, CreationOptions.Normal, out ErrorCode error);

            Assert.AreEqual(ErrorCode.AlreadyExists, error);
            Assert.IsNotNull(handle);

            byte[] readBuffer = new byte[sideContent.TestPayload.Length + 1024];
            uint readLength = (uint) (sideContent.TestPayload.Length - 1024);

            bool readResult = handle.Read(readBuffer, (uint)readLength, out uint bytesRead, out error);

            Assert.IsTrue(readResult);
            Assert.AreEqual(readLength, bytesRead);
            Assert.AreEqual(ErrorCode.Success, error);

            Assert.IsTrue(ByteArrayCompare(sideContent.TestPayload.AsSpan(0, (int)bytesRead), readBuffer.AsSpan(0, (int) bytesRead)));

            readResult = handle.Read(readBuffer, (uint)readLength, out bytesRead, out error);

            Assert.IsTrue(readResult);
            Assert.AreEqual(1024u, bytesRead);
            Assert.AreEqual(ErrorCode.Success, error);

            Assert.IsTrue(ByteArrayCompare(sideContent.TestPayload.AsSpan((int) readLength, (int)bytesRead), readBuffer.AsSpan(0, (int)bytesRead)));

            readResult = handle.Read(readBuffer, (uint)readLength, out bytesRead, out error);

            Assert.IsTrue(readResult);
            Assert.AreEqual(0u, bytesRead);
            Assert.AreEqual(ErrorCode.Success, error);

            bool opResult = handle.Seek(-8192, MoveMethod.FILE_CURRENT, out error);

            Assert.IsTrue(opResult);
            Assert.AreEqual(ErrorCode.Success, error);

            readResult = handle.Read(readBuffer, (uint)readBuffer.Length, out bytesRead, out error);

            Assert.IsTrue(readResult);
            Assert.AreEqual(8192u, bytesRead);
            Assert.AreEqual(ErrorCode.Success, error);

            Assert.IsTrue(ByteArrayCompare(sideContent.TestPayload.AsSpan(sideContent.TestPayload.Length - 8192, (int)bytesRead), readBuffer.AsSpan(0, (int)bytesRead)));
        }
        [TestCase(Label = "Read")]
        [SetupRequirement($"{nameof(ReadFile_2)}+{nameof(PocketDimension)}")]
        public static void ReadFileEnd(IFileSystemWrapper fileSystem)
        {
            var handle = fileSystem.CreateFile("/a/b/c", DesiredAccess.Read, DesiredShare.Read, CreationDisposition.OpenAlways, CreationOptions.Normal, out ErrorCode error);

            Assert.AreEqual(ErrorCode.AlreadyExists, error);
            Assert.IsNotNull(handle);

            bool opResult = handle.Seek(0, MoveMethod.FILE_END, out error);

            Assert.IsTrue(opResult);
            Assert.AreEqual(ErrorCode.Success, error);

            byte[] readBuffer = new byte[1024];
            int readLength = 1024;

            bool readResult = handle.Read(readBuffer, (uint)readLength, out uint bytesRead, out error);

            Assert.IsTrue(readResult);
            Assert.AreEqual(0u, bytesRead);
            Assert.AreEqual(ErrorCode.Success, error);

            bool readResult1 = handle.ReadLowLevel(readBuffer, (uint)readLength, out uint bytesRead1, out error);

            Assert.IsTrue(readResult1);
            Assert.AreEqual(0u, bytesRead1);
            Assert.AreEqual(ErrorCode.HandleEof, error);

            handle.Dispose();
        }
    }
}
