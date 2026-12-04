using System.Reflection;
using System.Text;

using WW.VV.Tests.Common;

using Microsoft.Extensions.Logging;

namespace WW.VV.Tests.Generator.WinFSP;

public class Generator: WW.VV.Tests.Generator.Generator
{
    public Generator(ILogger logger):
        base(logger)
    {
    }

    //const string GeneratedContentRootArg = "ContentRoot";
    //const string ConfigArg = "Config";

    //const string ignoredPrefix = "WW.VV.";

    //private GeneratorConfiguration? m_GeneratorConfig;
    //private string m_ContentRoot;

    protected override bool TryGenerateTestForVirtualContent(ConfigEntry config, TestCaseMetadata testCase, StringBuilder testFileBody, string sourceMethodLabel, Tests.Generator.TestSetupContext setupContext, string testCaseLogicalPath)
    {
        bool generatedAnything = false;

        switch (config.VolumeIo)
        {
            case "WinFSP":
                generatedAnything |= TryGenerateWinFspTest(config, testCase, testFileBody, sourceMethodLabel, setupContext, testCaseLogicalPath);

                break;

            default:
                generatedAnything = base.TryGenerateTestForVirtualContent(config, testCase, testFileBody, sourceMethodLabel, setupContext, testCaseLogicalPath);
                break;
        }

        return generatedAnything;
    }

//    public int Run(string[] args)
//    {
//        ParseArguments(args);

//        System.Diagnostics.Debug.Assert(m_GeneratorConfig != null, "Config should be valid at this point");

//        LoadTestSources();
//        CheckDuplicateSetups();

//        foreach (var config in m_GeneratorConfig.Entries)
//        {
//            string genRoot = $@"{m_ContentRoot}{Path.DirectorySeparatorChar}{config.LogicalPath}{Path.DirectorySeparatorChar}";

//            if (System.IO.Directory.Exists(genRoot))
//            {
//                System.IO.Directory.Delete(genRoot, true);
//            }

//            foreach (var testCase in m_TestCases.Where(t => t.Valid))
//            {
//                string trimmedNamespacePath = (testCase.Namespace.StartsWith(ignoredPrefix) ? testCase.Namespace[ignoredPrefix.Length..] : testCase.Namespace);
//                string testFileDirPath = $"{genRoot}{trimmedNamespacePath.Replace('.', '\\')}";
//                string testFileName = $"{testCase.Method.Name}.cs";
//                string fullTestFilePath = $"{testFileDirPath}\\{testFileName}";

//                string testCaseLogicalPathPrefix = Path.Combine(config.LogicalPath ?? string.Empty, trimmedNamespacePath.Replace('.', Path.DirectorySeparatorChar), testCase.Method.Name).Replace('\\', '/');

//                Console.WriteLine($"Writing '{testCaseLogicalPathPrefix}'...");

//                StringBuilder testFileBody = new();

//                testFileBody.AppendLine($"namespace {ignoredPrefix}Tests.Generated.{config.NamespacePrefix}{trimmedNamespacePath}");
//                testFileBody.AppendLine("{");
//                testFileBody.AppendLine("\t[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]");
//                testFileBody.AppendLine($"\tpublic class {testCase.Method.Name}: WW.VV.Tests.Common.TestCaseBase");
//                testFileBody.AppendLine("\t{");

//                string sourceMethodLabel = testCase.Label ?? testCase.Method.Name;
//                bool generatedAnything = false;

//                var setups = m_TestSetups.Where(s => s.Valid & s.Setup.ContentPlatform == config.ContentSource && s.Setup.ExplicitTestsOnly == false);

//                foreach (var setupContext in setups)
//                {
//                    // I care about:
//                    // - What content source should be used for this config (VV vs. physical) -- governed by generator config vs. test setup
//                    // - What OS is being targeted (Windows, Linux, ..) - governed by generation config
//                    // - What front end is to be used (Native, WinFSP, VV, FUSE, ..)
//                    // - What IO layer is to be used (Native, DotNet)
//                    //
//                    // Some combinations are not relevant/possible

//                    if (testCase.IsCompatible(setupContext.Setup, Array.Empty<string>()) == false)
//                    {
//                        continue;
//                    }

//                    if (testCase.IsSupported(config.OS, config.OsIo) == false)
//                    {
//                        continue;
//                    }

//                    if ((setupContext.Setup.OS == TargetOS.None) || ((setupContext.Setup.OS != TargetOS.Any) && (config.OS & setupContext.Setup.OS) == 0))
//                    {
//                        continue;
//                    }

//                    (string fullSetupPath, string genSetupPath) = GetSetupPath(setupContext.Setup);
//                    string testCaseLogicalPath = testCaseLogicalPathPrefix + "/" + genSetupPath.Replace('.', '_');

//                    switch (config.ContentSource)
//                    {
//                        case ContentSource.PhysicalFileSystem:
//                            {
//                                switch (config.OsIo)
//                                {
//                                    case OsIoAdapter.Native:
//                                        {
//                                            if (config.OS != TargetOS.Windows)
//                                            {
//                                                // Windows Native -> go ahead
//                                                if (TryGenerateTestForSetup_NativePosixApi(testCase, testFileBody, sourceMethodLabel, setupContext.Setup, config, testCaseLogicalPath))
//                                                {
//                                                    setupContext.OnUsed();
//                                                    generatedAnything = true;
//                                                }
//                                            }
//                                            else
//                                            {
//                                                // Windows Native -> go ahead
//                                                if (TryGenerateTestForSetup_NativeWindowsApi(testCase, testFileBody, sourceMethodLabel, setupContext.Setup, config, testCaseLogicalPath))
//                                                {
//                                                    setupContext.OnUsed();
//                                                    generatedAnything = true;
//                                                }
//                                            }

//                                            break;
//                                        }
//                                    case OsIoAdapter.DotNet:
//                                        {
//                                            if (TryGenerateTestForSetup_AnyOs_DotNetApi(testCase, testFileBody, sourceMethodLabel, setupContext.Setup, config, testCaseLogicalPath))
//                                            {
//                                                setupContext.OnUsed();
//                                                generatedAnything = true;
//                                            }
//                                        }

//                                        break;

//                                    default:
//                                        LogError($"Unsupported IO implementation mode '{config.OsIo}'");
//                                        break;
//                                }
//                            }

//                            break;

//                        case ContentSource.VV:
//                            {
//                                switch (config.VolumeIo)
//                                {
//                                    case "VV":
//                                        {
//                                            generatedAnything = TryGenerateVvTest(config, testCase, testFileBody, sourceMethodLabel, generatedAnything, setupContext, testCaseLogicalPath);
//                                        }

//                                        break;

//                                    case "WinFSP":
//                                        generatedAnything |= TryGenerateWinFspTest(config, testCase, testFileBody, sourceMethodLabel, setupContext, testCaseLogicalPath);

//                                        break;

//                                    case "FUSE":
//                                        generatedAnything |= TryGenerateFuseTest(config, testCase, testFileBody, sourceMethodLabel, setupContext, testCaseLogicalPath);

//                                        break;

//                                    default:
//                                        LogError($"TODO: Unknown front end '{config.VolumeIo}'");
//                                        break;
//                                }
//                            }

//                            break;

//                        default:
//                            LogError($"Unsupported content source '{config.ContentSource}'");
//                            break;
//                    }
//                }

//                testFileBody.AppendLine("\t}");
//                testFileBody.AppendLine("}");

//                if (generatedAnything)
//                {
//                    System.IO.Directory.CreateDirectory(testFileDirPath);
//                    System.IO.File.WriteAllText(fullTestFilePath, testFileBody.ToString().ReplaceLineEndings("\n"));
//                }
//            }
//        }

//        ReportSummary();

//        return 0;
//    }

//    private void ReportSummary()
//    {
//        foreach (var context in m_TestSetups.Where(t => (t.Valid == false)))
//        {
//            LogWarning($"Invalid test setup: '{context.Setup.FullName}'");
//        }

//        foreach (var context in m_TestSetups.Where(t => (t.Valid && (t.Used == false))))
//        {
//            LogWarning($"Unused test setup: '{context.Setup.FullName}'");
//        }

//        if (m_Warnings > 0)
//        {
//            LogWarning($"Completed with {m_Warnings} warning(s)");
//        }

//        if (m_Errors > 0)
//        {
//            LogError($"Completed with {m_Errors} error(s)");
//        }
//    }

//    private void ParseArguments(string[] args)
//    {
//        if (args.Any(a => a.StartsWith($"-{GeneratedContentRootArg}=")))
//        {
//#pragma warning disable IDE0057 // Use range operator
//            m_ContentRoot = args.First(a => a.StartsWith($"-{GeneratedContentRootArg}=")).Substring($"-{GeneratedContentRootArg}=".Length);
//        }

//        if (args.Any(a => a.StartsWith($"-{ConfigArg}=")))
//        {
//            string path = args.First(a => a.StartsWith($"-{ConfigArg}=")).Substring($"-{ConfigArg}=".Length);
//#pragma warning restore IDE0057 // Use range operator

//            m_GeneratorConfig = GeneratorConfiguration.Load(path);
//        }
//        else
//        {
//            m_GeneratorConfig = GeneratorConfiguration.Default;
//        }
//    }

//    private void LoadTestSources()
//    {
//        // At this point there are no other test assemblies loaded, no reason for it. Either load those or enum/probe everything next to current assembly, or go through a list. I'm after all methods attributed with "TestCase" or "TestSetup", pretty much.
//        HashSet<Assembly> assemblies = new();

//        WW.VV.Tests.Integration.Default.Registrar.RegisterTestSources(assemblies);
//        WW.VV.Tests.Core.Registrar.RegisterTestSources(assemblies);

//        // Now I have all assemblies to search for attributes - I'm after public methods marked with "TestCase" attribute
//        foreach (var assembly in assemblies)
//        {
//            foreach (var type in assembly.GetTypes().Where(t => t.IsClass))
//            {
//                foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
//                {
//                    var testCaseAttribute = method.GetCustomAttributes(false).OfType<WW.VV.Tests.Common.Attributes.TestCaseAttribute>().FirstOrDefault();

//                    if (testCaseAttribute != null)
//                    {
//                        m_TestCases.Add(new(method));
//                    }

//                    var testSetupAttribute = method.GetCustomAttributes(false).OfType<WW.VV.Tests.Common.Attributes.TestSetupAttribute>().FirstOrDefault();

//                    if (testSetupAttribute != null)
//                    {
//                        m_TestSetups.Add(new(new(method)));
//                    }
//                }
//            }
//        }

//        Console.WriteLine($"Test cases:");

//        foreach (var testCase in m_TestCases)
//        {
//            if (testCase.Method.IsPublic == false)
//            {
//                LogWarning($"'{testCase.Method.ReflectedType!.FullName}.{testCase.Method.Name}' is not public -> skipping");
//            }
//            else if (testCase.Method.IsStatic == false)
//            {
//                LogWarning($"'{testCase.Method.ReflectedType!.FullName}.{testCase.Method.Name}' is not static -> skipping");
//            }
//            else
//            {
//                Console.WriteLine($"{testCase}");
//            }
//        }

//        Console.WriteLine();
//        Console.WriteLine($"Test setups:");

//        foreach (var testSetup in m_TestSetups)
//        {
//            if (testSetup.Setup.Method.IsPublic == false)
//            {
//                LogWarning($"'{testSetup.Setup.FullName}' is not public -> skipping");
//            }
//            else if (testSetup.Setup.Method.IsStatic == false)
//            {
//                LogWarning($"'{testSetup.Setup.FullName}' is not static -> skipping");
//            }
//            else
//            {
//                Console.WriteLine($"{testSetup}: inferred backend platform: {testSetup.Setup.Platform}");
//            }

//            if (testSetup.Setup.ContentPlatform == ContentSource.Unknown)
//            {
//                LogError($"Could not infer content platform for '{testSetup.Setup.FullName}'");
//            }

//            if (testSetup.Setup.Platform == WW.VV.Tests.Common.VolumeIoAdapter.Unknown)
//            {
//                LogWarning($"Could not infer backend platform for '{testSetup.Setup.FullName}'");
//            }
//        }
//    }

//    private bool TryGenerateVvTest(ConfigEntry config, TestCaseMetadata testCase, StringBuilder testFileBody, string sourceMethodLabel, bool generatedAnything, TestSetupContext setupContext, string logicalPath)
//    {
//        if (config.OsIo != OsIoAdapter.None)
//        {
//            // TODO Move this check to upper code, should not happen in this loop
//            LogError("Unexpected generation setup - explicit IO layer on VV frontend");
//        }
//        else if (config.ContentSource == ContentSource.PhysicalFileSystem)
//        {
//            // TODO Move this check to upper code, should not happen in this loop
//            LogError("Unexpected generation setup - native content source on VV frontend");
//        }
//        else
//        {
//            (string fullSetupPath, string genSetupPath) = GetSetupPath(setupContext.Setup);
//            string testLabel;

//            if (setupContext.Setup.Platform == WW.VV.Tests.Common.VolumeIoAdapter.Unknown)
//            {
//                testLabel = (setupContext.Setup.PlatformTag == null) ? $"{sourceMethodLabel}" : $"{setupContext.Setup.PlatformTag} {sourceMethodLabel}";
//            }
//            else
//            {
//                testLabel = $"[{setupContext.Setup.Platform}] {sourceMethodLabel}";
//            }

//            string customizationTagArg = ((testCase.Customization == null) ? string.Empty : $", new global::{testCase.Namespace}.{testCase.Customization.Type.Name}()");

//            // Note: Disregarding platform, this should work everywhere as it is sw-only

//            if ((config.OS & TargetOS.Linux) == TargetOS.Linux)
//            {
//                testFileBody.AppendLine($"\t\t[System.Runtime.Versioning.SupportedOSPlatform(\"linux\")]");
//            }

//            if ((config.OS & TargetOS.Windows) == TargetOS.Windows)
//            {
//                testFileBody.AppendLine($"\t\t[System.Runtime.Versioning.SupportedOSPlatform(\"windows\")]");
//            }

//            testFileBody.AppendLine($"\t\t[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(\"{testLabel}\")]");
//            testFileBody.AppendLine($"\t\t[WW.VV.Tests.Common.Attributes.Generated(LogicalPath=\"{logicalPath}\")]");
//            testFileBody.AppendLine($"\t\tpublic void {genSetupPath.Replace('.', '_')}()");
//            testFileBody.AppendLine("\t\t{");
//            testFileBody.AppendLine("\t\t\tusing (new global::WW.VV.Tests.Common.TestMonitoringScope())");
//            testFileBody.AppendLine("\t\t\t{");

//            testFileBody.AppendLine($"\t\t\t\tRunTest(global::{testCase.FullPath}, global::{fullSetupPath}{customizationTagArg});");

//            testFileBody.AppendLine("\t\t\t}");
//            testFileBody.AppendLine("\t\t}");

//            Console.WriteLine($"\tAdding '{genSetupPath.Replace('.', '_')}'...");

//            setupContext.OnUsed();
//            generatedAnything = true;
//        }

//        return generatedAnything;
//    }

