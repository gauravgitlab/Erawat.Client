using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class BuildScript
{
    public static void PerformAndroidBuild()
    {
        string projectPath = Directory.GetParent(Application.dataPath).FullName;
        string outputPath = Path.Combine(projectPath, "..", "Builds/Android");

        Directory.CreateDirectory(outputPath);

        string fullBuildPath = Path.Combine(outputPath, "MyGame.apk");
        
        string[] scenes = { "Assets/Scenes/UI.unity" };
        BuildReport report = BuildPipeline.BuildPlayer(scenes, fullBuildPath, BuildTarget.Android, BuildOptions.None);
        
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Build succeeded.");
            EditorApplication.Exit(0);
        }
        else
        {
            Debug.LogError("Build failed.");
            EditorApplication.Exit(1);
        }
    }
}
