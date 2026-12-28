using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class IOSBuild
{
    public static void Build()
    {
        IOSBuildPrep.RunPrep();
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "build/iOS/PeepingHG2VN",
            target = BuildTarget.iOS,
            options = BuildOptions.None,
        };
        var report = BuildPipeline.BuildPlayer(opts);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("BuildPlayer failed: " + report.summary.result);
        Debug.Log("[IOSBuild] OK " + report.summary.outputPath);
    }
}
