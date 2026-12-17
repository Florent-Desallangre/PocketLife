using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace LifeSimulation.EditorTools
{
    public static class AndroidDevBuild
    {
        public const string OutputPath = "Builds/Android/LifeSimulation-dev.apk";

        [MenuItem("Life Simulation/Build Android Development")]
        public static void Build()
        {
            var code = BuildApk();
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(code);
            }
        }

        public static int BuildApk()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath) ?? "Builds/Android");
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.development = true;
            EditorUserBuildSettings.allowDebugging = true;
            EditorUserBuildSettings.connectProfiler = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            EditorUserBuildSettings.androidBuildType = AndroidBuildType.Development;

            var options = new BuildPlayerOptions
            {
                scenes = new[]
                {
                    "Assets/_Project/Scenes/Bootstrap/Bootstrap.unity",
                    "Assets/_Project/Scenes/Neighborhood/Neighborhood.unity"
                },
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                options = BuildOptions.Development | BuildOptions.AllowDebugging
            };

            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"Android build {report.summary.result} ({report.summary.totalErrors} erreurs) -> {OutputPath}");
            return report.summary.result == BuildResult.Succeeded ? 0 : 1;
        }
    }
}
