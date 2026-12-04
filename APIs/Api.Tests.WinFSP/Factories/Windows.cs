using Microsoft.Extensions.Logging;

using WW.VV.Api.InProc;
using WW.VV.Tests.Common;
using WW.VV.Wrappers.WinFSP_VV;
using WW.VV.Api.Tests.Factories;

using System.Runtime.Versioning;

namespace WW.VV.Api.Tests.WinFSP.Factories
{
    [SupportedOSPlatform("windows")]
    public static class Windows
    {
        public static WindowsVolumeFileSystemWrapper CreateMinimalTestWrapper()
        {
            ILogger logger = Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance;

            var builder = InProcVolumeBuilder.CreateBuilder();

            builder
                .WithTestPluginAdapter()
                .WithCacheBlockCount(4096)
                .WithEmptyLocalLayer()
                .WithMountPath($"{Path.GetTempPath()}VV_Debug\\WinFSP{TestCaseBase.GetTestSpecificPath()}")
                .WithTestCaseStorageRoot()
                .WithLogger(logger);

            builder.WithWinFspPluginAdapter();

            var volume = builder.BuildVolume();

            return WindowsVolumeFileSystemWrapper.Create(volume, logger);
        }
    }
}