    private bool TryGenerateWinFspTest(ConfigEntry config, TestCaseMetadata testCase, StringBuilder testFileBody, string sourceMethodLabel, TestSetupContext setupContext, string logicalPath)
    {
        if (config.OS != TargetOS.Windows)
        {
            // TODO Move this check to upper code, should not happen in this loop
            LogError("Unsupported generation setup - WinFSP on non-Windows");

            return false;
        }
        // Windows Native -> go ahead
        if (TryGenerateTestForSetup_WinFSP(testCase, testFileBody, sourceMethodLabel, setupContext.Setup, config, logicalPath))
        {
            setupContext.OnUsed();

            return true;
        }

        return false;
    }

    private bool TryGenerateTestForSetup_WinFSP(WW.VV.Tests.Common.TestCaseMetadata testCase, StringBuilder testFileBody, string sourceMethodLabel, WW.VV.Tests.Common.TestSetupMetadata setup, ConfigEntry config, string logicalPath)
    {
        if (testCase.IsCompatible(setup, new string[] { WW.VV.Tests.Common.Attributes.SetupRequirements.IsWinAPICompatible }) == false)
        {
            return false;
        }

        (string fullSetupPath, string genSetupPath) = GetSetupPath(setup);
        string testLabel;

        if (setup.Platform == WW.VV.Tests.Common.VolumeIoAdapter.Unknown)
        {
            testLabel = (setup.PlatformTag == null) ? $"{sourceMethodLabel}" : $"{setup.PlatformTag} {sourceMethodLabel}";
        }
        else
        {
            testLabel = $"[{setup.Platform}] {sourceMethodLabel}";
        }

        string customizationTagArg = ((testCase.Customization == null) ? string.Empty : $", new global::{testCase.Namespace}.{testCase.Customization.Type.Name}()");

        // What I want here is:
        // - VV volume at the bottom
        // - WinFSP wrapper on top of it
        // - WinAPI or DotNet wrapper on top of "regular file system root path"

        // WinFSP is Windows-only
        testFileBody.AppendLine($"\t\t[System.Runtime.Versioning.SupportedOSPlatform(\"windows\")]");

        testFileBody.AppendLine($"\t\t[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = \"{testLabel}\")]");
        testFileBody.AppendLine($"\t\t[WW.VV.Tests.Common.Attributes.Generated(LogicalPath=\"{logicalPath}\")]");
        testFileBody.AppendLine($"\t\tpublic void {genSetupPath.Replace('.', '_')}()");
        testFileBody.AppendLine("\t\t{");
        testFileBody.AppendLine("\t\t\tusing (new global::WW.VV.Tests.Common.TestMonitoringScope())");
        testFileBody.AppendLine("\t\t\t{");

        testFileBody.AppendLine($"\t\t\t\tvar wrapper = () => global::WW.VV.Wrappers.WinFSP_VV.WinFSP_VVFileSystemWrapper2.Create(global::{fullSetupPath}(), GetTestSpecificPath());");

        if (config.OsIo == OsIoAdapter.Native)
        {
            testFileBody.AppendLine($"\t\t\t\tRunTestNoCheck(global::{testCase.FullPath}, () => global::WW.VV.Wrappers.NTFS.{nameof(Wrappers.NTFS.NtfsFileSystemWrapperX)}.Construct(wrapper){customizationTagArg});");
        }
        else
        {
            testFileBody.AppendLine($"\t\t\t\tRunTestNoCheck(global::{testCase.FullPath}, () => global::WW.VV.Wrappers.NTFS.{nameof(Wrappers.NTFS.DotNetFileSystemWrapper)}.Construct(wrapper){customizationTagArg});");
        }

        testFileBody.AppendLine("\t\t\t}");
        testFileBody.AppendLine("\t\t}");

        Console.WriteLine($"\tAdding '{genSetupPath.Replace('.', '_')}'...");

        return true;
    }

