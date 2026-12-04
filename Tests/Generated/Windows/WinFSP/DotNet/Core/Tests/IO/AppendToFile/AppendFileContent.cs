namespace WW.VV.Tests.Generated.Windows.WinFSP.DotNet.Core.Tests.IO.AppendToFile
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class AppendFileContent: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Append file content")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/DotNet/Core/Tests/IO/AppendToFile/AppendFileContent/Core_Tests_IO_AppendToFile_ConstructVvApiAdapter")]
		public void Core_Tests_IO_AppendToFile_ConstructVvApiAdapter()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Core.Tests.IO.AppendToFile.ConstructVvApiAdapter(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.IO.AppendToFile.AppendFileContent, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
	}
}
