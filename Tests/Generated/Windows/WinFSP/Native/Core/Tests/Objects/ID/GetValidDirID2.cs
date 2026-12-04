namespace WW.VV.Tests.Generated.Windows.WinFSP.Native.Core.Tests.Objects.ID
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class GetValidDirID2: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Get non-zero id on existing directory (2)")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/Native/Core/Tests/Objects/ID/GetValidDirID2/Wrappers_VV_Factory_CreateWrapper_VV_Writeable_ABC_1")]
		public void Wrappers_VV_Factory_CreateWrapper_VV_Writeable_ABC_1()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC_1(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.ID.GetValidDirID2, () => global::WW.VV.Wrappers.NTFS.NtfsFileSystemWrapperX.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Get non-zero id on existing directory (2)")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/Native/Core/Tests/Objects/ID/GetValidDirID2/Core_Tests_Objects_Delete_CreateWrapper_VV_WriteLayer_ABC_Readonly")]
		public void Core_Tests_Objects_Delete_CreateWrapper_VV_WriteLayer_ABC_Readonly()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Core.Tests.Objects.Delete.CreateWrapper_VV_WriteLayer_ABC_Readonly(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.ID.GetValidDirID2, () => global::WW.VV.Wrappers.NTFS.NtfsFileSystemWrapperX.Construct(wrapper));
			}
		}
	}
}
