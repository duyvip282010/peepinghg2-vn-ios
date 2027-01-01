using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class IOSBuild
{
    // Step 1 in CI: lets Unity officially resolve Packages/manifest.json into
    // Library/PackageCache (and exports .cs/.meta from any package living outside
    // Library/PackageCache) so Tools/remap_guids.py can remap ALL AssetRipper DLL
    // GUIDs accurately with 0 dangling references before Addressables/Player build.
    public static void ResolveOnly()
    {
        const string exportDir = "unity_pkgs_export";
        if (Directory.Exists(exportDir)) Directory.Delete(exportDir, true);
        Directory.CreateDirectory(exportDir);

        int copied = 0;
        var pkgs = UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages();
        foreach (var pkg in pkgs)
        {
            if (pkg == null || string.IsNullOrEmpty(pkg.resolvedPath)) continue;
            bool interesting = pkg.name == "com.unity.ugui"
                               || pkg.name == "com.unity.render-pipelines.universal"
                               || pkg.name == "com.unity.render-pipelines.core"
                               || pkg.name == "com.unity.localization"
                               || pkg.name == "com.unity.addressables";
            if (!interesting) continue;
            Debug.Log($"[IOSBuild][Resolve] {pkg.name}@{pkg.version} -> {pkg.resolvedPath}");
            // Only copy .cs and .cs.meta from Runtime/src/platforms so export stays tiny & fast.
            if (Directory.Exists(pkg.resolvedPath))
            {
                foreach (var src in Directory.GetFiles(pkg.resolvedPath, "*.cs", SearchOption.AllDirectories))
                {
                    var norm = src.Replace('\\', '/');
                    if (norm.Contains("/Tests/") || norm.Contains("/Samples~/") || norm.Contains("/Documentation~/"))
                        continue;
                    var meta = src + ".meta";
                    if (!File.Exists(meta)) continue;
                    var rel = pkg.name + "/" + norm.Substring(pkg.resolvedPath.Replace('\\', '/').Length + 1);
                    var dst = Path.Combine(exportDir, rel.Replace('/', Path.DirectorySeparatorChar));
                    Directory.CreateDirectory(Path.GetDirectoryName(dst));
                    File.Copy(src, dst, true);
                    File.Copy(meta, dst + ".meta", true);
                    copied++;
                }
            }
        }
        Debug.Log($"[IOSBuild][Resolve] OK: exported {copied} package .cs/.meta pairs -> {exportDir}");
    }

    public static void BuildAddressablesOnly()
    {
        IOSBuildPrep.RunPrep(buildAddressables: true);
        Debug.Log("[IOSBuild] BuildAddressablesOnly OK");
    }

    public static void BuildPlayerOnly()
    {
        IOSBuildPrep.RunPrep(buildAddressables: false);
        bool hasAa = File.Exists("Library/com.unity.addressables/aa/iOS/catalog.bin")
                     || File.Exists("Library/com.unity.addressables/aa/iOS/catalog.json")
                     || File.Exists("Assets/StreamingAssets/aa/catalog.bin")
                     || File.Exists("Assets/StreamingAssets/aa/catalog.json");
        if (!hasAa)
        {
            throw new System.Exception("[IOSBuild] Missing Addressables catalog in Library/com.unity.addressables/aa/iOS — run BuildAddressablesOnly first!");
        }
        BuildPlayerInternal();
    }

    public static void Build()
    {
        bool needAa = !File.Exists("Library/com.unity.addressables/aa/iOS/catalog.bin")
                      && !File.Exists("Library/com.unity.addressables/aa/iOS/catalog.json");
        IOSBuildPrep.RunPrep(buildAddressables: needAa);
        BuildPlayerInternal();
    }

    private static void BuildPlayerInternal()
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0)
            throw new System.Exception("[IOSBuild] No enabled scenes in EditorBuildSettings!");

        PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
        PlayerSettings.iOS.targetOSVersionString = "15.0";
        PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
        PlayerSettings.SetArchitecture(BuildTargetGroup.iOS, 1); // ARM64
        PlayerSettings.stripEngineCode = false;
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.iOS, ManagedStrippingLevel.Disabled);

        Directory.CreateDirectory("build/iOS");
        var opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "build/iOS/PeepingHG2VN",
            target = BuildTarget.iOS,
            options = BuildOptions.None,
        };
        var report = BuildPipeline.BuildPlayer(opts);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("BuildPlayer failed: " + report.summary.result
                + " errors=" + report.summary.totalErrors);
        Debug.Log("[IOSBuild] OK " + report.summary.outputPath
            + " size=" + report.summary.totalSize
            + " warnings=" + report.summary.totalWarnings);
    }
}
