using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using LegendsOfTheLostKingdom;

namespace LegendsOfTheLostKingdom.Editor
{
    public static class BuildAndroid
    {
        [MenuItem("Legends/Build Android APK")]
        public static void Build()
        {
            const string sceneFolder = "Assets/Scenes";
            const string scenePath = sceneFolder + "/GeneratedGame.unity";
            Directory.CreateDirectory(sceneFolder);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var bootstrap = new GameObject("GameBootstrap");
            bootstrap.AddComponent<GameBootstrap>();
            EditorSceneManager.SaveScene(scene, scenePath);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(scenePath, true)
            };

            PlayerSettings.productName = "Legends of the Lost Kingdom";
            PlayerSettings.applicationIdentifier = "com.eldoria.legendsofthelostkingdom";
            PlayerSettings.companyName = "Eldoria Games";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.Android.minSdkVersion = AndroidMinSdk();
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { scenePath },
                locationPathName = "Build/LegendsOfTheLostKingdom.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            Directory.CreateDirectory("Build");
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                throw new System.Exception("Android build failed: " + report.summary.result);
            Debug.Log("APK created at Build/LegendsOfTheLostKingdom.apk");
        }

        static AndroidSdkVersions AndroidMinSdk()
        {
            return AndroidSdkVersions.AndroidApiLevel23;
        }
    }
}
