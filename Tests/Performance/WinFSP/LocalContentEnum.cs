using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

using WW.VV.Common;
using WW.VV.Tests.Common;
using WW.VV.Tests.Integration.Default.Support;
using WW.VV.Wrappers.Common;

namespace WW.VV.Tests.Performance.WinFSP
{
    [TestClass]
    [SupportedOSPlatform("windows")]
    public class LocalContentEnum : TestCaseBase
    {
        [TestMethod(DisplayName = "Local enum performance - 50% of NTFS")]
        public void EnumTest()
        {
            EnableLogging();

            // Here I'm after actual inner exec times, not the setup time
            TestTimes ntfsDuration = RunTimedTest2(DoTest, Wrappers.NTFS.Factory.CreateMinimalWrapper);
            TimeSpan accountedNtfsDuration = ntfsDuration.Run;

            if (Debugger.IsAttached == false)
            {
                Logger.LogInformation("Performance: LocalContentEnum.DoTest: NTFS: {duration}", accountedNtfsDuration);
            }

            var winFspWrapper = () => WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper.Create(WW.VV.Wrappers.VV.Factory.CreateMinimalWrapperWithConfig(forceFrameApplicationOnExit: true), GetTestSpecificPath());

            TestTimes winFspDuration = RunTimedTest2(DoTest, winFspWrapper);
            TimeSpan accountedWinFspDuration = winFspDuration.Run + winFspDuration.TearDown;

            TestCaseBase.Logger.LogInformation("Performance: LocalContentEnum.DoTest: WinFSP: {duration}", accountedWinFspDuration);

            const int LocalVirtualizedPerformanceFactor = 2;
            TimeSpan limit = (accountedNtfsDuration * LocalVirtualizedPerformanceFactor);

            int factor = (int)(100 * limit / accountedWinFspDuration);
            int refFactor = (int)(100 * accountedNtfsDuration / accountedWinFspDuration);

            Assert.IsLessThanOrEqualTo(ntfsDuration.Run * LocalVirtualizedPerformanceFactor, accountedWinFspDuration, @$"Perf at {factor}% of limit ({accountedWinFspDuration:mm\:ss\.fff} seen, limit is {limit:mm\:ss\.fff}; {refFactor}% of reference value {ntfsDuration.Run:mm\:ss\.fff})");
        }

        private void DoTest(IFileSystemWrapper fileSystem)
        {
            string enumRootPath = $@"{fileSystem.Root}\Enum";

            Directory.CreateDirectory(enumRootPath);

            string[] fileNames = File.ReadAllLines(GetSolutionRootDirectory() + "\\Data\\ue_sample_dir");

            foreach (var name in fileNames)
            {
                 File.WriteAllText(enumRootPath + $"\\{name}", name);
            }

            for (int index = 0; index < 10; ++index)
            {
                var entries = Directory.GetFileSystemEntries(enumRootPath);

                Assert.HasCount(entries.Length, fileNames);
            }
        }
    }
}
