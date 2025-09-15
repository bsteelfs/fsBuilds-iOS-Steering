using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Editor
{
    public static class BuildScript
    {
        private const string GameName = "FastSprintUnity";

        public static void BuildAndroid()
        {
            var buildPath = "Builds/Android";
            Directory.CreateDirectory(buildPath);

            BuildPipeline.BuildPlayer(
                GetScenes(),
                Path.Combine(buildPath, $"{GameName}.apk"),
                BuildTarget.Android,
                BuildOptions.None
            );
        }

        public static void BuildiOSDevice()
        {
            var buildPath = "Builds/iOS-Device";
            Directory.CreateDirectory(buildPath);

            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
            PlayerSettings.SetArchitecture(BuildTargetGroup.iOS, 1); // ARM64

            BuildPipeline.BuildPlayer(
                GetScenes(),
                buildPath,
                BuildTarget.iOS,
                BuildOptions.None
            );
        }

        public static void BuildiOSSimulator()
        {
            string path = "Builds/iOS-Simulator";

            // Force simulator SDK
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.SimulatorSDK;

            // Build only x86_64 (works under Rosetta simulator)
            PlayerSettings.SetArchitecture(BuildTargetGroup.iOS, 1); // 1 = x86_64
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);

            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes),
                locationPathName = path,
                target = BuildTarget.iOS,
                options = BuildOptions.Development
            };

            var report = BuildPipeline.BuildPlayer(opts);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError("❌ iOS Simulator build failed!");
            }
            else
            {
                Debug.Log($"✅ iOS Simulator build finished at {path}");
            }
        }

        private static string[] GetScenes()
        {
            return Array.ConvertAll(EditorBuildSettings.scenes, s => s.path);
        }
    }
}