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
    public class LargeRead2 : TestCaseBase
    {
        [TestMethod]
        public void LargeRead_Performance()
        {
            Dbg_DumpEvent("Init");

#warning TODO: Check whether cache & store gets disposed properly here
            Wrappers.VV.Factory.CacheBlockCount = 16384 * 4;

            TestTimes ntfsTimes = RunTimedTest2(Integration.Default.LargeRead.ReadLargeFile, Wrappers.NTFS.Factory.CreateMinimalWrapper, new Integration.Default.LargeRead.Setup());

            Dbg_DumpEvent($"NTFS test done: {ntfsTimes}");

            TestTimes vvTimes = RunTimedTest2(Integration.Default.LargeRead.ReadLargeFile, () => Wrappers.VV.Factory.CreateMinimalWrapperWithConfig(forceFrameApplicationOnExit: true), new Integration.Default.LargeRead.Setup(restartAfterSetup: true));

            Dbg_DumpEvent($"VV test done: {vvTimes}");

            TimeSpan ntfsDuration = ntfsTimes.PostSetupTime;
            TimeSpan vvDuration = vvTimes.PostSetupTime;

            TimeSpan limit = (ntfsDuration * StandardVirtualizedPerformanceFactor);

            {
                int vvFactor = (int)(100 * limit / vvDuration);
                int vvRefFactor = (int)(100 * ntfsDuration / vvDuration);

                Assert.IsLessThanOrEqualTo(ntfsDuration * StandardVirtualizedPerformanceFactor, vvDuration, @$"[VV] Perf at {vvFactor}% of limit ({vvDuration:mm\:ss\.fff} seen, limit is {limit:mm\:ss\.fff}; {vvRefFactor}% of reference value {ntfsDuration:mm\:ss\.fff}). Full times: NTFS: {ntfsTimes.FullTime}, VV: {vvTimes.FullTime}");
            }

            Dbg_DumpEvent("VV check done");

#warning TODO: Wrap this into a factory method as well - if this can be done for both above it has to be possible here as well.
            var winFspWrapper = () => WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper.Create(WW.VV.Wrappers.VV.Factory.CreateMinimalWrapperWithConfig(forceFrameApplicationOnExit: true), GetTestSpecificPath());

            Dbg_DumpEvent("WinFSP wrapper declared");

            TestTimes winFspTimes = RunTimedTest2(Integration.Default.LargeRead.ReadLargeFile, winFspWrapper, new Integration.Default.LargeRead.Setup(restartAfterSetup: true));

            Dbg_DumpEvent($"WinFSP test done: {winFspTimes}");

            TimeSpan winFspDuration = winFspTimes.PostSetupTime;

            {
                int winFspFactor = (int)(100 * limit / winFspDuration);
                int winFspRefFactor = (int)(100 * ntfsDuration / winFspDuration);

                Assert.IsLessThanOrEqualTo(ntfsDuration * StandardVirtualizedPerformanceFactor, winFspDuration, @$"[WinFSP] Perf at {winFspFactor}% of limit ({winFspDuration:mm\:ss\.fff} seen, limit is {limit:mm\:ss\.fff}; {winFspRefFactor}% of reference value {ntfsDuration:mm\:ss\.fff}). Full times: NTFS: {ntfsTimes.FullTime}, WinFSP: {winFspTimes.FullTime}");
            }

            Dbg_DumpEvent("WinFSP check done");
        }

        private static void Dbg_DumpEvent(string message)
        {
            File.AppendAllText(@$"{Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}\logfile.test", $"[{DateTime.Now:hh:mm:ss.fff}]\t{message}{Environment.NewLine}");
        }

        [TestMethod]
        public void LargeRead_Performance_Profile()
        {
            Wrappers.VV.Factory.CacheBlockCount = 16384 * 4;

            RunTimedTest2(Integration.Default.LargeRead.ReadLargeFile, () => Wrappers.VV.Factory.CreateMinimalWrapperWithConfig(forceFrameApplicationOnExit: true), new Integration.Default.LargeRead.Setup(restartAfterSetup: true));
        }
    }
}
