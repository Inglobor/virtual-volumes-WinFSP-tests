using Microsoft.VisualStudio.TestTools.UnitTesting;

using WW.VV.Wrappers.Common;

using WW.VV.Tests.Common;
using WW.VV.Tests.Common.Attributes;
using WW.VV.Api.Tests.Factories;
using Microsoft.Extensions.Logging;
using WW.VV.Api.InProc;
using WW.VV.Wrappers.VV;
using WW.VV.Wrappers.NTFS;

namespace WW.VV.Tests.Core.WinFSP.IO
{
    /// <summary>
    /// Test case working with larger-than-cache content & "more advanced" features.
    /// </summary>
    public class AppendToFile : TestCaseBase
    {
        class PocketDimension : TestCustomizationBase
        {
            public string TestSpaceRoot { get; private set; }
            public string TestPayloadBaseFile { get; private set; }
            public string TestPayloadFinalFile { get; private set; }
            public byte[] TestPayloadBase { get; private set; }
            public byte[] TestPayloadAppended { get; private set; }
            public byte[] TestPayloadFull { get; private set; }

            public PocketDimension()
            {
                TestSpaceRoot = Path.Combine(Path.GetTempPath(), "VV_Tests", "IO") + GetTestSpecificPath();

                if (Directory.Exists(TestSpaceRoot))
                {
                    Directory.Delete(TestSpaceRoot, true);
                }

                Directory.CreateDirectory(TestSpaceRoot);

                if (Directory.Exists(TestSpaceRoot))
                {
                    if (Logger.IsEnabled(LogLevel.Trace))
                    {
                        Logger?.LogInformation("Root is {Root}.", TestSpaceRoot);
                    }
                }

                // Construct test content
                TestPayloadBaseFile = Path.Combine(TestSpaceRoot, "Source", "payload_base");
                TestPayloadFinalFile = Path.Combine(TestSpaceRoot, "Source", "payload_final");

                TestPayloadBase = TestCaseBase.CreatePayload(102 * 1024);            // Larger than default cache size
                TestPayloadAppended = TestCaseBase.CreatePayload(76 * 1024);         // Larger than default cache size
                TestPayloadFull = TestPayloadBase.Concat(TestPayloadAppended).ToArray();

                string dir = Path.GetDirectoryName(TestPayloadBaseFile)!;

                Directory.CreateDirectory(dir);

                File.WriteAllBytes(TestPayloadBaseFile, TestPayloadBase);
                File.WriteAllBytes(TestPayloadFinalFile, TestPayloadFull);
            }
        }

        [TestSetup(PlatformTag = "[VV]", Unique = true, ContentPlatform = ContentSource.VV)]
        [SetupProvision($"{nameof(AppendToFile)}+{nameof(PocketDimension)}")]
        public static VvApiContentAdapter ConstructVvApiAdapter()
        {
            PocketDimension tag = new();
            IInProcVolumeBuilder builder = WW.VV.Api.InProc.InProcVolumeBuilder.CreateBuilder();

            builder
               .WithEmptyLocalLayer()
               .WithStaticLayer("cfg1", "", 
                    new VV.Layers.Static.DirConfigurationBuilder()
                    .WithSelf("", 1)
                    .WithExternalFile("a", 2, tag.TestPayloadBaseFile)
                    .Construct())
               .WithTestCaseLogger()
            .WithTag(tag);

            return builder
               .WithLocalStore(VV.Core.Stores.Factory.GetStore($"{tag.TestSpaceRoot}\\{GetTestSpecificPath()}"))
               .WithCacheBlockCount(16)
               .BuildInternalContentAdapter();
        }

        [TestSetup(PlatformTag = "[NTFS]", ContentPlatform = ContentSource.PhysicalFileSystem)]
        [SetupProvision($"{nameof(AppendToFile)}+{nameof(PocketDimension)}")]
        public static WinApiContentAdapter ConstructWinApiAdapter()
        {
            PocketDimension tag = new();
            WinApiContentAdapter wrapper = new(GetTestSpecificPath(), tag: tag);

            File.Copy(tag.TestPayloadBaseFile, Path.Combine(wrapper.Root,"a"));

            return wrapper;
        }
        [TestCase(Label = "Append file content")]
        [SetupRequirement($"{nameof(AppendToFile)}+{nameof(PocketDimension)}")]
        public static void AppendFileContent(IFileSystemWrapper fileSystem)
        {
            PocketDimension sideContent = (fileSystem.Tag as PocketDimension)!;
            var handle = fileSystem.CreateFile("/a", DesiredAccess.GenericWrite | DesiredAccess.GenericRead, DesiredShare.Read, CreationDisposition.OpenExisting, CreationOptions.Normal, out ErrorCode error);

            Assert.IsNotNull(handle);
            Assert.AreEqual(ErrorCode.Success, error);

            bool result = handle.Seek(0, MoveMethod.FILE_END, out error);

            Assert.IsTrue(result);
            Assert.AreEqual(ErrorCode.Success, error);

            result = handle.Write(sideContent.TestPayloadAppended, (uint)sideContent.TestPayloadAppended.Length, out uint bytesWritten, out error);

            Assert.IsTrue(result);
            Assert.AreEqual(ErrorCode.Success, error);
            Assert.AreEqual((uint)sideContent.TestPayloadAppended.Length, bytesWritten);

            byte[] readBuffer = new byte[sideContent.TestPayloadBase.Length + sideContent.TestPayloadAppended.Length];
            int readLength = readBuffer.Length;

            result = handle.Seek(0, MoveMethod.FILE_BEGIN, out error);

            Assert.IsTrue(result);
            Assert.AreEqual(ErrorCode.Success, error);

            bool readResult = handle.Read(readBuffer, (uint)readLength, out uint bytesRead, out error);

            Assert.IsTrue(readResult);
            Assert.AreEqual((uint) readLength, bytesRead);
            Assert.AreEqual(ErrorCode.Success, error);

            Assert.IsTrue(ByteArrayCompare(sideContent.TestPayloadFull, readBuffer.AsSpan(0, (int)bytesRead)));

            handle.Dispose();
        }
    }
}
