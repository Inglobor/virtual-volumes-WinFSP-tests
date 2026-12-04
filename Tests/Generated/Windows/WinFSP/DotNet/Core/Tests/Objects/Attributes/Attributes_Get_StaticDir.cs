namespace WW.VV.Tests.Generated.Windows.WinFSP.DotNet.Core.Tests.Objects.Attributes
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class Attributes_Get_StaticDir: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Get attributes on existing directory from static layer")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/DotNet/Core/Tests/Objects/Attributes/Attributes_Get_StaticDir/Wrappers_VV_Factory_CreateWrapper_VV_Static_ABC")]
		public void Wrappers_VV_Factory_CreateWrapper_VV_Static_ABC()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Static_ABC(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.Attributes.Attributes_Get_StaticDir, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Get attributes on existing directory from static layer")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/DotNet/Core/Tests/Objects/Attributes/Attributes_Get_StaticDir/Layers_LocalMirror_Tests_Setups_CreateWrapper_VV_Static_ABC_1")]
		public void Layers_LocalMirror_Tests_Setups_CreateWrapper_VV_Static_ABC_1()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Layers.LocalMirror.Tests.Setups.CreateWrapper_VV_Static_ABC_1(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.Attributes.Attributes_Get_StaticDir, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Get attributes on existing directory from static layer")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/DotNet/Core/Tests/Objects/Attributes/Attributes_Get_StaticDir/Layers_LocalMirror_Tests_Setups_CreateWrapper_VV_Static_ABC_2")]
		public void Layers_LocalMirror_Tests_Setups_CreateWrapper_VV_Static_ABC_2()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Layers.LocalMirror.Tests.Setups.CreateWrapper_VV_Static_ABC_2(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.Attributes.Attributes_Get_StaticDir, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Get attributes on existing directory from static layer")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/DotNet/Core/Tests/Objects/Attributes/Attributes_Get_StaticDir/Layers_PerforceMirror_Tests_Setups_CreateWrapper_VV_Static_ABC_1")]
		public void Layers_PerforceMirror_Tests_Setups_CreateWrapper_VV_Static_ABC_1()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Layers.PerforceMirror.Tests.Setups.CreateWrapper_VV_Static_ABC_1(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.Attributes.Attributes_Get_StaticDir, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Get attributes on existing directory from static layer")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/DotNet/Core/Tests/Objects/Attributes/Attributes_Get_StaticDir/Layers_PerforceMirror_Tests_Setups_CreateWrapper_VV_Static_ABC_2")]
		public void Layers_PerforceMirror_Tests_Setups_CreateWrapper_VV_Static_ABC_2()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Layers.PerforceMirror.Tests.Setups.CreateWrapper_VV_Static_ABC_2(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.Attributes.Attributes_Get_StaticDir, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
	}
}
