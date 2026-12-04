namespace WW.VV.Tests.Generated.Windows.WinFSP.DotNet.Core.Tests.Objects.ExtendedAttributes
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class ListEAsOnNewFile: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("windows")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] List attributes on new file without attributes")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Windows/WinFSP/DotNet/Core/Tests/Objects/ExtendedAttributes/ListEAsOnNewFile/Wrappers_VV_Factory_CreateMinimalWrapper")]
		public void Wrappers_VV_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::WW.VV.Wrappers.VV.Factory.CreateMinimalWrapper(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.ExtendedAttributes.ListEAsOnNewFile, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
	}
}
