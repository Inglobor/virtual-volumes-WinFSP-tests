namespace WW.VV.Tests.Generated.Windows.WinFSP.DotNet.Core.Tests.IO.ReadFile_2
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class ReadFileContent: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Read")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/DotNet/Core/Tests/IO/ReadFile_2/ReadFileContent/Core_Tests_IO_ReadFile_2_ConstructVVWrapper")]
		public void Core_Tests_IO_ReadFile_2_ConstructVVWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Core.Tests.IO.ReadFile_2.ConstructVVWrapper(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.IO.ReadFile_2.ReadFileContent, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
	}
}
