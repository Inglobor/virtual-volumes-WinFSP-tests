using Microsoft.VisualStudio.TestTools.UnitTesting;

using System.Diagnostics;
using System.Text;

using WW.VV.Tests.Common;
using WW.VV.Tests.Common.Attributes;
using WW.VV.Wrappers.Common;

namespace WW.VV.Tests.Integration.WinFSP
{
    [TestClass]
    public class SelfBuild : TestCaseBase
    {
        [TestMethod(DisplayName = "[API] Copy VV code to temp space and build it without errors")]
        public void SelfBuild_API()
        {
            RunTestNoCheck(WW.VV.Tests.Integration.Default.SelfBuild.CopySelfOffshoreAndBuildApplication, WW.VV.Api.Tests.WinFSP.Factories.Windows.CreateMinimalTestWrapper);
        }

        public void CreatePausedVolume_WinFSP()
        {
            RunTest(CreatePausedVolume, WW.VV.Api.Tests.WinFSP.Factories.Windows.CreateMinimalTestWrapper);
        }
    }
}