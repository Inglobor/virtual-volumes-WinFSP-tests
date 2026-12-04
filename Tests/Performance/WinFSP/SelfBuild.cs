using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using WW.VV.Tests.Common;

namespace WW.VV.Tests.Performance.WinFSP
{
    [TestClass]
    public class SelfBuild : TestCaseBase
    {
        [TestMethod(DisplayName = "Performance at 80% of NTFS or better")]
        public void SelfBuild_Performance_80()
        {
            TimeSpan ntfsDuration = RunTimedTest(WW.VV.Tests.Integration.Default.SelfBuild.CopySelfOffshoreAndBuildApplication, Wrappers.NTFS.Factory.CreateMinimalWrapper);
            TimeSpan winFspDuration = RunTimedTest(WW.VV.Tests.Integration.Default.SelfBuild.CopySelfOffshoreAndBuildApplication, WW.VV.Api.Tests.WinFSP.Factories.Windows.CreateMinimalTestWrapper);

            TimeSpan limit = (ntfsDuration * StandardVirtualizedPerformanceFactor);
            int factor = (int)(100 * limit / winFspDuration);
            int refFactor = (int)(100 * ntfsDuration / winFspDuration);

            Assert.IsLessThanOrEqualTo(ntfsDuration * StandardVirtualizedPerformanceFactor, winFspDuration, @$"Perf at {factor}% of limit ({winFspDuration:mm\:ss\.fff} seen, limit is {limit:mm\:ss\.fff}; {refFactor}% of reference value {ntfsDuration:mm\:ss\.fff})");
        }
        [TestMethod(DisplayName = "Performance at 100% of NTFS or better")]
        public void SelfBuild_Performance_100()
        {
            TimeSpan ntfsDuration = RunTimedTest(WW.VV.Tests.Integration.Default.SelfBuild.CopySelfOffshoreAndBuildApplication, Wrappers.NTFS.Factory.CreateMinimalWrapper);
            TimeSpan winFspDuration = RunTimedTest(WW.VV.Tests.Integration.Default.SelfBuild.CopySelfOffshoreAndBuildApplication, WW.VV.Api.Tests.WinFSP.Factories.Windows.CreateMinimalTestWrapper);

            TimeSpan limit = (ntfsDuration * StrictVirtualizedPerformanceFactor);
            int factor = (int)(100 * limit / winFspDuration);
            int refFactor = (int)(100 * ntfsDuration / winFspDuration);

            Assert.IsLessThanOrEqualTo(ntfsDuration * StrictVirtualizedPerformanceFactor, winFspDuration, @$"Perf at {factor}% of limit ({winFspDuration:mm\:ss\.fff} seen, limit is {limit:mm\:ss\.fff}; {refFactor}% of reference value {ntfsDuration:mm\:ss\.fff})");
        }

        [TestMethod]
        public void SelfBuildCopyOnly_Performance()
        {
            TimeSpan ntfsDuration = RunTimedTest(WW.VV.Tests.Integration.Default.SelfBuild.CopySelfOffshore, Wrappers.NTFS.Factory.CreateMinimalWrapper);
            TimeSpan winFspDuration = RunTimedTest(WW.VV.Tests.Integration.Default.SelfBuild.CopySelfOffshore, WW.VV.Api.Tests.WinFSP.Factories.Windows.CreateMinimalTestWrapper);

            TimeSpan limit = (ntfsDuration * StandardVirtualizedPerformanceFactor);
            int factor = (int)(100 * limit / winFspDuration);
            int refFactor = (int)(100 * ntfsDuration / winFspDuration);

            Assert.IsLessThanOrEqualTo(ntfsDuration * StandardVirtualizedPerformanceFactor, winFspDuration, @$"Perf at {factor}% of limit ({winFspDuration:mm\:ss\.fff} seen, limit is {limit:mm\:ss\.fff}; {refFactor}% of reference value {ntfsDuration:mm\:ss\.fff})");
        }
    }
}
