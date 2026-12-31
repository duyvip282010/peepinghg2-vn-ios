// PeepingHG2 VN iOS — pre-build prep (Stage C+D), runs in CI before player build.
// 1) Be Vietnam Pro Regular TMP font asset + fallback on every TMP font asset
//    and TMP Settings default (original fonts lack Vietnamese glyphs).
// 2) Addressables: rebuild groups from Assets/AssetBundles/<hash> dirs
//    (original bundle grouping), addresses/labels heuristic from game keys,
//    AssetReference original GUIDs added as labels (see guid map json),
//    localization labels for EN(=VN) slot, scenes as Scenes/<name>.unity.
//    Then BuildPlayerContent for iOS.
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class IOSBuildPrep
{
    public static void RunPrep()
    {
        FixRenderPipelineGlobalSettings();
        AssignVietnameseFontFallback();
        BuildAddressables();
    }

    // ---------------- URP ----------------
    // v4 device: MainMenu black, NullRef in UniversalRenderPipeline ctor.
    // Root cause: GraphicsSettings.m_RenderPipelineGlobalSettingsMap was {}
    // (AssetRipper export) and every Unity.RenderPipelines.* DLL had Editor
    // disabled, so the editor could not load UniversalRP/Renderer2D assets
    // nor register UniversalRenderPipelineGlobalSettings. At runtime URP
    // global settings (shader/texture resources) are null -> ctor throws
    // every frame -> nothing renders except IMGUI overlay.
    // Fix: Editor enabled on RP+NiloToon DLL metas, map entry in
    // GraphicsSettings.asset, plus this reflection probe/registration so
    // the build log proves pipeline + renderer list + global settings.
    private static void FixRenderPipelineGlobalSettings()
    {
        try
        {
            var urpType = System.Type.GetType(
                "UnityEngine.Rendering.Universal.UniversalRenderPipeline, Unity.RenderPipelines.Universal.Runtime");
            Debug.Log("[IOSBuildPrep][URP] UniversalRenderPipeline type: " +
                      (urpType != null ? urpType.FullName : "NULL (DLL not loaded in Editor)"));
            if (urpType == null) return;

            var gsType = typeof(UnityEngine.Rendering.GraphicsSettings);
            var getM = gsType.GetMethod("GetRenderPipelineGlobalSettingsAsset",
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            var setM = gsType.GetMethod("SetRenderPipelineGlobalSettingsAsset",
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            object current = getM != null
                ? getM.MakeGenericMethod(urpType).Invoke(null, null) : null;
            Debug.Log("[IOSBuildPrep][URP] global settings registered: " +
                      (current != null ? current.ToString() : "NULL"));
            if (current == null && setM != null)
            {
                var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(
                    "Assets/MonoBehaviour/UniversalRenderPipelineGlobalSettings.asset");
                Debug.Log("[IOSBuildPrep][URP] global settings asset load: " +
                          (asset != null ? asset.GetType().FullName : "NULL"));
                if (asset != null)
                {
                    setM.MakeGenericMethod(urpType).Invoke(null, new object[] { asset });
                    AssetDatabase.SaveAssets();
                    current = getM.MakeGenericMethod(urpType).Invoke(null, null);
                    Debug.Log("[IOSBuildPrep][URP] global settings after register: " +
                              (current != null ? current.ToString() : "STILL NULL"));
                }
            }

            var pipeline = UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline;
            Debug.Log("[IOSBuildPrep][URP] defaultRenderPipeline: " +
                      (pipeline != null
                          ? pipeline.name + " (" + pipeline.GetType().FullName + ")"
                          : "NULL"));
            if (pipeline != null)
            {
                var listProp = pipeline.GetType().GetProperty("rendererDataList",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);
                var list = listProp != null
                    ? listProp.GetValue(pipeline) as System.Collections.IList : null;
                if (list == null)
                {
                    var field = pipeline.GetType().GetField("m_RendererDataList",
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    list = field != null ? field.GetValue(pipeline) as System.Collections.IList : null;
                }
                Debug.Log("[IOSBuildPrep][URP] rendererDataList count: " +
                          (list != null ? list.Count.ToString() : "NULL"));
                if (list != null)
                    for (int i = 0; i < list.Count; i++)
                        Debug.Log("[IOSBuildPrep][URP] renderer[" + i + "]: " +
                                  (list[i] != null ? list[i].ToString() : "NULL"));
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("[IOSBuildPrep][URP] probe failed: " + e);
        }
    }

    // ---------------- Font ----------------
    private static void AssignVietnameseFontFallback()
    {
        const string fontPath = "Assets/Main/Fonts/BeVietnamPro-Regular.ttf";
        const string assetPath = "Assets/Main/Fonts/BeVietnamPro-Regular SDF.asset";
        var font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
        if (font == null) { Debug.LogError("[IOSBuildPrep] VN font missing: " + fontPath); return; }

        var vn = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (vn == null)
        {
            vn = TMP_FontAsset.CreateFontAsset(font);
            vn.name = "BeVietnamPro-Regular SDF";
            AssetDatabase.CreateAsset(vn, assetPath);
            AssetDatabase.SaveAssets();
        }

        int patched = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:TMP_FontAsset"))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var fa = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (fa == null || fa == vn) continue;
            fa.fallbackFontAssetTable ??= new List<TMP_FontAsset>();
            if (!fa.fallbackFontAssetTable.Contains(vn))
            {
                fa.fallbackFontAssetTable.Add(vn);
                EditorUtility.SetDirty(fa);
                patched++;
            }
        }
        if (TMP_Settings.instance != null && TMP_Settings.defaultFontAsset != null
            && !TMP_Settings.fallbackFontAssets.Contains(vn))
        {
            TMP_Settings.fallbackFontAssets.Add(vn);
            EditorUtility.SetDirty(TMP_Settings.instance);
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"[IOSBuildPrep] BeVietnamPro fallback assigned to {patched} TMP font assets");
    }

    // ---------------- Addressables ----------------
    private static void BuildAddressables()
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            settings = AddressableAssetSettings.Create(
                AddressableAssetSettingsDefaultObject.kDefaultConfigFolder,
                AddressableAssetSettingsDefaultObject.kDefaultConfigAssetName,
                true, true);
            AddressableAssetSettingsDefaultObject.Settings = settings;
        }
        settings.BuildRemoteCatalog = false;

        // Original AssetReference GUID -> exported asset path (heuristic map).
        var guidLabels = new Dictionary<string, List<string>>();
        var mapPath = Path.Combine(Directory.GetCurrentDirectory(), "assetreference_guid_map.json");
        if (File.Exists(mapPath))
        {
            var json = File.ReadAllText(mapPath);
            foreach (System.Text.RegularExpressions.Match m in
                System.Text.RegularExpressions.Regex.Matches(json, "\"([0-9a-f]{32})\"\\s*:\\s*\"([^\"]+)\""))
            {
                var assetPath = m.Groups[2].Value.Replace('\\', '/');
                if (!guidLabels.TryGetValue(assetPath, out var list))
                    guidLabels[assetPath] = list = new List<string>();
                list.Add(m.Groups[1].Value);
            }
        }

        const string bundlesRoot = "Assets/AssetBundles";
        int entries = 0;
        if (Directory.Exists(bundlesRoot))
        {
            foreach (var dir in Directory.GetDirectories(bundlesRoot))
            {
                var groupName = Path.GetFileName(dir);
                var group = settings.FindGroup(groupName) ?? settings.CreateGroup(
                    groupName, false, false, false, null,
                    typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
                var schema = group.GetSchema<BundledAssetGroupSchema>();
                schema.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackTogether;
                schema.BuildPath.SetVariableByName(settings, AddressableAssetSettings.kLocalBuildPath);
                schema.LoadPath.SetVariableByName(settings, AddressableAssetSettings.kLocalLoadPath);
                schema.UseAssetBundleCache = false;
                schema.UseAssetBundleCrc = false;

                foreach (var file in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
                {
                    if (file.EndsWith(".meta")) continue;
                    if (file.EndsWith(".mp4")) continue; // Linux editor cannot import H264 VideoClip
                    var assetPath = file.Replace('\\', '/');
                    var guid = AssetDatabase.AssetPathToGUID(assetPath);
                    if (string.IsNullOrEmpty(guid)) continue;
                    var entry = settings.CreateOrMoveEntry(guid, group, false, false);
                    if (entry == null) continue;
                    var rel = assetPath.Substring(dir.Replace('\\', '/').Length + 1);
                    entry.address = rel.StartsWith("Main/") ? "Assets/" + rel : rel;
                    AddLabels(settings, entry, rel, assetPath);
                    if (guidLabels.TryGetValue(assetPath, out var gl))
                        foreach (var g in gl) entry.SetLabel(g, true, true);
                    entries++;
                }
            }
        }

        // LocalizationSettings: Unity Localization loads it at runtime via
        // Addressables key "LocalizationSettings". It lives outside
        // Assets/AssetBundles, so without this entry SelectedLocale stays
        // null and LocalizationService ctor throws during MainMenu build,
        // leaving the leave-transition black overlay up forever.
        var locGroup = settings.FindGroup("LocalizationSettings") ?? settings.CreateGroup(
            "LocalizationSettings", false, false, false, null,
            typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
        var locSchema = locGroup.GetSchema<BundledAssetGroupSchema>();
        locSchema.BuildPath.SetVariableByName(settings, AddressableAssetSettings.kLocalBuildPath);
        locSchema.LoadPath.SetVariableByName(settings, AddressableAssetSettings.kLocalLoadPath);
        foreach (var locPath in Directory.GetFiles("Assets", "LocalizationSettings.asset", SearchOption.AllDirectories))
        {
            var lp = locPath.Replace('\\', '/');
            var lguid = AssetDatabase.AssetPathToGUID(lp);
            if (string.IsNullOrEmpty(lguid)) continue;
            var lentry = settings.CreateOrMoveEntry(lguid, locGroup, false, false);
            if (lentry == null) { Debug.LogWarning("[IOSBuildPrep] LocalizationSettings entry null (dup?): " + lp); continue; }
            lentry.address = "LocalizationSettings";
            lentry.SetLabel("LocalizationSettings", true, true);
            entries++;
            Debug.Log("[IOSBuildPrep] LocalizationSettings entry: " + lp);
        }

        // Scenes (Logo is in build settings; rest via Addressables).
        // Glob ALL of Assets: Rin_Room_LaserGame lives outside Main/Scenes.
        var sceneGroup = settings.FindGroup("Scenes") ?? settings.CreateGroup(
            "Scenes", false, false, false, null,
            typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
        var sceneSchema = sceneGroup.GetSchema<BundledAssetGroupSchema>();
        sceneSchema.BuildPath.SetVariableByName(settings, AddressableAssetSettings.kLocalBuildPath);
        sceneSchema.LoadPath.SetVariableByName(settings, AddressableAssetSettings.kLocalLoadPath);
        foreach (var scenePath in Directory.GetFiles("Assets", "*.unity", SearchOption.AllDirectories))
        {
            var p = scenePath.Replace('\\', '/');
            if (p.EndsWith("Logo.unity")) continue;
            var guid = AssetDatabase.AssetPathToGUID(p);
            if (string.IsNullOrEmpty(guid)) continue;
            var entry = settings.CreateOrMoveEntry(guid, sceneGroup, false, false);
            if (entry == null) continue;
            entry.address = "Scenes/" + Path.GetFileName(p);
            entries++;
        }

        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();
        foreach (var probe in new[] { "English (en)", "UI_en" })
            foreach (var g in settings.groups)
                foreach (var e in g.entries)
                    if (e.address.Contains(probe))
                        Debug.Log("[IOSBuildPrep] probe " + probe + " address=" + e.address + " MainAssetType=" + e.MainAssetType);
        Debug.Log($"[IOSBuildPrep] Addressables entries: {entries}, building player content...");
        AddressableAssetSettings.BuildPlayerContent(out var result);
        if (!string.IsNullOrEmpty(result.Error))
            throw new BuildFailedException("[IOSBuildPrep] Addressables build failed: " + result.Error);
        Debug.Log("[IOSBuildPrep] Addressables build OK: " + result.OutputPath);
        // Player build would rebuild Addressables a second time
        // (PrepareForPlayerbuild), doubling disk use and killing the
        // runner with "No space left on device". Content is already built.
        settings.BuildAddressablesWithPlayerBuild =
            AddressableAssetSettings.PlayerBuildOption.DoNotBuildWithPlayer;
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();
    }

    private static void AddLabels(AddressableAssetSettings settings,
        AddressableAssetEntry entry, string rel, string assetPath)
    {
        var fileName = Path.GetFileName(rel);
        var stem = Path.GetFileNameWithoutExtension(rel);
        var labels = new HashSet<string> { stem, fileName, rel };
        // Every path suffix is a plausible original address/key.
        var parts = rel.Split('/');
        for (int i = 1; i < parts.Length; i++)
            labels.Add(string.Join("/", parts, i, parts.Length - i));
        // Label-style keys used by game providers (SaveSettings, CGSettings...).
        var us = stem.IndexOf('_');
        if (us > 0) labels.Add(stem.Substring(0, us));
        if (stem.StartsWith("DialogueTree")) labels.Add("DialogueTrees");
        if (stem.StartsWith("LocalizedTextMetaCollection") || rel.Contains("LocalizedTextMetas/")) labels.Add("LocalizedTextMetaCollections");
        if (stem.StartsWith("DialogueActorSettings")) labels.Add("DialogueActorSettings");
        if (stem.StartsWith("InvestigationNoteData")) labels.Add("InvestigationNoteDatas");
        if (rel.Contains("PopupWindow")) labels.Add("PopupWindow");
        if (fileName == "SceneInfoCollection.asset" || fileName == "SceneTransitionController.prefab")
            labels.Add("SceneLoad/" + fileName);
        if (rel.Contains("/Fonts/")) labels.Add("Fonts/" + fileName);
        if (assetPath.EndsWith(".mat")) labels.Add("Materials/" + fileName);
        // Localization: EN slot carries Vietnamese.
        if (rel.Contains("Tables_String/") && stem.EndsWith("_en"))
        { labels.Add("Localization"); labels.Add("StringTable"); labels.Add("StringTable-en"); }
        if (rel.Contains("Tables_Asset/") && stem.EndsWith("_en"))
        { labels.Add("Localization"); labels.Add("AssetTable"); labels.Add("AssetTable-en"); }
        if (rel.Contains("Locales/"))
        {
            labels.Add("Localization"); labels.Add("Locale");
            var m = System.Text.RegularExpressions.Regex.Match(fileName, @"\(([a-zA-Z-]+)\)");
            if (m.Success) labels.Add("Locale-" + m.Groups[1].Value);
        }
        if ((rel.Contains("Tables_String/") || rel.Contains("Tables_Asset/")) && stem.EndsWith("_en"))
        { labels.Add("Locale-en"); labels.Add("Preload"); }
        if (rel.Contains("Tables_String/") && stem.Contains("Shared Data"))
        { labels.Add("Localization"); labels.Add("StringTable"); }
        foreach (var l in labels)
            if (!string.IsNullOrEmpty(l)) entry.SetLabel(l, true, true);
    }
}
