namespace WW.VV.Tests.Generated.Windows.WinFSP.DotNet.Core.Tests.Objects.Move
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class Rename_ExistingFile_To_ExistingFile: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Move existing file to existing file")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/DotNet/Core/Tests/Objects/Move/Rename_ExistingFile_To_ExistingFile/Wrappers_VV_Factory_CreateWrapper_VV_Writeable_ABC_1")]
		public void Wrappers_VV_Factory_CreateWrapper_VV_Writeable_ABC_1()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC_1(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.Move.Rename_ExistingFile_To_ExistingFile, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Move existing file to existing file")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/DotNet/Core/Tests/Objects/Move/Rename_ExistingFile_To_ExistingFile/Layers_LocalMirror_Tests_Setups_LM_L__ABC__1")]
		public void Layers_LocalMirror_Tests_Setups_LM_L__ABC__1()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Layers.LocalMirror.Tests.Setups.LM_L__ABC__1(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.Move.Rename_ExistingFile_To_ExistingFile, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Move existing file to existing file")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/DotNet/Core/Tests/Objects/Move/Rename_ExistingFile_To_ExistingFile/Layers_PerforceMirror_Tests_Setups_LM_L__ABC__1")]
		public void Layers_PerforceMirror_Tests_Setups_LM_L__ABC__1()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Layers.PerforceMirror.Tests.Setups.LM_L__ABC__1(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.Move.Rename_ExistingFile_To_ExistingFile, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "Move existing file to existing file")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/DotNet/Core/Tests/Objects/Move/Rename_ExistingFile_To_ExistingFile/Core_Tests_Objects_Attributes_CreateWrapper_VV_WriteAndStaticLayer_ABC")]
		public void Core_Tests_Objects_Attributes_CreateWrapper_VV_WriteAndStaticLayer_ABC()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Core.Tests.Objects.Attributes.CreateWrapper_VV_WriteAndStaticLayer_ABC(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.Move.Rename_ExistingFile_To_ExistingFile, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
	}
}
