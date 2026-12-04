using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Win32;

using System.Reflection;
using System.Runtime.Loader;
using System.Runtime.Versioning;

using WW.VV.Tests.Common;

using WW.VV.Wrappers.NTFS;
using WW.VV.Wrappers.WinFSP_VV;

namespace WW.VV.Core.Tests
{
    [TestClass]
    [SupportedOSPlatform("windows")]
    public partial class VolumeTests: TestCaseBase
    {
        [TestMethod()]
        public void VolumeTest()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                InvokeWrapperBasedTest(VolumeTestImpl, CreateWrapper_NTFS_VolumeTest(), CreateWrapper_VV_StaticLayer(), WinFSP_VVFileSystemWrapper.Create(CreateWrapper_VV_StaticLayer(), GetTestSpecificPath()));
            }
        }

        private static NtfsFileSystemWrapper CreateWrapper_NTFS_VolumeTest()
        {
            var wrapper = new NtfsFileSystemWrapper($"\\{GetTestSpecificPath()}");

            Directory.CreateDirectory($"{wrapper.Root}\\a");
            Directory.CreateDirectory($"{wrapper.Root}\\a\\b");
            File.WriteAllText($"{wrapper.Root}\\a\\b\\c", "Test");

            return wrapper;
        }

        [TestMethod()]
        public void VolumeTest_StaticLayer_HandleCollisions_File()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                InvokeWrapperBasedTest(VolumeTest_StaticLayer_HandleCollisions_FileImpl, CreateWrapper_NTFS_HandleCollisions_File(), CreateWrapper_VV_StaticLayer(), WinFSP_VVFileSystemWrapper.Create(CreateWrapper_VV_StaticLayer(), GetTestSpecificPath()));
            }
        }
        private static NtfsFileSystemWrapper CreateWrapper_NTFS_HandleCollisions_File()
        {
            var wrapper = new NtfsFileSystemWrapper(GetTestSpecificPath());

            Directory.CreateDirectory($"{wrapper.Root}\\a");
            Directory.CreateDirectory($"{wrapper.Root}\\a\\b");
            File.WriteAllText($"{wrapper.Root}\\a\\b\\c", "Test");

            File.SetAttributes($"{wrapper.Root}\\a\\b\\c", FileAttributes.ReadOnly);

            return wrapper;
        }

        [TestMethod(DisplayName = "[NTFS][P] Arbitrary operations (1)")]
        public void VolumeTests_NTFS_GeneralIO_1()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                using var wrapper = CreateNtfsWrapper_FileOperation();

                VolumeTest_LocalLayer_GeneralIOImpl(wrapper);
            }
        }
        [TestMethod(DisplayName = "[VV][P] Arbitrary operations (1)")]
        public void VolumeTests_VV_GeneralIO_1()
        {
            using var wrapper = CreateWrapper_VV_WriteLayer_Simple();

            VolumeTest_LocalLayer_GeneralIOImpl(wrapper);
        }
        [TestMethod(DisplayName = "[WinFSP][P] Arbitrary operations (1)")]
        public void VolumeTests_WinFSP_GeneralIO_1()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                //AssemblyLoadContext.Default.Resolving += CurrentDomain_AssemblyResolving;

                using var wrapper = WinFSP_VVFileSystemWrapper.Create(CreateWrapper_VV_WriteLayer_Simple(), GetTestSpecificPath());

                VolumeTest_LocalLayer_GeneralIOImpl(wrapper);
            }
        }

        private Assembly? CurrentDomain_AssemblyResolving(AssemblyLoadContext context, AssemblyName name)
        {
            if (name.Name.Equals("winfsp-msil", StringComparison.OrdinalIgnoreCase))
            {
                // Try to look the assembly up in configured path


                // Try to look the assembly up based on registry settings done by WinFSP
                string winFspInstallPathNode = "SOFTWARE\\WOW6432Node\\WinFsp";
                using RegistryKey? key = Registry.LocalMachine.OpenSubKey(winFspInstallPathNode);

                if (key?.GetValue("InstallDir") is string installDir)
                {
                    string fullPath = Path.Combine(installDir, "bin", "winfsp-msil.dll");

                    if (File.Exists(fullPath))
                    {
                        return context.LoadFromAssemblyPath(fullPath);
                    }
                }

                // Try to look the assembly up in expected WinFSP install folder

                // Try to look the assembly up in folders pointed to by $PATH$

                // :shrug: no luck
                return null;
            }

            return null;
        }

        private static NtfsFileSystemWrapper CreateNtfsWrapper_FileOperation()
        {
            return new NtfsFileSystemWrapper(GetTestSpecificPath());
        }
    }
}