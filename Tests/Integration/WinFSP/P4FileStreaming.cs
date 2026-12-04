using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using System.Diagnostics;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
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
    public partial class P4FileStreaming : TestCaseBase
    {
        [TestMethod(DisplayName = "[WinFSP] Run Unreal Automation Tool on BG sample - building; async content source, usage of cached data from previous runs, if any")]
        public void StreamFile_AsyncData_Cache()
        {
            RunTest((fileSystem) => StreamFile(fileSystem, "/Engine/Binaries/ThirdParty/DotNet/6.0.302/windows/sdk/6.0.302/Microsoft.DotNet.InternalAbstractions.dll", @"c:\code\ww\ue_ops\Engine\Binaries\ThirdParty\DotNet\6.0.302\windows\sdk\6.0.302\Microsoft.DotNet.InternalAbstractions.dll"), new P4TestContext3Factory(Logger!, true) { AllowDeserialize = true });
        }

        // Do not use this for test auto-gen
        //[TestCase(Label = "Run UAT batch to build UAT")]
        //[SetupRequirement(SetupRequirements.IsWinAPICompatible)]
        public static void StreamFile(IFileSystemWrapper fileSystem, string filePath, string? validationPath = null)
        {
            string targetPath = $@"{fileSystem.Root}{filePath}";

            byte[] content1 = File.ReadAllBytes(targetPath);
            byte[] content2 = File.ReadAllBytes(targetPath);

            Debug.Assert(TestCaseBase.ByteArrayCompare(content1, content2));

            if (validationPath != null)
            {
                byte[] validationContent = File.ReadAllBytes(validationPath);

                Debug.Assert(TestCaseBase.ByteArrayCompare(content1, validationContent));
            }
        }
    }
}