    //private static (string fullSetupPath, string genSetupPath) GetSetupPath(TestSetupMetadata setup)
    //{
    //    string fullSetupPath = $"{setup.FullName}";
    //    string genSetupPath = fullSetupPath.StartsWith(ignoredPrefix) ? fullSetupPath[ignoredPrefix.Length..] : fullSetupPath;
        
    //    return (fullSetupPath, genSetupPath);
    //}

    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2254:Template should be a static expression", Justification = "Infrastructure - error logging wrapper")]
    //private void LogError(string message)
    //{
    //    var color = Console.ForegroundColor;

    //    Console.ForegroundColor = ConsoleColor.Red;
    //    // Console.Error.WriteLine(message);
    //    Console.ForegroundColor = color;

    //    m_Logger.LogError(message);

    //    m_Errors++;
    //}
    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2254:Template should be a static expression", Justification = "Infrastructure - warning logging wrapper")]
    //private void LogWarning(string message)
    //{
    //    var color = Console.ForegroundColor;

    //    Console.ForegroundColor = ConsoleColor.Yellow;
    //    // Console.Error.WriteLine(message);
    //    Console.ForegroundColor = color;

    //    m_Logger.LogWarning(message);

    //    m_Warnings++;
    //}
    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2254:Template should be a static expression", Justification = "Infrastructure - logging wrapper")]
    //private void LogInfo(string message)
    //{
    //    // Console.WriteLine(message);

    //    m_Logger.LogInformation(message);
    //}
}