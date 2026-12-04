using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

using WW.VV.Tests.Common;

namespace WW.VV.Tests.Performance.WinFSP
{
    [SupportedOSPlatform("windows")]
    [TestClass]
    public class LargeWrite : TestCaseBase
    {
        [TestMethod]
        public void LargeWrite_Performance()
        {
#warning TODO: Wrap this into a factory method as well - if this can be done for both above it has to be possible here as well.
            var winFspWrapper = () => WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper.Create(WW.VV.Wrappers.VV.Factory.CreateMinimalWrapper(), GetTestSpecificPath());

#warning TODO: Check whether cache & store gets disposed properly here
            TimeSpan ntfsDuration = RunTimedTest(Integration.Default.LargeWrite.WriteLargeFile, Wrappers.NTFS.Factory.CreateMinimalWrapper);
            TimeSpan vvDuration = RunTimedTest(Integration.Default.LargeWrite.WriteLargeFile, Wrappers.VV.Factory.CreateMinimalWrapper);
            
            TimeSpan limit = (ntfsDuration * StandardVirtualizedPerformanceFactor);

            {
                int vvFactor = (int)(100 * limit / vvDuration);
                int vvRefFactor = (int)(100 * ntfsDuration / vvDuration);

                Assert.IsLessThanOrEqualTo(ntfsDuration * StandardVirtualizedPerformanceFactor, vvDuration, @$"[VV] Perf at {vvFactor}% of limit ({vvDuration:mm\:ss\.fff} seen, limit is {limit:mm\:ss\.fff}; {vvRefFactor}% of reference value {ntfsDuration:mm\:ss\.fff})");
            }

            TimeSpan winFspDuration = RunTimedTest(Integration.Default.LargeWrite.WriteLargeFile, winFspWrapper);

            {
                int winFspFactor = (int)(100 * limit / winFspDuration);
                int winFspRefFactor = (int)(100 * ntfsDuration / winFspDuration);

                Assert.IsLessThanOrEqualTo(ntfsDuration * StandardVirtualizedPerformanceFactor, winFspDuration, @$"[WinFSP] Perf at {winFspFactor}% of limit ({winFspDuration:mm\:ss\.fff} seen, limit is {limit:mm\:ss\.fff}; {winFspRefFactor}% of reference value {ntfsDuration:mm\:ss\.fff})");
            }
        }
    }
}
