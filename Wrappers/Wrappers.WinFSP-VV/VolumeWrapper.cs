using Microsoft.Extensions.Logging;

using WW.VV.Wrappers.NTFS;

namespace WW.VV.Wrappers.WinFSP_VV
{
    // Note: This is Windows-only, obviously!
    // TODO: Add some sort of "this really is for Windows, this file is Windows-only etc."
    public class WindowsVolumeFileSystemWrapper : WindowsFileSystemWrapperBase
    {
        private WW.VV.Adapters.Common.IVirtualVolume m_Volume;

        public override string ID => "WindowsVolume";

        /// <summary>
        /// Creates a WinFSP wrapper on top of VV one.
        /// </summary>
        public static WindowsVolumeFileSystemWrapper Create(WW.VV.Adapters.Common.IVirtualVolume volume, ILogger logger)
        {
            return new WindowsVolumeFileSystemWrapper(volume, logger);
        }

        public WindowsVolumeFileSystemWrapper(WW.VV.Adapters.Common.IVirtualVolume volume, ILogger? logger, object? tag = null) :
            base(volume.MountPath, tag, logger: logger, deleteContents: false)
        {
            m_Volume = volume;
            m_Volume.Failure += OnVolumeFailure;

            Logger.LogInformation("WinFSP volume: initialized.");
        }

        private void OnVolumeFailure(string message)
        {
            Logger.LogWarning("Inner volume failed: {message}", message);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Logger.LogInformation("WinFSP volume: disposing...");

                m_Volume.Failure -= OnVolumeFailure;
                m_Volume?.Dispose();
                m_Volume = null!;

                Logger.LogInformation("WinFSP volume: adapter disposed.");
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// <see cref="WindowsFileSystemWrapperBase.Restart"/>
        /// </summary>
        /// <remarks>
        /// Implemented by shutting down the WinFSP volume completely, serializing internal VV volume, deserializing it again, and creating new WinFSP volume around it.
        /// </remarks>
        public override void Restart()
        {
            throw new NotImplementedException();
        }

        public void Stop()
        {
            m_Volume.Failure -= OnVolumeFailure;
            m_Volume.Dispose();
            m_Volume = null!;
        }
    }
}