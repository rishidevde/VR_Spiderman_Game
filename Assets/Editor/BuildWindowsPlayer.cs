#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildWindowsPlayer
{
    private const string BuildFolder = "Builds/Windows";
    private const string ExeName = "SpiderManSwingingSimulator.exe";

    [MenuItem("Build/Build Windows Executable")]
    public static void BuildWindowsExecutable()
    {
        string[] scenes = new[]
        {
            "Assets/Scenes/Menu.unity",
            "Assets/Scenes/Main Game.unity"
        };

        if (!Directory.Exists(BuildFolder))
        {
            Directory.CreateDirectory(BuildFolder);
        }

        string outputPath = Path.Combine(BuildFolder, ExeName);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            target = BuildTarget.StandaloneWindows64,
            locationPathName = outputPath,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            EditorUtility.DisplayDialog(
                "Build Succeeded",
                "Executable created at: " + outputPath + "\nSize: " + (summary.totalSize / (1024 * 1024)) + " MB",
                "OK");
            return;
        }

        EditorUtility.DisplayDialog("Build Failed", "Check Console for details.", "OK");
    }
}
#endif
