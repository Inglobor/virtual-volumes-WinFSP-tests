using Microsoft.VisualStudio.TestTools.UnitTesting;

using WW.VV.Wrappers.Common;
using WW.VV.Tests.Common.Attributes;
using WW.VV.Core.Tests.Objects;

namespace WW.VV.Tests.Core.WinFSP.Objects
{
    public partial class Move : CoreTestBase
    {
        [TestCase(Label= "Move existing file")]
        [SetupRequirement(SetupRequirements.File_ABC)]
        [SetupRequirement(SetupRequirements.Object_ABD, Inverse = true)]
        [SetupRequirement(SetupRequirements.WriteableWorkspace)]
        public static void Rename_ExistingFile_1(IFileSystemWrapper wrapper)
        {
            var moveResult = wrapper.MoveFile("/a/b/c", "/a/b/d", false, out ErrorCode errorCode);

            Assert.IsTrue(moveResult);
            Assert.AreEqual(ErrorCode.Success, errorCode);

            var accessor0 = wrapper.CreateFile("/a/b/c", DesiredAccess.GenericRead, DesiredShare.Any, CreationDisposition.OpenExisting, CreationOptions.Normal, out errorCode);

            Assert.IsNull(accessor0);
            Assert.AreEqual(ErrorCode.FileNotFound, errorCode);

            var accessor = wrapper.CreateFile("/a/b/c", DesiredAccess.GenericRead, DesiredShare.Any, CreationDisposition.CreateNew, CreationOptions.Normal, out errorCode);

            Assert.IsNotNull(accessor);
            Assert.AreEqual(ErrorCode.Success, errorCode);

            bool attributesResult = wrapper.GetAttributes("/a/b/d", out FileAttributes attributes, out errorCode);

            Assert.IsTrue(attributesResult);
            Assert.AreEqual(ErrorCode.Success, errorCode);
            Assert.IsTrue((attributes == FileAttributes.Normal) || (attributes == FileAttributes.Archive));

            accessor.Dispose();
        }

        [TestCase(Label = "Move new file")]
        [SetupRequirement(SetupRequirements.WriteableWorkspace)]
        public static void Rename_NewFile_1(IFileSystemWrapper wrapper)
        {
            var accessor = wrapper.CreateFile("/aaa", DesiredAccess.GenericWrite, DesiredShare.Any, CreationDisposition.CreateNew, CreationOptions.Normal, out ErrorCode errorCode);

            Assert.IsNotNull(accessor);
            Assert.AreEqual(ErrorCode.Success, errorCode);

            accessor.Dispose();

            var moveResult = wrapper.MoveFile("/aaa", "/aaa.tmp", false, out errorCode);

            Assert.IsTrue(moveResult);
            Assert.AreEqual(ErrorCode.Success, errorCode);

            accessor = wrapper.CreateFile("/aaa", DesiredAccess.GenericRead, DesiredShare.Any, CreationDisposition.OpenExisting, CreationOptions.Normal, out errorCode);

            Assert.IsNull(accessor);
            Assert.AreEqual(ErrorCode.FileNotFound, errorCode);

            accessor = wrapper.CreateFile("/aaa.tmp", DesiredAccess.GenericRead, DesiredShare.Any, CreationDisposition.OpenExisting, CreationOptions.Normal, out errorCode);

            Assert.IsNotNull(accessor);
            Assert.AreEqual(ErrorCode.Success, errorCode);

            accessor.Dispose();
        }

        [TestCase(Label = "Move existing file to existing file")]
        [SetupRequirement(SetupRequirements.File_ABC)]
        [SetupRequirement(SetupRequirements.Object_ABD, Inverse = true)]
        [SetupRequirement(SetupRequirements.WriteableWorkspace)]
        public static void Rename_ExistingFile_To_ExistingFile(IFileSystemWrapper wrapper)
        {
            var accessor0 = wrapper.CreateFile("/a/b/d", DesiredAccess.GenericRead, DesiredShare.Any, CreationDisposition.CreateAlways, CreationOptions.Normal, out ErrorCode errorCode);

            Assert.IsNotNull(accessor0);
            Assert.AreEqual(ErrorCode.Success, errorCode);

            accessor0.Dispose();

            var moveResult = wrapper.MoveFile("/a/b/c", "/a/b/d", true, out errorCode);

            Assert.IsTrue(moveResult);
            Assert.AreEqual(ErrorCode.Success, errorCode);

            var accessor1 = wrapper.CreateFile("/a/b/c", DesiredAccess.GenericRead, DesiredShare.Any, CreationDisposition.OpenExisting, CreationOptions.Normal, out errorCode);

            Assert.IsNull(accessor1);
            Assert.AreEqual(ErrorCode.FileNotFound, errorCode);

            var accessor = wrapper.CreateFile("/a/b/c", DesiredAccess.GenericRead, DesiredShare.Any, CreationDisposition.CreateNew, CreationOptions.Normal, out errorCode);

            Assert.IsNotNull(accessor);
            Assert.AreEqual(ErrorCode.Success, errorCode);

            bool attributesResult = wrapper.GetAttributes("/a/b/d", out FileAttributes attributes, out errorCode);

            Assert.IsTrue(attributesResult);
            Assert.AreEqual(ErrorCode.Success, errorCode);
            Assert.IsTrue((attributes == FileAttributes.Normal) || (attributes == FileAttributes.Archive));

            accessor.Dispose();
        }
    }
}