namespace WW.VV.Tests.Generated.Windows.WinFSP.Native.Core.Tests.Objects.ID
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class CheckFileIDAfterCreateAlways: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Check ID differs after re-creating file")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/Native/Core/Tests/Objects/ID/CheckFileIDAfterCreateAlways/Wrappers_VV_Factory_CreateWrapper_VV_Writeable_ABC_1")]
		public void Wrappers_VV_Factory_CreateWrapper_VV_Writeable_ABC_1()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC_1(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.ID.CheckFileIDAfterCreateAlways, () => global::WW.VV.Wrappers.NTFS.NtfsFileSystemWrapperX.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Check ID differs after re-creating file")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/Native/Core/Tests/Objects/ID/CheckFileIDAfterCreateAlways/Layers_LocalMirror_Tests_Setups_LM_L__ABC__1")]
		public void Layers_LocalMirror_Tests_Setups_LM_L__ABC__1()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Layers.LocalMirror.Tests.Setups.LM_L__ABC__1(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.ID.CheckFileIDAfterCreateAlways, () => global::WW.VV.Wrappers.NTFS.NtfsFileSystemWrapperX.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Check ID differs after re-creating file")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/Native/Core/Tests/Objects/ID/CheckFileIDAfterCreateAlways/Layers_PerforceMirror_Tests_Setups_LM_L__ABC__1")]
		public void Layers_PerforceMirror_Tests_Setups_LM_L__ABC__1()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Layers.PerforceMirror.Tests.Setups.LM_L__ABC__1(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.ID.CheckFileIDAfterCreateAlways, () => global::WW.VV.Wrappers.NTFS.NtfsFileSystemWrapperX.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "Check ID differs after re-creating file")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/Native/Core/Tests/Objects/ID/CheckFileIDAfterCreateAlways/Core_Tests_Objects_Attributes_CreateWrapper_VV_WriteAndStaticLayer_ABC")]
		public void Core_Tests_Objects_Attributes_CreateWrapper_VV_WriteAndStaticLayer_ABC()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Core.Tests.Objects.Attributes.CreateWrapper_VV_WriteAndStaticLayer_ABC(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.ID.CheckFileIDAfterCreateAlways, () => global::WW.VV.Wrappers.NTFS.NtfsFileSystemWrapperX.Construct(wrapper));
			}
		}
	}
}
