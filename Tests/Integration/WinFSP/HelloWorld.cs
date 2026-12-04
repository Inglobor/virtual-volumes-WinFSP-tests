using Microsoft.VisualStudio.TestTools.UnitTesting;

using WW.VV.Tests.Common;

namespace WW.VV.Tests.Integration.WinFSP
{
    [TestClass]
    public class HelloWorld : TestCaseBase
    {
        [TestMethod(DisplayName = "[API] Create, build, and run dotnet 'HelloWorld' application")]
        public void HelloWorld_API()
        {
            RunTestNoCheck(global::Default.HelloWorld.CreateAndBuildSampleApplication, WW.VV.Api.Tests.WinFSP.Factories.Windows.CreateMinimalTestWrapper);
        }
    }
}