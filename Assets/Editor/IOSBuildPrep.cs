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
        // TMP Settings FIRST: TMP_FontAsset.CreateFontAsset itself NREs
        // while TMP_Settings.instance is null (v8/v8b prep abort).
        EnsureTmpSettingsAssets(null);
        var vnFont = AssignVietnameseFontFallback();
        EnsureTmpSettingsAssets(vnFont); // throws on failure: never ship guessed font state
        BuildAddressables();
    }

    // ---------------- Render pipeline: Built-in (v6) ----------------
    // v4: URP ctor NullRef (global settings map empty) -> MainMenu black,
    // IMGUI overlay only. v5: registering UniversalRenderPipelineGlobalSettings
    // made it WORSE: black from launch, no logo. All URP shaders in this
    // project are DummyShaderTextExporter stubs and there is no real URP
    // package (vendored DLLs only), so URP cannot render correctly.
    // v6: drop URP entirely. GraphicsSettings.m_CustomRenderPipeline = null
    // (Built-in RP). Materials/shaders here are simple unlit passes; strip
    // the "RenderPipeline"="UniversalPipeline" SubShader tag (31 shaders)
    // or Built-in RP would skip those SubShaders. 2D lights/post FX are
    // lost, sprites/UI/Spine render unlit -- visible beats black.
    private static void FixRenderPipelineGlobalSettings()
    {
        try
        {
            // AssetRipper UniversalRP.asset m_Script guid is a DLL type id,
            // not the URP package script guid, so it loads as null and the
            // player falls back to Built-in (shader recompile OOM in CI,
            // black on device). Create a fresh URP asset + Renderer2D.
            var urpAssetType = System.Type.GetType(
                "UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset, Unity.RenderPipelines.Universal.Runtime");
            var renderer2DType = System.Type.GetType(
                "UnityEngine.Rendering.Universal.Renderer2DData, Unity.RenderPipelines.Universal.2D.Runtime")
                ?? System.Type.GetType(
                "UnityEngine.Rendering.Universal.Renderer2DData, Unity.RenderPipelines.Universal.Runtime");
            Debug.Log("[IOSBuildPrep][RP] urpAssetType=" + urpAssetType + " renderer2DType=" + renderer2DType);
            if (urpAssetType != null && renderer2DType != null)
            {
                var renderer = ScriptableObject.CreateInstance(renderer2DType);
                renderer.name = "Renderer2D_v6";
                AssetDatabase.CreateAsset(renderer, "Assets/Renderer2D_v6.asset");
                var pipeline = ScriptableObject.CreateInstance(urpAssetType);
                pipeline.name = "UniversalRP_v6";
                var listField = urpAssetType.GetField("m_RendererDataList",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (listField.FieldType.IsArray)
                {
                    var arr = System.Array.CreateInstance(
                        listField.FieldType.GetElementType(), 1);
                    arr.SetValue(renderer, 0);
                    listField.SetValue(pipeline, arr);
                }
                else
                {
                    var listType = typeof(System.Collections.Generic.List<>).MakeGenericType(
                        listField.FieldType.GetGenericArguments()[0]);
                    var list = (System.Collections.IList)System.Activator.CreateInstance(listType);
                    list.Add(renderer);
                    listField.SetValue(pipeline, list);
                }
                AssetDatabase.CreateAsset(pipeline, "Assets/UniversalRP_v6.asset");
                AssetDatabase.SaveAssets();
                UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline =
                    (UnityEngine.Rendering.RenderPipelineAsset)pipeline;
                QualitySettings.renderPipeline =
                    (UnityEngine.Rendering.RenderPipelineAsset)pipeline;
            }
            Debug.Log("[IOSBuildPrep][RP] defaultRenderPipeline: " +
                      UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline);
            // NOTE: do NOT edit .shader files here. v6 attempt 1/2 stripped
            // UniversalPipeline tags from 44 shaders; reimport + full bundle
            // rebuild killed the runner (disk) during Addressables both times.
            // Tagged Lit materials may not render under Built-in; UI/Sprite/
            // Spine (MainMenu) use untagged shaders and will.
        }
        catch (System.Exception e)
        {
            Debug.LogError("[IOSBuildPrep][RP] failed: " + e);
        }
    }

    // ---------------- Font ----------------
    private static TMP_FontAsset AssignVietnameseFontFallback()
    {
        const string fontPath = "Assets/Main/Fonts/BeVietnamPro-Regular.ttf";
        const string assetPath = "Assets/Main/Fonts/BeVietnamPro-Regular SDF.asset";
        var font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
        if (font == null) throw new BuildFailedException("[IOSBuildPrep] VN font missing: " + fontPath);

        var vn = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (vn == null)
        {
            vn = TMP_FontAsset.CreateFontAsset(font);
            if (vn == null) throw new BuildFailedException("[IOSBuildPrep] CreateFontAsset VN returned null");
            vn.name = "BeVietnamPro-Regular SDF";
            AssetDatabase.CreateAsset(vn, assetPath);
            AssetDatabase.SaveAssets();
        }

        int patched = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:TMP_FontAsset"))
        {
            try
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
            catch (System.Exception e)
            { Debug.LogWarning("[IOSBuildPrep] font patch skip " + guid + ": " + e.Message); }
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"[IOSBuildPrep] BeVietnamPro fallback assigned to {patched} TMP font assets");
        return vn;
    }

    // v8 root fix: shipped TMP Settings.asset / Default Style Sheet.asset
    // carry AssetRipper DLL script GUIDs that do not bind to the ugui TMP
    // package -> TMP_Settings.instance null in player -> every TMP text
    // NREs in get_defaultStyleSheet. Recreate both assets with the real
    // package scripts, default+fallback = Be Vietnam Pro, and PROVE it in
    // the prep log. Throws (fails CI) if anything is still null.
    private static void EnsureTmpSettingsAssets(TMP_FontAsset vn)
    {
        var flags = System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Public;
        const string sheetPath = "Assets/Resources/style sheets/Default Style Sheet.asset";
        const string settingsPath = "Assets/Resources/TMP Settings.asset";
        Directory.CreateDirectory("Assets/Resources/style sheets");

        AssetDatabase.DeleteAsset(sheetPath);
        var sheet = ScriptableObject.CreateInstance<TMP_StyleSheet>();
        sheet.name = "Default Style Sheet";
        typeof(TMP_StyleSheet).GetField("m_StyleList", flags)?.SetValue(sheet,
            new List<TMP_Style>
            {
                MakeTmpStyle("Normal", "", ""),
                MakeTmpStyle("H1", "<size=2em><b>", "</b></size>"),
                MakeTmpStyle("H2", "<size=1.5em><b>", "</b></size>"),
                MakeTmpStyle("H3", "<size=1.17em><b>", "</b></size>"),
                MakeTmpStyle("Quote", "<i><size=75%>", "</size></i>"),
                MakeTmpStyle("Link", "<u>", "</u>"),
                MakeTmpStyle("Title", "<size=125%><b><align=center>", "</align></b></size>"),
            });
        typeof(TMP_StyleSheet).GetMethod("RefreshStyles", flags)?.Invoke(sheet, null);
        AssetDatabase.CreateAsset(sheet, sheetPath);

        AssetDatabase.DeleteAsset(settingsPath);
        var settings = ScriptableObject.CreateInstance<TMP_Settings>();
        settings.name = "TMP Settings";
        void Set(string name, object value) =>
            typeof(TMP_Settings).GetField(name, flags)?.SetValue(settings, value);
        Set("m_defaultFontAsset", vn);
        Set("m_fallbackFontAssets", new List<TMP_FontAsset> { vn });
        Set("m_defaultStyleSheet", sheet);
        AssetDatabase.CreateAsset(settings, settingsPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // Proof: reload from disk exactly as the player Resources load will.
        var loaded = AssetDatabase.LoadAssetAtPath<TMP_Settings>(settingsPath);
        var loadedSheet = AssetDatabase.LoadAssetAtPath<TMP_StyleSheet>(sheetPath);
        object Get(string name) =>
            loaded == null ? null : typeof(TMP_Settings).GetField(name, flags)?.GetValue(loaded);
        var defFont = Get("m_defaultFontAsset") as TMP_FontAsset;
        var defSheet = Get("m_defaultStyleSheet") as TMP_StyleSheet;
        var fallbacks = Get("m_fallbackFontAssets") as List<TMP_FontAsset>;
        Debug.Log("[IOSBuildPrep][TMP] settings=" + (loaded != null)
            + " sheet=" + (loadedSheet != null)
            + " defaultFont=" + (defFont != null ? defFont.name : "NULL")
            + " defaultStyleSheet=" + (defSheet != null ? defSheet.name : "NULL")
            + " fallbacks=" + (fallbacks == null ? "NULL" : fallbacks.Count.ToString())
            + " instance=" + (TMP_Settings.instance != null));
        if (loaded == null || loadedSheet == null || defSheet == null
            || (vn != null && (defFont == null || fallbacks == null || !fallbacks.Contains(vn))))
            throw new BuildFailedException("[IOSBuildPrep][TMP] TMP Settings proof FAILED");
    }


    private static TMP_Style MakeTmpStyle(string name, string opening, string closing)
    {
        var style = (TMP_Style)System.Activator.CreateInstance(typeof(TMP_Style));
        var flags = System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Public;
        void Set(string f, object v) => typeof(TMP_Style).GetField(f, flags)?.SetValue(style, v);
        Set("m_Name", name);
        Set("m_OpeningDefinition", opening);
        Set("m_ClosingDefinition", closing);
        typeof(TMP_Style).GetMethod("RefreshStyle", flags)?.Invoke(style, null);
        return style;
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
        if (File.Exists("Assets/StreamingAssets/aa/catalog.bin"))
        {
            // Reuse v5 bundles: rebuilding Addressables with real URP
            // package OOM-kills the runner deterministically.
            Debug.Log("[IOSBuildPrep] reusing prebuilt aa/ bundles, skipping BuildPlayerContent");
            settings.BuildAddressablesWithPlayerBuild =
                AddressableAssetSettings.PlayerBuildOption.DoNotBuildWithPlayer;
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            return;
        }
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
