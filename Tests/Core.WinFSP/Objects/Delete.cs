using Microsoft.VisualStudio.TestTools.UnitTesting;

using System.Runtime.Versioning;

using WW.VV.Tests.Common;
using WW.VV.Tests.Common.Attributes;
using WW.VV.Wrappers.Common;
using WW.VV.Wrappers.NTFS;
using WW.VV.Wrappers.VV;
using WW.VV.Wrappers.WinFSP_VV;

namespace WW.VV.Core.Tests.Objects
{
    [TestClass]
    [SupportedOSPlatform("windows")]
    public partial class Delete : TestCaseBase
    {
        [TestMethod(DisplayName = "[NTFS][P] Delete on existing file")]
        public void Delete_AccessibleFile_NTFS()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = CoreTestBase.CreateWrapper_NTFS_File_Existing();

                Delete_AccessibleFile_1(NtfsFileSystemWrapperX.Construct(() => wrapper));
            }
        }

        [TestMethod(DisplayName = "[VV][P] Delete on existing file")]
        public void Delete_AccessibleFile_VV()
        {
            using var wrapper = WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC_1();

            Delete_AccessibleFile_1(wrapper);
        }

        [TestMethod(DisplayName = "[WinFSP][P] Delete on existing file")]
        public void Delete_AccessibleFile_WinFSP()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = CreateWrapper_WinFSP_WriteLayer_ABC();

                Delete_AccessibleFile_1(wrapper);
            }
        }

        [TestMethod(DisplayName = "[NTFS][N] Delete on read-only file")]
        public void Delete_ReadOnlyFile_NTFS()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = CreateWrapper_NTFS_File_ExistingReadOnly();

                Delete_ReadOnlyFile_1(NtfsFileSystemWrapperX.Construct(() => wrapper));
            }
        }

        [TestMethod(DisplayName = "[NTFS][N] Delete on read-only file (2)")]
        public void Delete_ReadOnlyFile_NTFS_2()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = CreateWrapper_NTFS_File_ExistingReadOnly();

                Delete_ReadOnlyFile_2(NtfsFileSystemWrapperX.Construct(() => wrapper));
            }
        }
        [TestMethod(DisplayName = "[VV][N] Delete on read-only file")]
        public void Delete_ReadOnlyFile_VV()
        {
            using var wrapper = CreateWrapper_VV_WriteLayer_ABC_Readonly();

            Delete_ReadOnlyFile_1(wrapper);
        }
        [TestMethod(DisplayName = "[VV][N] Delete on read-only file (2)")]
        public void Delete_ReadOnlyFile_VV_2()
        {
            using var wrapper = CreateWrapper_VV_WriteLayer_ABC_Readonly();

            Delete_ReadOnlyFile_2(wrapper);
        }

        [TestMethod(DisplayName = "[WinFSP][N] Delete on read-only file")]
        public void Delete_ReadOnlyFile_WinFSP()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = CreateWrapper_WinFSP_WriteLayer_ABC_Readonly();

                Delete_ReadOnlyFile_1(wrapper);
            }
        }
        [TestMethod(DisplayName = "[WinFSP][N] Delete on read-only file (2)")]
        public void Delete_ReadOnlyFile_WinFSP_2()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = CreateWrapper_WinFSP_WriteLayer_ABC_Readonly();

                Delete_ReadOnlyFile_2(wrapper);
            }
        }

        [TestMethod(DisplayName = "[VV][N] Delete on static file")]
        public void Delete_StaticFile_VV()
        {
            using var wrapper = WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Static_ABC();

            Delete_ReadOnlyFile_1(wrapper);
        }
        [TestMethod(DisplayName = "[WinFSP][N] Delete on static file")]
        public void Delete_StaticFile_WinFSP()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = CreateWrapper_WinFSP_StaticLayer_ABC();

                Delete_ReadOnlyFile_1(wrapper);
            }
        }
        [TestMethod(DisplayName = "[NTFS][P] Delete on absent file")]
        public void Delete_AbsentFile_NTFS()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = CoreTestBase.CreateWrapper_NTFS_File_Existing();

                Delete_AbsentFile_1(NtfsFileSystemWrapperX.Construct(() => wrapper));
            }
        }

        [TestMethod(DisplayName = "[VV][P] Delete on absent file")]
        public void Delete_AbsentFile_VV()
        {
            using var wrapper = WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC_1();

            Delete_AbsentFile_1(wrapper);
        }

        [TestMethod(DisplayName = "[WinFSP][P] Delete on absent file")]
        public void Delete_AbsentFile_WinFSP()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = CreateWrapper_WinFSP_WriteLayer_ABC();

                Delete_AbsentFile_1(wrapper);
            }
        }

        [TestMethod(DisplayName = "[NTFS][P] Delete on existing directory")]
        public void Delete_ExistingDirectory_NTFS()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = CoreTestBase.CreateWrapper_NTFS_File_Existing();

                Delete_EmptyDirectory_1(NtfsFileSystemWrapperX.Construct(() => wrapper));
            }
        }
        [TestMethod(DisplayName = "[VV][P] Delete on existing directory")]
        public void Delete_ExistingDirectory_VV()
        {
            using var wrapper = WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC_1();

            Delete_EmptyDirectory_1(wrapper);
        }
        [TestMethod(DisplayName = "[WinFSP][P] Delete on existing directory")]
        public void Delete_ExistingDirectory_WinFSP()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = CreateWrapper_WinFSP_WriteLayer_ABC();

                Delete_EmptyDirectory_1(wrapper);
            }
        }
        [TestMethod(DisplayName = "[NTFS][P] Delete on non-empty directory")]
        public void Delete_NonEmptyDirectory_NTFS()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = CoreTestBase.CreateWrapper_NTFS_File_Existing();

                Delete_NonEmptyDirectory_1(NtfsFileSystemWrapperX.Construct(() => wrapper));
            }
        }
        [TestMethod(DisplayName = "[VV][P] Delete on non-empty directory")]
        public void Delete_NonEmptyDirectory_VV()
        {
            using var wrapper = WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC_1();

            Delete_NonEmptyDirectory_1(wrapper);
        }
        [TestMethod(DisplayName = "[WinFSP][P] Delete on non-empty directory")]
        public void Delete_NonEmptyDirectory_WinFSP()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = CreateWrapper_WinFSP_WriteLayer_ABC();

                Delete_NonEmptyDirectory_1(wrapper);
            }
        }

        public static WinFSP_VVFileSystemWrapper CreateWrapper_WinFSP_WriteLayer_ABC()
        {
            return WinFSP_VVFileSystemWrapper.Create(WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC_1(), GetTestSpecificPath());
        }

        [TestSetup(PlatformTag = "VV", ContentPlatform = ContentSource.VV)]
        [SetupProvision(SetupRequirements.File_ABC_Readonly)]
        [SetupProvision(SetupRequirements.Dir_AB)]
        [SetupProvision(SetupRequirements.Content_ABX)]
        [SetupProvision(SetupRequirements.Directory_AF)]
        [SetupProvision(SetupRequirements.WriteableWorkspace)]
        public static VvApiContentAdapter CreateWrapper_VV_WriteLayer_ABC_Readonly()
        {
            var wrapper = WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Writeable_ABC_1();

            using var file = wrapper.CreateFile("/a/b/c", DesiredAccess.GenericWrite, DesiredShare.Any, CreationDisposition.OpenExisting, CreationOptions.Normal, out var error);

            Assert.IsNotNull(file);
            Assert.AreEqual(ErrorCode.Success, error);

            file.SetAttributes(FileAttributes.ReadOnly, out error);

            Assert.AreEqual(ErrorCode.Success, error);

            return wrapper;
        }
        public static WinFSP_VVFileSystemWrapper CreateWrapper_WinFSP_WriteLayer_ABC_Readonly()
        {
            return WinFSP_VVFileSystemWrapper.Create(CreateWrapper_VV_WriteLayer_ABC_Readonly(), GetTestSpecificPath());
        }
        
        [TestSetup(PlatformTag = "NTFS", ContentPlatform = ContentSource.PhysicalFileSystem)]
        [SetupProvision(SetupRequirements.File_ABC_Readonly)]
        [SetupProvision(SetupRequirements.Dir_AB)]
        [SetupProvision(SetupRequirements.Content_ABX)]
        [SetupProvision(SetupRequirements.Directory_AF)]
        [SetupProvision(SetupRequirements.WriteableWorkspace)]
        [SetupProvision(SetupRequirements.IsWinAPICompatible)]
        public static WinApiContentAdapter CreateWrapper_NTFS_File_ExistingReadOnly()
        {
            var wrapper = CoreTestBase.CreateWrapper_NTFS_File_Existing();

            File.SetAttributes(Path.Combine(wrapper.Root, "a", "b", "c"), FileAttributes.ReadOnly);

            return wrapper;
        }

        public static WinFSP_VVFileSystemWrapper CreateWrapper_WinFSP_StaticLayer_ABC()
        {
            return WinFSP_VVFileSystemWrapper.Create(WW.VV.Wrappers.VV.Factory.CreateWrapper_VV_Static_ABC(), GetTestSpecificPath());
        }

        [TestCase(Label = "Delete on existing file")]
        [SetupRequirement(SetupRequirements.File_ABC)]
        [SetupRequirement(SetupRequirements.WriteableWorkspace)]
        public static void Delete_AccessibleFile_1(IFileSystemWrapper wrapper)
        {
            var deleteResult = wrapper.DeleteFile("/a/b/c", out ErrorCode errorCode);

            Assert.IsTrue(deleteResult);
            Assert.AreEqual(ErrorCode.Success, errorCode);

            var accessor = wrapper.CreateFile("/a/b/c", DesiredAccess.GenericRead, DesiredShare.Any, CreationDisposition.OpenExisting, CreationOptions.Normal, out errorCode);

            Assert.AreEqual(ErrorCode.FileNotFound, errorCode, $"Unexpected error code '{errorCode}'");
            Assert.IsNull(accessor);
        }
        [TestCase(Label = "Delete on read-only file")]
        [TestCaseEnvironment(OS = TargetOS.Windows, Description ="Read-only flag does not work the same way on Windows and in Unix.")]
        [SetupRequirement(SetupRequirements.File_ABC_Readonly)]
        [SetupRequirement(SetupRequirements.WriteableWorkspace)]
        public static void Delete_ReadOnlyFile_1(IFileSystemWrapper wrapper)
        {
            var deleteResult = wrapper.DeleteFile("/a/b/c", out ErrorCode errorCode);

            Assert.IsFalse(deleteResult);
            Assert.AreEqual(ErrorCode.AccessDenied, errorCode);
        }
        [TestCase(Label = "Delete on file in read-only FS")]
        [SetupRequirement(SetupRequirements.File_ABC)]
        [SetupRequirement(SetupRequirements.NonWriteableWorkspace)]
        public static void Delete_ReadOnlyFile_1_1(IFileSystemWrapper wrapper)
        {
            Delete_ReadOnlyFile_1(wrapper);
        }

        [TestCase(Label = "Delete on read-only file (2)")]
        [TestCaseEnvironment(OS = TargetOS.Windows, IoAdapter = OsIoAdapter.Native, Description = "Delete flag does not work in DotNet/Unix?")]
        [SetupRequirement(SetupRequirements.File_ABC_Readonly)]
        [SetupRequirement(SetupRequirements.WriteableWorkspace)]
        public static void Delete_ReadOnlyFile_2(IFileSystemWrapper wrapper)
        {
            var accessor = wrapper.CreateFile("/a/b/c", DesiredAccess.Delete, DesiredShare.Any, CreationDisposition.OpenExisting, CreationOptions.Normal, out ErrorCode errorCode);

            Assert.IsNotNull(accessor);
            Assert.AreEqual(ErrorCode.Success, errorCode);

            bool setResult = accessor.SetDeleteFlag(true, out errorCode);

            Assert.IsFalse(setResult);
            Assert.AreEqual(ErrorCode.AccessDenied, errorCode);

            accessor.Dispose();
        }
        [TestCase(Label = "Delete on non-existing file")]
        [SetupRequirement(SetupRequirements.Dir_AB)]
        [SetupRequirement(SetupRequirements.File_ABD, Inverse = true)]
        [SetupRequirement(SetupRequirements.Dir_AC, Inverse = true)]
        [SetupRequirement(SetupRequirements.WriteableWorkspace)]
        public static void Delete_AbsentFile_1(IFileSystemWrapper wrapper)
        {
            {
                var deleteResult = wrapper.DeleteFile("/a/b/d", out ErrorCode errorCode);

                Assert.IsFalse(deleteResult);
                Assert.AreEqual(ErrorCode.FileNotFound, errorCode);
            }

            {
                var deleteResult = wrapper.DeleteFile("/a/c/d", out ErrorCode errorCode);

                Assert.IsFalse(deleteResult);
                Assert.AreEqual(ErrorCode.PathNotFound, errorCode);
            }
        }
        [TestCase(Label = "Delete on empty dir")]
        [SetupRequirement(SetupRequirements.Directory_AF)]
        [SetupRequirement(SetupRequirements.WriteableWorkspace)]
        public static void Delete_EmptyDirectory_1(IFileSystemWrapper wrapper)
        {
            var deleteResult = wrapper.DeleteDirectory("/a/f", out ErrorCode errorCode);

            Assert.IsTrue(deleteResult);
            Assert.AreEqual(ErrorCode.Success, errorCode);
        }
        [TestCase(Label = "Delete on empty dir")]
        [SetupRequirement(SetupRequirements.Dir_AB)]
        [SetupRequirement(SetupRequirements.Content_ABX)]
        [SetupRequirement(SetupRequirements.WriteableWorkspace)]
        public static void Delete_NonEmptyDirectory_1(IFileSystemWrapper wrapper)
        {
            var deleteResult = wrapper.DeleteDirectory("/a/b", out ErrorCode errorCode);

            Assert.IsFalse(deleteResult);
            Assert.AreEqual(ErrorCode.DirectoryNotEmpty, errorCode);
        }
    }
}