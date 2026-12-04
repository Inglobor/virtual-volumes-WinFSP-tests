using WW.VV.Tests.Common;

namespace WW.VV.Tests.Integration.WinFSP
{
    [TestClass]
    public class ParallelFiles : TestCaseBase
    {
        [TestMethod(DisplayName = "[API] Create large number of files in directory structure in parallel")]
        public void ParallelFiles_API()
        {
            RunTestNoCheck(WW.VV.Tests.Integration.Default.ParallelFiles.CreateFilesInParallel, WW.VV.Api.Tests.WinFSP.Factories.Windows.CreateMinimalTestWrapper);
        }
    }
}