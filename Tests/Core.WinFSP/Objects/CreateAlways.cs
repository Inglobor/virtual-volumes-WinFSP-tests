using Microsoft.VisualStudio.TestTools.UnitTesting;

using System.Runtime.Versioning;

using WW.VV.Tests.Common;
using WW.VV.Tests.Common.Attributes;
using WW.VV.Wrappers.Common;
using WW.VV.Wrappers.WinFSP_VV;

namespace WW.VV.Core.Tests.Objects
{
    [TestClass]
    [SupportedOSPlatform("windows")]
    public partial class CreateAlways : TestCaseBase
    {
        [TestCase(Label = "CreateAlways on file in read-only FS")]
        [SetupRequirement(SetupRequirements.File_ABC)]
        [SetupRequirement(SetupRequirements.NonWriteableWorkspace)]
        public static void CreateAlways_ReadOnlyFile_1(IFileSystemWrapper wrapper)
        {
            CreateAlways_ReadOnlyFile(wrapper);
        }

        [TestCase(Label = "CreateAlways on read-only file")]
        [SetupRequirement(SetupRequirements.File_ABC_Readonly)]
        [SetupRequirement(SetupRequirements.WriteableWorkspace)]
        public static void CreateAlways_ReadOnlyFile(IFileSystemWrapper wrapper)
        {
            var accessor = wrapper.CreateFile("/a/b/c", DesiredAccess.GenericRead, DesiredShare.Read, CreationDisposition.CreateAlways, CreationOptions.Normal, out ErrorCode result);

            Assert.IsNull(accessor);
            Assert.AreEqual(ErrorCode.AccessDenied, result);
        }
        [TestCase(Label = "CreateAlways on non-existent file in writeable layer")]
        [SetupRequirement(SetupRequirements.Object_ABD, Inverse = true)]
        [SetupRequirement(SetupRequirements.Dir_AB)]
        [SetupRequirement(SetupRequirements.WriteableWorkspace)]
        public static void CreateAlways_NewFile(IFileSystemWrapper wrapper)
        {
            var accessor = wrapper.CreateFile("/a/b/d", DesiredAccess.GenericRead, DesiredShare.Read, CreationDisposition.CreateAlways, CreationOptions.Normal, out ErrorCode result);

            Assert.IsNotNull(accessor);
            Assert.AreEqual(ErrorCode.Success, result);

            accessor.Dispose();
        }

        [TestCase(Label = "CreateAlways on writeable file in writeable layer")]
        [SetupRequirement(SetupRequirements.File_ABC)]
        [SetupRequirement(SetupRequirements.WriteableWorkspace)]
        public static void CreateAlways_ExistingFile(IFileSystemWrapper wrapper)
        {
            var accessor = wrapper.CreateFile("/a/b/c", DesiredAccess.GenericRead, DesiredShare.Read, CreationDisposition.CreateAlways, CreationOptions.Normal, out ErrorCode result);

            Assert.IsNotNull(accessor);
            Assert.AreEqual(ErrorCode.AlreadyExists, result);

            accessor.Dispose();
        }

        [TestMethod(DisplayName = "[NTFS][N] CreateAlways on read-only file")]
        public void CreateAlways_ReadOnlyFile_NTFS()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = WW.VV.Wrappers.NTFS.Factory.CreateWrapper_NTFS_File_ExistingReadOnly();

                CreateAlways_ReadOnlyFile(wrapper);
            }
        }
        [TestMethod(DisplayName = "[VV][N] CreateAlways on file in read-only layer")]
        public void CreateAlways_ReadOnlyFile_VV_1()
        {
            using var wrapper = WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Static_ABC();

            CreateAlways_ReadOnlyFile(wrapper);
        }
        [TestMethod(DisplayName = "[VV][N] CreateAlways on read-only file in writeable layer")]
        public void CreateAlways_ReadOnlyFile_VV_2()
        {
            using var wrapper = WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC_Readonly();

            CreateAlways_ReadOnlyFile(wrapper);
        }
        [TestMethod(DisplayName = "[WinFSP][N] CreateAlways on file in read-only layer")]
        public void CreateAlways_ReadOnlyFile_WinFSP_1()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = WinFSP_VVFileSystemWrapper.Create(WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Static_ABC(), GetTestSpecificPath());

                CreateAlways_ReadOnlyFile(wrapper);
            }
        }
        [TestMethod(DisplayName = "[WinFSP][N] CreateAlways on read-only file in writeable layer")]
        public void CreateAlways_ReadOnlyFile_WinFSP_2()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = WinFSP_VVFileSystemWrapper.Create(WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC_Readonly(), GetTestSpecificPath());

                CreateAlways_ReadOnlyFile(wrapper);
            }
        }
        [TestMethod(DisplayName = "[NTFS][P] CreateAlways on non-existent file in writeable layer")]
        public void CreateAlways_NewFile_NTFS()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = WW.VV.Wrappers.NTFS.Factory.CreateWrapper_NTFS_File_Existing();

                CreateAlways_NewFile(wrapper);
            }
        }
        [TestMethod(DisplayName = "[NTFS][P] CreateAlways on writeable file in writeable layer")]
        public void CreateAlways_WriteableFile_NTFS()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = WW.VV.Wrappers.NTFS.Factory.CreateWrapper_NTFS_File_Existing();

                CreateAlways_ExistingFile(wrapper);
            }
        }

        [TestMethod(DisplayName = "[VV][P] CreateAlways on non-existent file in writeable layer")]
        public void CreateAlways_NewFile_VV_1()
        {
            using var wrapper = WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC();

            CreateAlways_NewFile(wrapper);
        }
        [TestMethod(DisplayName = "[VV][P] CreateAlways on writeable file in writeable layer")]
        public void CreateAlways_WriteableFile_VV_1()
        {
            using var wrapper = WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC();

            CreateAlways_ExistingFile(wrapper);
        }
        [TestMethod(DisplayName = "[WinFSP][P] CreateAlways on non-existent file in writeable layer")]
        public void CreateAlways_NewFile_WinFSP_1()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = WinFSP_VVFileSystemWrapper.Create(WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC(), GetTestSpecificPath());

                CreateAlways_NewFile(wrapper);
            }
        }
        [TestMethod(DisplayName = "[WinFSP][P] CreateAlways on writeable file in writeable layer")]
        public void CreateAlways_WriteableFile_WinFSP_1()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = WinFSP_VVFileSystemWrapper.Create(WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC(), GetTestSpecificPath());

                CreateAlways_ExistingFile(wrapper);
            }
        }
    }
}