namespace WW.VV.Tests.Generated.Windows.WinFSP.Native.Core.Tests.IO.ReadFile
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class ReadDirectoryContent: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Read directory")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/Native/Core/Tests/IO/ReadFile/ReadDirectoryContent/Core_Tests_IO_ReadFile_ConstructVVWrapper")]
		public void Core_Tests_IO_ReadFile_ConstructVVWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Core.Tests.IO.ReadFile.ConstructVVWrapper(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.IO.ReadFile.ReadDirectoryContent, () => global::WW.VV.Wrappers.NTFS.NtfsFileSystemWrapperX.Construct(wrapper));
			}
		}
	}
}
