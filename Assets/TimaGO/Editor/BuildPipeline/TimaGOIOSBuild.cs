#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TimaGO.EditorTools.Build
{
    public static class TimaGOIOSBuild
    {
        const string ProductName = "Tima GO!";
        const string BundleId = "com.yourstudio.timago";
        const string BuildPath = "Builds/iOS/Xcode";

        static readonly string[] Scenes =
        {
            "Assets/TimaGO/Scenes/Boot.unity",
            "Assets/TimaGO/Scenes/MainMenu.unity",
            "Assets/TimaGO/Scenes/Garage.unity",
            "Assets/TimaGO/Scenes/Track_NeonCity.unity",
            "Assets/TimaGO/Scenes/Track_DesertHighway.unity",
            "Assets/TimaGO/Scenes/Track_MountainDrift.unity"
        };

        [MenuItem("Tima GO/Configure iOS Player Settings")]
        public static void ConfigureIOSPlayerSettings()
        {
            PlayerSettings.productName = ProductName;
            PlayerSettings.companyName = "Tima GO Studio";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, BundleId);
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
            PlayerSettings.iOS.buildNumber = "1";
            PlayerSettings.iOS.appleEnableAutomaticSigning = false;
            PlayerSettings.iOS.requiresFullScreen = true;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetIl2CppCompilerConfiguration(BuildTargetGroup.iOS, Il2CppCompilerConfiguration.Release);
            PlayerSettings.SetArchitecture(BuildTargetGroup.iOS, 1);
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS);
            EditorBuildSettings.scenes = BuildScenes();
            Debug.Log("Tima GO! iOS player settings configured.");
        }

        [MenuItem("Tima GO/Build iOS Xcode Project")]
        public static void BuildIOSXcodeProjectMenu()
        {
            BuildIOSXcodeProject();
        }

        public static void BuildIOSXcodeProject()
        {
            TimaGO.EditorTools.TimaGOProjectGenerator.GenerateCompleteMvp();
            ConfigureIOSPlayerSettings();
            Directory.CreateDirectory(BuildPath);
            var options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = BuildPath,
                target = BuildTarget.iOS,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new System.Exception($"Tima GO! iOS Unity build failed: {report.summary.result}");
            }
            Debug.Log($"Tima GO! iOS Xcode project exported to {BuildPath}");
        }

        static EditorBuildSettingsScene[] BuildScenes()
        {
            var scenes = new EditorBuildSettingsScene[Scenes.Length];
            for (int i = 0; i < Scenes.Length; i++) scenes[i] = new EditorBuildSettingsScene(Scenes[i], true);
            return scenes;
        }
    }
}
#endif
