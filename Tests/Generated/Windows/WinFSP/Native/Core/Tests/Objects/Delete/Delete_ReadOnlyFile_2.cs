namespace WW.VV.Tests.Generated.Windows.WinFSP.Native.Core.Tests.Objects.Delete
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class Delete_ReadOnlyFile_2: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Delete on read-only file (2)")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/Native/Core/Tests/Objects/Delete/Delete_ReadOnlyFile_2/Layers_LocalMirror_Tests_Setups_LM_L__ABC_RO__1")]
		public void Layers_LocalMirror_Tests_Setups_LM_L__ABC_RO__1()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Layers.LocalMirror.Tests.Setups.LM_L__ABC_RO__1(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.Delete.Delete_ReadOnlyFile_2, () => global::WW.VV.Wrappers.NTFS.NtfsFileSystemWrapperX.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Delete on read-only file (2)")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/Native/Core/Tests/Objects/Delete/Delete_ReadOnlyFile_2/Layers_LocalMirror_Tests_Setups_LM_L__ABC_RO__2")]
		public void Layers_LocalMirror_Tests_Setups_LM_L__ABC_RO__2()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Layers.LocalMirror.Tests.Setups.LM_L__ABC_RO__2(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.Delete.Delete_ReadOnlyFile_2, () => global::WW.VV.Wrappers.NTFS.NtfsFileSystemWrapperX.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Delete on read-only file (2)")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/Native/Core/Tests/Objects/Delete/Delete_ReadOnlyFile_2/Layers_PerforceMirror_Tests_Setups_LM_L__ABC_RO__1")]
		public void Layers_PerforceMirror_Tests_Setups_LM_L__ABC_RO__1()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Layers.PerforceMirror.Tests.Setups.LM_L__ABC_RO__1(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.Delete.Delete_ReadOnlyFile_2, () => global::WW.VV.Wrappers.NTFS.NtfsFileSystemWrapperX.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Delete on read-only file (2)")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/Native/Core/Tests/Objects/Delete/Delete_ReadOnlyFile_2/Core_Tests_Objects_Delete_CreateWrapper_VV_WriteLayer_ABC_Readonly")]
		public void Core_Tests_Objects_Delete_CreateWrapper_VV_WriteLayer_ABC_Readonly()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Core.Tests.Objects.Delete.CreateWrapper_VV_WriteLayer_ABC_Readonly(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.Delete.Delete_ReadOnlyFile_2, () => global::WW.VV.Wrappers.NTFS.NtfsFileSystemWrapperX.Construct(wrapper));
			}
		}
	}
}
