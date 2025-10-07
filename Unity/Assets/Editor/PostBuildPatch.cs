using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using System.IO;
using System.Diagnostics;
using UnityEditor.iOS.Xcode;

public class PostBuildPatch : IPostprocessBuildWithReport
{
    public int callbackOrder => 999;

    public void OnPostprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.iOS)
            return;

        string pathToBuiltProject = report.summary.outputPath;
        UnityEngine.Debug.Log($"📦 PostBuildPatch: Processing build at {pathToBuiltProject}");

        // Expected paths
        string librariesDir = Path.Combine(pathToBuiltProject, "Libraries");
        string simDylibPath = Path.Combine(librariesDir, "libiPhone-lib.dylib");

        string frameworkDir = Path.Combine(pathToBuiltProject, "Frameworks/UnityFramework.framework");
        string unityFrameworkBin = Path.Combine(frameworkDir, "UnityFramework");

        if (File.Exists(simDylibPath))
        {
            // Force UnityFramework to load libiPhone-lib from Libraries/
            RunCommand("install_name_tool", 
                $"-change \"@executable_path/../libiPhone-lib.dylib\" \"@executable_path/Libraries/libiPhone-lib.dylib\" \"{unityFrameworkBin}\"");

            RunCommand("install_name_tool", 
                $"-change \"@loader_path/libiPhone-lib.dylib\" \"@executable_path/Libraries/libiPhone-lib.dylib\" \"{unityFrameworkBin}\"");

            RunCommand("install_name_tool", 
                $"-change \"libiPhone-lib.dylib\" \"@executable_path/Libraries/libiPhone-lib.dylib\" \"{unityFrameworkBin}\"");

            UnityEngine.Debug.Log("🔧 Patched UnityFramework linkage to use Libraries/libiPhone-lib.dylib");
        }
        else
        {
            UnityEngine.Debug.Log("No libiPhone-lib.dylib found — assuming Device build (normal). Skipping dylib patch.");
        }
        

        var pbxproj = Path.Combine(pathToBuiltProject, "Unity-iPhone.xcodeproj/project.pbxproj");
        if (File.Exists(pbxproj))
        {
            var text = File.ReadAllText(pbxproj);

            if (!text.Contains("@executable_path/Frameworks"))
            {
                text = text.Replace("LD_RUNPATH_SEARCH_PATHS = (",
                    "LD_RUNPATH_SEARCH_PATHS = (\n\t\t\t\t\"@executable_path/Frameworks\",");
                File.WriteAllText(pbxproj, text);
                UnityEngine.Debug.Log(
                    "✅ Added @executable_path/Frameworks to LD_RUNPATH_SEARCH_PATHS in Xcode project.");
            }
        }
        
        // Add macro via PBXProject API
        var defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.iOS);
        UnityEngine.Debug.Log("Trying to add preprocessor to Xcode project via PBXProject API.");
        
        if (defines.Contains("USE_WKWEBVIEW"))
        {
            var projPath = Path.Combine(pathToBuiltProject, "Unity-iPhone.xcodeproj/project.pbxproj");
            var proj = new PBXProject();
            proj.ReadFromFile(projPath);

            var mainTargetGuid = proj.GetUnityMainTargetGuid();
            var frameworkTargetGuid = proj.GetUnityFrameworkTargetGuid();

            proj.SetBuildProperty(mainTargetGuid, "GCC_PREPROCESSOR_DEFINITIONS", "USE_WKWEBVIEW=1");
            proj.SetBuildProperty(frameworkTargetGuid, "GCC_PREPROCESSOR_DEFINITIONS", "USE_WKWEBVIEW=1");
            
            proj.AddFrameworkToProject(frameworkTargetGuid, "WebKit.framework", false);
            proj.AddFrameworkToProject(mainTargetGuid, "WebKit.framework", false);

            proj.WriteToFile(projPath);

            UnityEngine.Debug.Log("Added USE_WKWEBVIEW=1 to Xcode project via PBXProject API.");
        }

        UnityEngine.Debug.Log("🚀 PostBuildPatch finished successfully.");
    }

    private static void RunCommand(string cmd, string args)
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = cmd,
                Arguments = args,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using (var p = Process.Start(psi))
            {
                p.WaitForExit();
                if (p.ExitCode != 0)
                {
                    UnityEngine.Debug.LogWarning($"⚠️ Command {cmd} {args} failed:\n{p.StandardError.ReadToEnd()}");
                }
                else
                {
                    string output = p.StandardOutput.ReadToEnd();
                    if (!string.IsNullOrEmpty(output))
                        UnityEngine.Debug.Log(output);
                }
            }
        }
        catch (System.Exception ex)
        {
            UnityEngine.Debug.LogError($"❌ Failed to run {cmd} {args}: {ex.Message}");
        }
    }
}