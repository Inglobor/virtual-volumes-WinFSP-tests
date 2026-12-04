namespace WW.VV.Tests.Generated.Windows.WinFSP.DotNet.Tests.Core.Objects.CreateDirectories
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class CreateDirectory: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Creates directories")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/DotNet/Tests/Core/Objects/CreateDirectories/CreateDirectory/Wrappers_VV_Factory_CreateMinimalWrapper")]
		public void Wrappers_VV_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Wrappers.VV.Factory.CreateMinimalWrapper(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Tests.Core.Objects.CreateDirectories.CreateDirectory, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
	}
}
