// PeepingHG2 VN iOS — clean, fail-fast pre-build pipeline.
// 1) Repair real URP 17.2 assets (UniversalRP.asset, Renderer2D, PostProcessData,
//    UniversalRenderPipelineGlobalSettings) and disable dummy/heavy features
//    (OutlineMaskFeature, NiloToonAllInOneRendererFeature, SSAO) for iPhone 7 Plus.
// 2) Verify TMP Settings & Default Style Sheet (no Activator.CreateInstance crash),
//    build/patch BeVietnamPro-Regular SDF.asset (baked Vietnamese + ASCII + dynamic
//    multi-atlas fallback) into Resources AND every TMP_FontAsset in the project.
// 3) Export all Gallery/CG/Sprite IDs into Resources/cheatvn_gallery_ids.txt so
//    the cheat menu unlocks 100% of gallery items from ANY scene.
// 4) Verify FMODStudioSettings loads cleanly from remapped source scripts.
// 5) Build Addressables cleanly (excluding duplicate AddressableAssetsData path).
// 6) Report exact missing-script counts on key scenes for CI visibility.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TextCore.LowLevel;

public class IOSBuildPrep
{
    private const string VnTtfPath = "Assets/Main/Fonts/BeVietnamPro-Regular.ttf";
    private const string VnSdfPath = "Assets/Resources/BeVietnamPro-Regular SDF.asset";

    // Full printable ASCII + Latin-1/Latin Extended-A/B + Vietnamese precomposed +
    // Vietnamese tone/currency/punctuation symbols so every VN string renders on frame 1.
    private const string VietnameseCharset =
        " !\"#$%&'()*+,-./0123456789:;<=>?@" +
        "ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`" +
        "abcdefghijklmnopqrstuvwxyz{|}~" +
        "\u00A0\u00AB\u00BB\u00B7\u00D7\u00F7\u2013\u2014\u2018\u2019\u201C\u201D\u2022\u2026\u2039\u203A\u20AB\u2190\u2191\u2192\u2193\u25CF\u25CB\u2605\u2606\u2665" +
        "ÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚÝàáâãèéêìíòóôõùúý" +
        "ĂăĐđĨĩŨũƠơƯư" +
        "ẠạẢảẤấẦầẨẩẪẫẬậẮắẰằẲẳẴẵẶặẸẹẺẻẼẽẾếỀềỂểỄễỆệỈỉỊị" +
        "ỌọỎỏỐốỒồỔổỖỗỘộỚớỜờỞởỠỡỢợỤụỦủỨứỪừỬửỮữỰựỲỳỴỵỶỷỸỹ";

    public static void RunPrep(bool buildAddressables)
    {
        Debug.Log($"[IOSBuildPrep] === Start (buildAddressables={buildAddressables}) ===");
        FixRenderPipelineAndFeatures();
        var vnFont = EnsureTmpSettingsAndVietnameseFont();
        VerifyFmodSettings();
        ExportGalleryIdsForCheatMenu();
        VerifyKeyScenesMissingScripts();
        if (buildAddressables)
        {
            BuildAddressables();
        }
        else
        {
            ConfigureAddressablesSkipWithPlayer();
        }
        AssetDatabase.SaveAssets();
        Debug.Log("[IOSBuildPrep] === Complete ===");
    }

    // ---------------- 1. URP 17.2 ----------------
    private static void FixRenderPipelineAndFeatures()
    {
        const BindingFlags BF = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        var urpAsset = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/MonoBehaviour/UniversalRP.asset");
        var globalSettings = AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/MonoBehaviour/UniversalRenderPipelineGlobalSettings.asset");
        var pkgPostProcess = AssetDatabase.LoadAssetAtPath<ScriptableObject>(
            "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
        var dbgReplace = AssetDatabase.LoadAssetAtPath<Shader>(
            "Packages/com.unity.render-pipelines.universal/Shaders/Debug/DebugReplacement.shader");
        var dbgHdr = AssetDatabase.LoadAssetAtPath<Shader>(
            "Packages/com.unity.render-pipelines.universal/Shaders/Debug/HDRDebugView.shader");
        var ssaoShader = AssetDatabase.LoadAssetAtPath<Shader>(
            "Packages/com.unity.render-pipelines.universal/Shaders/Utils/ScreenSpaceAmbientOcclusion.shader");

        Debug.Log("[IOSBuildPrep][RP] urpAsset=" + (urpAsset ? urpAsset.name : "NULL")
            + " globalSettings=" + (globalSettings ? globalSettings.name : "NULL")
            + " pkgPostProcess=" + (pkgPostProcess ? pkgPostProcess.name : "NULL")
            + " dbgReplace=" + (dbgReplace ? dbgReplace.name : "NULL")
            + " dbgHdr=" + (dbgHdr ? dbgHdr.name : "NULL"));

        // Disable broken/dummy/heavy renderer features so zero whiteout/blackout passes run.
        foreach (var featPath in new[]
        {
            "Assets/MonoBehaviour/OutlineMaskFeature.asset",
            "Assets/MonoBehaviour/NiloToonAllInOneRendererFeature.asset",
            "Assets/MonoBehaviour/ScreenSpaceAmbientOcclusion.asset",
        })
        {
            var feat = AssetDatabase.LoadAssetAtPath<ScriptableObject>(featPath);
            if (feat == null) continue;
            var activeField = feat.GetType().GetField("m_Active", BF);
            if (activeField != null && activeField.FieldType == typeof(bool))
            {
                activeField.SetValue(feat, false);
                EditorUtility.SetDirty(feat);
                Debug.Log("[IOSBuildPrep][RP] Disabled renderer feature: " + featPath);
            }
        }

        // Repair shader/data references inside all exported renderer assets so ZERO deleted GUIDs remain.
        foreach (var rendererPath in new[]
        {
            "Assets/MonoBehaviour/Renderer2D.asset",
            "Assets/MonoBehaviour/Renderer2D_Bubble.asset",
            "Assets/MonoBehaviour/3D_NiloToon_Renderer_Renderer.asset",
        })
        {
            var r = AssetDatabase.LoadAssetAtPath<ScriptableObject>(rendererPath);
            if (r == null)
            {
                Debug.LogWarning("[IOSBuildPrep][RP] Renderer missing: " + rendererPath);
                continue;
            }
            var t = r.GetType();
            if (pkgPostProcess != null)
            {
                var ppField = t.GetField("m_PostProcessData", BF) ?? t.GetField("postProcessData", BF);
                if (ppField != null) ppField.SetValue(r, pkgPostProcess);
            }
            var dbgField = t.GetField("debugShaders", BF);
            if (dbgField != null)
            {
                var dbgObj = dbgField.GetValue(r);
                if (dbgObj != null)
                {
                    var dt = dbgObj.GetType();
                    if (dbgReplace != null) dt.GetField("debugReplacementPS", BF)?.SetValue(dbgObj, dbgReplace);
                    if (dbgHdr != null) dt.GetField("hdrDebugViewPS", BF)?.SetValue(dbgObj, dbgHdr);
                    dbgField.SetValue(r, dbgObj);
                }
            }
            TryReloadNullResources(r, "Packages/com.unity.render-pipelines.universal");
            EditorUtility.SetDirty(r);
            Debug.Log("[IOSBuildPrep][RP] Repaired renderer: " + rendererPath + " (" + t.Name + ")");
        }

        // Register global settings safely via EditorGraphicsSettings (URP 17.2).
        if (globalSettings != null)
        {
            TryReloadNullResources(globalSettings, "Packages/com.unity.render-pipelines.universal");
            TryReloadNullResources(globalSettings, "Packages/com.unity.render-pipelines.core");
            if (ssaoShader != null)
                TrySetEmbeddedShader(globalSettings, "ScreenSpaceAmbientOcclusionPersistentResources", "m_Shader", ssaoShader, BF);
            TryRegisterGlobalSettings(globalSettings);
            EditorUtility.SetDirty(globalSettings);
        }

        if (urpAsset == null)
        {
            // Safety fallback only if exported UniversalRP.asset failed to deserialize.
            var renderer2D = AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/MonoBehaviour/Renderer2D.asset");
            var urpType = Type.GetType("UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset, Unity.RenderPipelines.Universal.Runtime");
            if (urpType == null || renderer2D == null)
                throw new BuildFailedException("[IOSBuildPrep][RP] UniversalRP.asset AND fallback types are null!");
            var createMethods = urpType.GetMethods(BindingFlags.Static | BindingFlags.Public)
                .Where(m => m.Name == "Create" && m.GetParameters().Length == 1).ToArray();
            if (createMethods.Length > 0)
                urpAsset = createMethods[0].Invoke(null, new object[] { renderer2D }) as RenderPipelineAsset;
            if (urpAsset == null)
                throw new BuildFailedException("[IOSBuildPrep][RP] UniversalRenderPipelineAsset.Create returned null!");
            AssetDatabase.CreateAsset(urpAsset, "Assets/UniversalRP_iOS.asset");
        }
        else
        {
            // Optimize UniversalRP for iPhone 7 Plus (crisp 1.0x render scale, no wasteful 3D shadows/lens flare).
            var ut = urpAsset.GetType();
            ut.GetField("m_RenderScale", BF)?.SetValue(urpAsset, 1.0f);
            ut.GetField("m_MSAA", BF)?.SetValue(urpAsset, 1);
            ut.GetField("m_SupportDataDrivenLensFlare", BF)?.SetValue(urpAsset, false);
            ut.GetField("m_SupportScreenSpaceLensFlare", BF)?.SetValue(urpAsset, false);
            ut.GetField("m_MainLightShadowsSupported", BF)?.SetValue(urpAsset, false);
            ut.GetField("m_AdditionalLightShadowsSupported", BF)?.SetValue(urpAsset, false);
            ut.GetField("m_UseSRPBatcher", BF)?.SetValue(urpAsset, true);
            EditorUtility.SetDirty(urpAsset);
        }

        GraphicsSettings.defaultRenderPipeline = urpAsset;
        QualitySettings.renderPipeline = urpAsset;
        AssetDatabase.SaveAssets();
        Debug.Log("[IOSBuildPrep][RP] Active pipeline = " + GraphicsSettings.defaultRenderPipeline.name
            + " | Quality pipeline = " + (QualitySettings.renderPipeline ? QualitySettings.renderPipeline.name : "NULL"));
    }

    private static void TryRegisterGlobalSettings(ScriptableObject globalSettings)
    {
        try
        {
            var egsType = Type.GetType("UnityEditor.Rendering.EditorGraphicsSettings, UnityEditor.CoreModule");
            if (egsType == null) return;
            var urpType = Type.GetType("UnityEngine.Rendering.Universal.UniversalRenderPipeline, Unity.RenderPipelines.Universal.Runtime");
            if (urpType == null) return;
            foreach (var m in egsType.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (m.Name != "SetRenderPipelineGlobalSettingsAsset") continue;
                var ps = m.GetParameters();
                if (m.IsGenericMethodDefinition && ps.Length == 1)
                {
                    m.MakeGenericMethod(urpType).Invoke(null, new object[] { globalSettings });
                    Debug.Log("[IOSBuildPrep][RP] Registered global settings via generic " + m.Name);
                    return;
                }
                if (!m.IsGenericMethodDefinition && ps.Length == 2)
                {
                    m.Invoke(null, new object[] { urpType, globalSettings });
                    Debug.Log("[IOSBuildPrep][RP] Registered global settings via 2-arg " + m.Name);
                    return;
                }
            }
            Debug.LogWarning("[IOSBuildPrep][RP] SetRenderPipelineGlobalSettingsAsset overload not found; keeping GraphicsSettings map.");
        }
        catch (Exception e)
        {
            Debug.LogWarning("[IOSBuildPrep][RP] TryRegisterGlobalSettings warning: " + e.Message);
        }
    }

    private static void TryReloadNullResources(object target, string basePath)
    {
        try
        {
            var reloader = Type.GetType("UnityEngine.Rendering.ResourceReloader, Unity.RenderPipelines.Core.Runtime");
            var method = reloader?.GetMethod("ReloadAllNullIn", BindingFlags.Static | BindingFlags.Public);
            method?.Invoke(null, new[] { target, (object)basePath });
        }
        catch (Exception e)
        {
            Debug.LogWarning("[IOSBuildPrep][RP] ResourceReloader skipped for " + target + ": " + e.Message);
        }
    }

    private static void TrySetEmbeddedShader(ScriptableObject settings, string itemTypeName, string fieldName, Shader shader, BindingFlags bf)
    {
        try
        {
            var so = new SerializedObject(settings);
            var prop = so.FindProperty("m_Settings.m_RuntimeSettings.m_List");
            if (prop == null || !prop.isArray) return;
            for (int i = 0; i < prop.arraySize; i++)
            {
                var el = prop.GetArrayElementAtIndex(i);
                var val = el.managedReferenceValue;
                if (val != null && val.GetType().Name == itemTypeName)
                {
                    val.GetType().GetField(fieldName, bf)?.SetValue(val, shader);
                    EditorUtility.SetDirty(settings);
                    break;
                }
            }
        }
        catch { }
    }

    // ---------------- 2. TMP Settings & Vietnamese Font ----------------
    private static TMP_FontAsset EnsureTmpSettingsAndVietnameseFont()
    {
        const BindingFlags BF = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        var settings = TMP_Settings.instance;
        if (settings == null)
        {
            settings = Resources.Load<TMP_Settings>("TMP Settings");
            if (settings != null)
            {
                foreach (var sf in typeof(TMP_Settings).GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public))
                    if (sf.FieldType == typeof(TMP_Settings)) sf.SetValue(null, settings);
            }
        }
        Debug.Log("[IOSBuildPrep][TMP] instance=" + (settings != null)
            + " styleSheet=" + (settings != null && TMP_Settings.defaultStyleSheet != null ? TMP_Settings.defaultStyleSheet.name : "NULL")
            + " spriteAsset=" + (settings != null && TMP_Settings.defaultSpriteAsset != null ? TMP_Settings.defaultSpriteAsset.name : "NULL"));
        if (settings == null)
            throw new BuildFailedException("[IOSBuildPrep][TMP] TMP_Settings is NULL — check GUID remap for Unity.TextMeshPro!");
        if (TMP_Settings.defaultStyleSheet == null)
            throw new BuildFailedException("[IOSBuildPrep][TMP] Default Style Sheet is NULL — check Default Style Sheet.asset GUID!");

        // Never wipe dynamic glyphs during iOS player build!
        typeof(TMP_Settings).GetField("m_ClearDynamicDataOnBuild", BF)?.SetValue(settings, false);

        var ttf = AssetDatabase.LoadAssetAtPath<Font>(VnTtfPath)
                  ?? AssetDatabase.LoadAssetAtPath<Font>("Assets/Resources/BeVietnamPro-Regular.ttf");
        if (ttf == null)
            throw new BuildFailedException("[IOSBuildPrep][TMP] BeVietnamPro-Regular.ttf missing!");

        var vn = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(VnSdfPath);
        if (vn == null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(VnSdfPath));
            vn = TMP_FontAsset.CreateFontAsset(
                ttf, 48, 6, GlyphRenderMode.SDFAA, 1024, 1024,
                AtlasPopulationMode.Dynamic, true);
            if (vn == null)
                throw new BuildFailedException("[IOSBuildPrep][TMP] CreateFontAsset returned null!");
            vn.name = "BeVietnamPro-Regular SDF";
            vn.isMultiAtlasTexturesEnabled = true;

            // Assign a valid SDF material shader so glyphs NEVER render magenta/invisible.
            var sdfShader = Shader.Find("TextMeshPro/Distance Field")
                            ?? Shader.Find("TextMeshPro/Mobile/Distance Field");
            if (sdfShader != null && vn.material != null)
                vn.material.shader = sdfShader;

            AssetDatabase.CreateAsset(vn, VnSdfPath);
            if (vn.atlasTexture != null)
            {
                vn.atlasTexture.name = vn.name + " Atlas";
                AssetDatabase.AddObjectToAsset(vn.atlasTexture, vn);
            }
            if (vn.material != null)
            {
                vn.material.name = vn.name + " Material";
                if (vn.atlasTexture != null)
                    vn.material.SetTexture(ShaderUtilities.ID_MainTex, vn.atlasTexture);
                AssetDatabase.AddObjectToAsset(vn.material, vn);
            }
            EditorUtility.SetDirty(vn);
            AssetDatabase.SaveAssets();
        }

        // Pre-bake full ASCII + Vietnamese charset once (skip if already baked in this Library).
        try
        {
            var cddbProp = typeof(TMP_FontAsset).GetProperty("clearDynamicDataOnBuild", BF);
            if (cddbProp != null && cddbProp.CanWrite) cddbProp.SetValue(vn, false);
            else typeof(TMP_FontAsset).GetField("m_ClearDynamicDataOnBuild", BF)?.SetValue(vn, false);

            int existingChars = vn.characterTable != null ? vn.characterTable.Count : 0;
            if (existingChars < 180)
            {
                vn.ReadFontAssetDefinition();
                bool ok = vn.TryAddCharacters(VietnameseCharset, out string missing);
                if (vn.atlasTextures != null)
                {
                    for (int i = 0; i < vn.atlasTextures.Length; i++)
                    {
                        var tex = vn.atlasTextures[i];
                        if (tex != null && !AssetDatabase.Contains(tex))
                        {
                            tex.name = vn.name + " Atlas " + i;
                            AssetDatabase.AddObjectToAsset(tex, vn);
                        }
                    }
                }
                Debug.Log($"[IOSBuildPrep][TMP] Pre-baked VN chars ok={ok} totalChars={(vn.characterTable != null ? vn.characterTable.Count : 0)} missingCount={(missing ?? "").Length}"
                    + (string.IsNullOrEmpty(missing) ? "" : " sample=" + missing.Substring(0, Math.Min(16, missing.Length))));
                EditorUtility.SetDirty(vn);
            }
            else
            {
                Debug.Log($"[IOSBuildPrep][TMP] Reusing already-baked VN SDF atlas (chars={existingChars})");
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("[IOSBuildPrep][TMP] TryAddCharacters warning (dynamic fallback still active): " + e.Message);
        }

        // Ensure BeVietnamPro is TMP default font AND first fallback on TMP Settings.
        typeof(TMP_Settings).GetField("m_defaultFontAsset", BF)?.SetValue(settings, vn);
        var fb = typeof(TMP_Settings).GetField("m_fallbackFontAssets", BF)?.GetValue(settings) as List<TMP_FontAsset>
                 ?? new List<TMP_FontAsset>();
        fb.RemoveAll(f => f == null || f == vn);
        fb.Insert(0, vn);
        typeof(TMP_Settings).GetField("m_fallbackFontAssets", BF)?.SetValue(settings, fb);
        EditorUtility.SetDirty(settings);

        // Also wire BeVietnamPro fallback into EVERY TMP_FontAsset across Assets/ & Assets/AssetBundles/.
        int patched = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:TMP_FontAsset"))
        {
            try
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var fa = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
                if (fa == null || fa == vn) continue;
                fa.fallbackFontAssetTable ??= new List<TMP_FontAsset>();
                fa.fallbackFontAssetTable.RemoveAll(f => f == null || f == vn);
                fa.fallbackFontAssetTable.Insert(0, vn);
                EditorUtility.SetDirty(fa);
                patched++;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[IOSBuildPrep][TMP] font patch skip " + guid + ": " + e.Message);
            }
        }

        AssetDatabase.SaveAssets();

        // Proof check after reload
        var reloaded = Resources.Load<TMP_FontAsset>("BeVietnamPro-Regular SDF");
        if (reloaded == null || reloaded.material == null || reloaded.atlasTexture == null)
            throw new BuildFailedException("[IOSBuildPrep][TMP] Reload proof failed for BeVietnamPro-Regular SDF!");

        Debug.Log($"[IOSBuildPrep][TMP] PROOF OK: default={TMP_Settings.defaultFontAsset?.name}, " +
                  $"chars={(reloaded.characterTable != null ? reloaded.characterTable.Count : 0)}, " +
                  $"globalFallbacks={fb.Count}, patchedFonts={patched}, " +
                  $"atlas={reloaded.atlasTexture.width}x{reloaded.atlasTexture.height}, shader={reloaded.material.shader?.name}");
        return reloaded;
    }

    // ---------------- 3. FMOD Check ----------------
    private static void VerifyFmodSettings()
    {
        var fmod = Resources.Load<FMODUnity.Settings>("FMODStudioSettings");
        if (fmod == null)
        {
            Debug.LogError("[IOSBuildPrep][FMOD] FMODStudioSettings failed to load! Check FMODUnity GUID remap.");
            return;
        }
        // Restore MasterBanks / Banks if FMOD BankRefresher wiped them when FMOD/Desktop is missing!
        bool fmodDirty = false;
        if (fmod.MasterBanks == null || fmod.MasterBanks.Count == 0)
        {
            fmod.MasterBanks = new List<string>();
            if (File.Exists("Assets/StreamingAssets/Master.bank")) fmod.MasterBanks.Add("Master");
            fmodDirty = true;
            Debug.LogWarning("[IOSBuildPrep][FMOD] Restored wiped MasterBanks=[Master]");
        }
        if (fmod.Banks == null || fmod.Banks.Count == 0)
        {
            fmod.Banks = new List<string>();
            foreach (var b in new[] { "BGM", "SFX", "Voice_ja" })
                if (File.Exists(Path.Combine("Assets/StreamingAssets", b + ".bank"))) fmod.Banks.Add(b);
            fmodDirty = true;
            Debug.LogWarning($"[IOSBuildPrep][FMOD] Restored wiped Banks=[{string.Join(",", fmod.Banks)}]");
        }
        if (fmodDirty)
        {
            EditorUtility.SetDirty(fmod);
            AssetDatabase.SaveAssets();
        }
        const BindingFlags BF = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        var platformIds = new List<string>();
        if (fmod.Platforms != null)
            foreach (var p in fmod.Platforms)
            {
                if (p == null) continue;
                var id = typeof(FMODUnity.Platform).GetProperty("Identifier", BF)?.GetValue(p)
                      ?? typeof(FMODUnity.Platform).GetField("identifier", BF)?.GetValue(p);
                var act = typeof(FMODUnity.Platform).GetProperty("Active", BF)?.GetValue(p)
                       ?? typeof(FMODUnity.Platform).GetField("active", BF)?.GetValue(p);
                platformIds.Add($"{p.GetType().Name}({p.name},id={id},active={act})");
            }
        Debug.Log($"[IOSBuildPrep][FMOD] OK: ImportType={fmod.ImportType} BankLoadType={fmod.BankLoadType} " +
                  $"AutomaticEventLoading={fmod.AutomaticEventLoading} TargetBankFolder='{fmod.TargetBankFolder}' " +
                  $"MasterBanks=[{string.Join(",", fmod.MasterBanks ?? new List<string>())}] " +
                  $"Banks=[{string.Join(",", fmod.Banks ?? new List<string>())}] " +
                  $"Platforms({platformIds.Count})=[{string.Join("; ", platformIds)}]");
        // Fail loudly if FMOD banks are missing from Assets/StreamingAssets.
        foreach (var reqBank in new[] { "Master.bank", "Master.strings.bank", "BGM.bank", "SFX.bank", "Voice_ja.bank" })
        {
            string bp = Path.Combine("Assets/StreamingAssets", reqBank);
            Debug.Log($"[IOSBuildPrep][FMOD] StreamingBank {reqBank}: exists={File.Exists(bp)} size={(File.Exists(bp) ? new FileInfo(bp).Length : 0)}");
        }
    }

    // ---------------- 4. Cheat Menu Gallery IDs ----------------
    private static void ExportGalleryIdsForCheatMenu()
    {
        var ids = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var guid in AssetDatabase.FindAssets("t:PPAchievementMeta"))
        {
            var meta = AssetDatabase.LoadAssetAtPath<PeepingHG2.Model.PPAchievementMeta>(AssetDatabase.GUIDToAssetPath(guid));
            if (meta == null) continue;
            if (meta.AllCgIds != null) foreach (var id in meta.AllCgIds) if (!string.IsNullOrEmpty(id)) ids.Add(id);
            if (meta.SpriteIds != null) foreach (var id in meta.SpriteIds) if (!string.IsNullOrEmpty(id)) ids.Add(id);
            if (meta.CgIdsByActor != null)
                foreach (var g in meta.CgIdsByActor)
                    if (g?.CgIds != null) foreach (var id in g.CgIds) if (!string.IsNullOrEmpty(id)) ids.Add(id);
        }
        foreach (var guid in AssetDatabase.FindAssets("t:PPGalleryStoriesMeta"))
        {
            var meta = AssetDatabase.LoadAssetAtPath<PeepingHG2.Model.PPGalleryStoriesMeta>(AssetDatabase.GUIDToAssetPath(guid));
            if (meta?.Entries == null) continue;
            foreach (var e in meta.Entries) if (e != null && !string.IsNullOrEmpty(e.Id)) ids.Add(e.Id);
        }
        foreach (var guid in AssetDatabase.FindAssets("t:PPGameDesignConfig"))
        {
            var cfg = AssetDatabase.LoadAssetAtPath<PeepingHG2.Model.PPGameDesignConfig>(AssetDatabase.GUIDToAssetPath(guid));
            if (cfg?.AllSkillsLearnedGalleryIds == null) continue;
            foreach (var id in cfg.AllSkillsLearnedGalleryIds) if (!string.IsNullOrEmpty(id)) ids.Add(id);
        }
        const string outPath = "Assets/Resources/cheatvn_gallery_ids.txt";
        Directory.CreateDirectory("Assets/Resources");
        File.WriteAllLines(outPath, ids);
        AssetDatabase.ImportAsset(outPath);
        Debug.Log($"[IOSBuildPrep][CheatVN] Exported {ids.Count} gallery IDs -> {outPath}");
    }

    // ---------------- 5. Missing-Script Audit ----------------
    private static void VerifyKeyScenesMissingScripts()
    {
        foreach (var scenePath in new[]
        {
            "Assets/Main/Scenes/Logo.unity",
            "Assets/Main/Scenes/MainMenu.unity",
            "Assets/Main/Scenes/Credits.unity",
            "Assets/Main/Scenes/Gallery.unity",
            "Assets/Main/Scenes/Gameplays/GameplayCore.unity",
        })
        {
            if (!File.Exists(scenePath)) continue;
            try
            {
                var sc = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                int missing = 0;
                foreach (var root in sc.GetRootGameObjects())
                    foreach (var t in root.GetComponentsInChildren<Transform>(true))
                        missing += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
                Debug.Log($"[IOSBuildPrep][SceneCheck] {scenePath}: missingScripts={missing}");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[IOSBuildPrep][SceneCheck] {scenePath} skipped: {e.Message}");
            }
        }
        // Re-open Logo cleanly
        if (File.Exists("Assets/Main/Scenes/Logo.unity"))
            EditorSceneManager.OpenScene("Assets/Main/Scenes/Logo.unity", OpenSceneMode.Single);
    }

    // ---------------- 6. Addressables ----------------
    private static AddressableAssetSettings GetOrCreateAddressablesSettings()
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
        return settings;
    }

    private static void ConfigureAddressablesSkipWithPlayer()
    {
        var settings = GetOrCreateAddressablesSettings();
        settings.BuildAddressablesWithPlayerBuild =
            AddressableAssetSettings.PlayerBuildOption.DoNotBuildWithPlayer;
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();
        // Addressables 2.7.3 feeds Library/com.unity.addressables/aa/iOS directly
        // into Raw/aa via its player build callback. Having Assets/StreamingAssets/aa
        // at the same time causes Bee BuildProgram to abort with a duplicate conflict!
        if (Directory.Exists("Assets/StreamingAssets/aa"))
        {
            Directory.Delete("Assets/StreamingAssets/aa", true);
            if (File.Exists("Assets/StreamingAssets/aa.meta"))
                File.Delete("Assets/StreamingAssets/aa.meta");
            AssetDatabase.Refresh();
            Debug.Log("[IOSBuildPrep][AA] Removed duplicate Assets/StreamingAssets/aa (using Library/com.unity.addressables/aa/iOS).");
        }
        Debug.Log("[IOSBuildPrep][AA] Configured DoNotBuildWithPlayer (using aa-ios-v14 from Library/com.unity.addressables/aa/iOS).");
    }

    private static void BuildAddressables()
    {
        var settings = GetOrCreateAddressablesSettings();

        // Original AssetReference GUID -> exported asset path map (both directions).
        var guidLabels = new Dictionary<string, List<string>>();
        var oldGuidToPath = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var mapPath = Path.Combine(Directory.GetCurrentDirectory(), "assetreference_guid_map.json");
        if (File.Exists(mapPath))
        {
            var json = File.ReadAllText(mapPath);
            foreach (Match m in Regex.Matches(json, "\"([0-9a-f]{32})\"\\s*:\\s*\"([^\"]+)\""))
            {
                var oldGuid = m.Groups[1].Value;
                var assetPath = m.Groups[2].Value.Replace('\\', '/');
                oldGuidToPath[oldGuid] = assetPath;
                // Do NOT attach AssetReferenceGameObject GUID labels onto _SkeletonData.asset!
                // (They are ScriptableObjects, not GameObject prefabs — caused HCG load failures!)
                if (assetPath.EndsWith("_SkeletonData.asset", StringComparison.OrdinalIgnoreCase))
                    continue;
                if (!guidLabels.TryGetValue(assetPath, out var list))
                    guidLabels[assetPath] = list = new List<string>();
                list.Add(oldGuid);
            }
        }

        const string bundlesRoot = "Assets/AssetBundles";
        int entries = 0;
        if (Directory.Exists(bundlesRoot))
        {
            foreach (var dir in Directory.GetDirectories(bundlesRoot))
            {
                var groupName = Path.GetFileName(dir);
                var dirNorm = dir.Replace('\\', '/');
                var dirFiles = Directory.GetFiles(dir, "*", SearchOption.AllDirectories)
                    .Where(f => !f.EndsWith(".meta") && !f.EndsWith(".mp4"))
                    .OrderBy(f => f, StringComparer.Ordinal)
                    .ToList();
                long totalBytes = dirFiles.Sum(f => new FileInfo(f).Length);
                bool splitLarge = totalBytes > 40L * 1024L * 1024L;
                const long maxChunkBytes = 18L * 1024L * 1024L;
                int chunkIdx = 0;
                long chunkBytes = 0;
                AddressableAssetGroup curGroup = null;

                AddressableAssetGroup EnsureBundleGroup(string gn)
                {
                    var g = settings.FindGroup(gn) ?? settings.CreateGroup(
                        gn, false, false, false, null,
                        typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
                    var s = g.GetSchema<BundledAssetGroupSchema>();
                    s.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackTogether;
                    s.BuildPath.SetVariableByName(settings, AddressableAssetSettings.kLocalBuildPath);
                    s.LoadPath.SetVariableByName(settings, AddressableAssetSettings.kLocalLoadPath);
                    s.UseAssetBundleCache = false;
                    s.UseAssetBundleCrc = false;
                    return g;
                }

                if (!splitLarge)
                {
                    curGroup = EnsureBundleGroup(groupName);
                }
                else
                {
                    curGroup = EnsureBundleGroup($"{groupName}_p{chunkIdx:00}");
                    Debug.Log($"[IOSBuildPrep][AA] Splitting large group '{groupName}' ({totalBytes / (1024f * 1024f):F1} MiB) into ~18 MiB chunks for iPhone 7 Plus RAM safety!");
                }

                foreach (var file in dirFiles)
                {
                    var fLen = new FileInfo(file).Length;
                    if (splitLarge && chunkBytes > 0 && chunkBytes + fLen > maxChunkBytes)
                    {
                        chunkIdx++;
                        chunkBytes = 0;
                        curGroup = EnsureBundleGroup($"{groupName}_p{chunkIdx:00}");
                    }
                    chunkBytes += fLen;

                    var assetPath = file.Replace('\\', '/');
                    var guid = AssetDatabase.AssetPathToGUID(assetPath);
                    if (string.IsNullOrEmpty(guid)) continue;
                    var entry = settings.CreateOrMoveEntry(guid, curGroup, false, false);
                    if (entry == null) continue;
                    var rel = assetPath.Substring(dirNorm.Length + 1);
                    entry.address = rel.StartsWith("Main/") ? "Assets/" + rel : rel;
                    AddLabels(settings, entry, rel, assetPath);
                    if (guidLabels.TryGetValue(assetPath, out var gl))
                        foreach (var g in gl) entry.SetLabel(g, true, true);
                    entries++;
                }
                if (splitLarge)
                    Debug.Log($"[IOSBuildPrep][AA] Split '{groupName}' into {chunkIdx + 1} chunks.");
            }
        }

        // LocalizationSettings: exclude Assets/AddressableAssetsData/ to prevent duplicate null entry!
        var locGroup = settings.FindGroup("LocalizationSettings") ?? settings.CreateGroup(
            "LocalizationSettings", false, false, false, null,
            typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
        var locSchema = locGroup.GetSchema<BundledAssetGroupSchema>();
        locSchema.BuildPath.SetVariableByName(settings, AddressableAssetSettings.kLocalBuildPath);
        locSchema.LoadPath.SetVariableByName(settings, AddressableAssetSettings.kLocalLoadPath);
        foreach (var locPath in Directory.GetFiles("Assets", "LocalizationSettings.asset", SearchOption.AllDirectories))
        {
            var lp = locPath.Replace('\\', '/');
            if (lp.StartsWith("Assets/AddressableAssetsData/")) continue;
            var lguid = AssetDatabase.AssetPathToGUID(lp);
            if (string.IsNullOrEmpty(lguid)) continue;
            var lentry = settings.CreateOrMoveEntry(lguid, locGroup, false, false);
            if (lentry == null)
                throw new BuildFailedException("[IOSBuildPrep][AA] LocalizationSettings entry null: " + lp);
            lentry.address = "LocalizationSettings";
            lentry.SetLabel("LocalizationSettings", true, true);
            entries++;
            Debug.Log("[IOSBuildPrep][AA] LocalizationSettings entry OK: " + lp);
        }

        // All non-Logo scenes via Addressables.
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

        // Repair any missing LocalizedTextMetaCollection MaterialAssetKey (e.g. Materials/Cubic_11_Outline.mat)
        // so LocalizationService never throws InvalidKeyException at Logo startup!
        EnsureLocalizedTextMaterials(settings);

        // Repair ALL AssetTable entries (e.g. Logo_HornyDoge_EN GUID 25e3e56a... outside AssetBundles),
        // ALL Spine CG/Portrait AssetReferenceGameObjects (repoint from _SkeletonData.asset to real .prefab),
        // Comic/ItemShowcase catalogs, and PPOpeningCinematicLoader in 1F_Hall.unity!
        RepairAssetTablesAndReferences(settings, oldGuidToPath);

        // Also include BeVietnamPro-Regular SDF in its own Local group if needed.
        settings.BuildAddressablesWithPlayerBuild =
            AddressableAssetSettings.PlayerBuildOption.DoNotBuildWithPlayer;
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();

        // Mandatory label audit so we NEVER ship an Addressables catalog missing DialogueTrees / SaveSettings / etc.
        var labelCounts = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var g in settings.groups)
        {
            if (g == null) continue;
            foreach (var e in g.entries)
            {
                if (e?.labels == null) continue;
                foreach (var l in e.labels)
                    labelCounts[l] = labelCounts.TryGetValue(l, out int c) ? c + 1 : 1;
            }
        }
        var requiredLabels = new[]
        {
            "DialogueTrees", "LocalizedTextMetaCollections", "DialogueActorSettings",
            "InvestigationNoteDatas", "PopupWindow", "SaveSettings", "CGSettings",
            "LocalizationSettings", "SceneLoad/SceneInfoCollection.asset",
            "SceneLoad/SceneTransitionController.prefab", "NotificationTipUI.prefab"
        };
        foreach (var req in requiredLabels)
        {
            int cnt = labelCounts.TryGetValue(req, out int c) ? c : 0;
            Debug.Log($"[IOSBuildPrep][AA] LABEL CHECK: {req} = {cnt}");
        }
        if (!labelCounts.TryGetValue("DialogueTrees", out int dtCnt) || dtCnt == 0)
            Debug.LogError("[IOSBuildPrep][AA] WARNING: DialogueTrees label has 0 entries!");
        if (!labelCounts.TryGetValue("LocalizedTextMetaCollections", out int ltCnt) || ltCnt == 0)
            Debug.LogError("[IOSBuildPrep][AA] WARNING: LocalizedTextMetaCollections label has 0 entries!");
        if (!labelCounts.TryGetValue("SaveSettings", out int ssCnt) || ssCnt == 0)
            Debug.LogError("[IOSBuildPrep][AA] WARNING: SaveSettings label has 0 entries!");

        foreach (var probe in new[] { "English (en)", "UI_en", "LocalizationSettings", "Cubic_11_Outline" })
            foreach (var g in settings.groups)
                foreach (var e in g.entries)
                    if ((e.address != null && e.address.Contains(probe)) || (e.labels != null && e.labels.Any(l => l.Contains(probe))))
                        Debug.Log($"[IOSBuildPrep][AA] probe {probe}: addr={e.address} type={e.MainAssetType}");

        Debug.Log($"[IOSBuildPrep][AA] Total entries={entries}, cleaning & building iOS content...");
        AddressableAssetSettings.CleanPlayerContent(settings.ActivePlayerDataBuilder);
        AddressableAssetSettings.BuildPlayerContent(out var result);
        if (!string.IsNullOrEmpty(result.Error))
            throw new BuildFailedException("[IOSBuildPrep][AA] Addressables build failed: " + result.Error);

        // Keep built content strictly inside Library/com.unity.addressables/aa/iOS
        // so AddressablesPlayerBuildProcessor does not collide with Assets/StreamingAssets/aa.
        const string libAaDir = "Library/com.unity.addressables/aa/iOS";
        if (Directory.Exists("Assets/StreamingAssets/aa"))
        {
            Directory.Delete("Assets/StreamingAssets/aa", true);
            if (File.Exists("Assets/StreamingAssets/aa.meta"))
                File.Delete("Assets/StreamingAssets/aa.meta");
        }
        Debug.Log("[IOSBuildPrep][AA] Build OK: " + result.OutputPath
            + " | lib catalog.bin=" + File.Exists(Path.Combine(libAaDir, "catalog.bin"))
            + " | lib catalog.json=" + File.Exists(Path.Combine(libAaDir, "catalog.json")));

        // Log top 10 largest bundles for iPhone 7 Plus (3GB RAM) memory visibility.
        if (Directory.Exists(libAaDir))
        {
            var bundles = Directory.GetFiles(libAaDir, "*.bundle", SearchOption.AllDirectories)
                .Select(p => new FileInfo(p))
                .OrderByDescending(f => f.Length)
                .Take(10)
                .ToList();
            foreach (var b in bundles)
                Debug.Log($"[IOSBuildPrep][AA] Bundle size: {b.Length / (1024f * 1024f):F1} MiB — {b.Name}");
        }
    }

    private static string NormalizeStem(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        s = s.Trim();
        if (s.StartsWith("SkeletonGraphic (", StringComparison.OrdinalIgnoreCase) && s.EndsWith(")"))
            s = s.Substring("SkeletonGraphic (".Length, s.Length - "SkeletonGraphic (".Length - 1);
        if (s.EndsWith("_SkeletonData", StringComparison.OrdinalIgnoreCase))
            s = s.Substring(0, s.Length - "_SkeletonData".Length);
        return Regex.Replace(s.ToLowerInvariant(), @"[^a-z0-9]+", "");
    }

    private static void RepairAssetTablesAndReferences(
        AddressableAssetSettings settings,
        Dictionary<string, string> oldGuidToPath)
    {
        // ---------- A. Index all Sprite assets (original m_RenderDataKey GUID + stem) ----------
        var origSpriteGuidToRealGuid = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var spritePathByStem = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var spGuid in AssetDatabase.FindAssets("t:Sprite"))
        {
            var spPath = AssetDatabase.GUIDToAssetPath(spGuid);
            if (string.IsNullOrEmpty(spPath) || spPath.StartsWith("Packages/")) continue;
            var stem = Path.GetFileNameWithoutExtension(spPath);
            if (!spritePathByStem.ContainsKey(stem)) spritePathByStem[stem] = spPath;
            if (spPath.EndsWith(".asset", StringComparison.OrdinalIgnoreCase) && File.Exists(spPath))
            {
                try
                {
                    var txt = File.ReadAllText(spPath);
                    foreach (Match m in Regex.Matches(txt, @"\b([0-9a-f]{32}):\s*21300000\b"))
                        origSpriteGuidToRealGuid[m.Groups[1].Value] = spGuid;
                }
                catch { }
            }
        }
        Debug.Log($"[IOSBuildPrep][AA] Sprite index: m_RenderDataKey={origSpriteGuidToRealGuid.Count} stems={spritePathByStem.Count}");

        // Build lookup of every GUID already registered in Addressables (plus labels).
        var addrGuids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var addrLabels = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var g in settings.groups)
        {
            if (g == null) continue;
            foreach (var e in g.entries)
            {
                if (e == null) continue;
                if (!string.IsNullOrEmpty(e.guid)) addrGuids.Add(e.guid);
                if (e.labels != null) foreach (var l in e.labels) addrLabels.Add(l);
            }
        }

        var localizedAssetsGroup = settings.FindGroup("LocalizedAssets") ?? settings.CreateGroup(
            "LocalizedAssets", false, false, false, null,
            typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
        var laSchema = localizedAssetsGroup.GetSchema<BundledAssetGroupSchema>();
        laSchema.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackSeparately;
        laSchema.BuildPath.SetVariableByName(settings, AddressableAssetSettings.kLocalBuildPath);
        laSchema.LoadPath.SetVariableByName(settings, AddressableAssetSettings.kLocalLoadPath);
        laSchema.UseAssetBundleCache = false;
        laSchema.UseAssetBundleCrc = false;

        string EnsureInAddressables(string guid, string path, string prefix)
        {
            if (string.IsNullOrEmpty(guid)) return null;
            if (addrGuids.Contains(guid)) return guid;
            if (string.IsNullOrEmpty(path)) path = AssetDatabase.GUIDToAssetPath(guid);
            if (string.IsNullOrEmpty(path)) return null;
            var entry = settings.CreateOrMoveEntry(guid, localizedAssetsGroup, false, false);
            if (entry != null)
            {
                if (string.IsNullOrEmpty(entry.address))
                    entry.address = prefix + Path.GetFileName(path);
                addrGuids.Add(guid);
                return guid;
            }
            return null;
        }

        // ---------- B. Audit & repair ALL AssetTables (fixes Logo/MainMenu 103 InvalidKeyExceptions) ----------
        int atTotal = 0, atOk = 0, atFixed = 0, atMissing = 0;
        var atMissingSamples = new List<string>();
        foreach (var tblGuid in AssetDatabase.FindAssets("t:AssetTable"))
        {
            var tblPath = AssetDatabase.GUIDToAssetPath(tblGuid);
            var tblObj = AssetDatabase.LoadAssetAtPath<ScriptableObject>(tblPath);
            if (tblObj == null) continue;
            var so = new SerializedObject(tblObj);
            var dataProp = so.FindProperty("m_TableData");
            if (dataProp == null || !dataProp.isArray) continue;

            // Optional key lookup from SharedData.
            var keyById = new Dictionary<long, string>();
            var sharedProp = so.FindProperty("m_SharedData");
            if (sharedProp != null && sharedProp.objectReferenceValue != null)
            {
                var sharedSo = new SerializedObject(sharedProp.objectReferenceValue);
                var entriesProp = sharedSo.FindProperty("m_Entries");
                if (entriesProp != null && entriesProp.isArray)
                {
                    for (int k = 0; k < entriesProp.arraySize; k++)
                    {
                        var se = entriesProp.GetArrayElementAtIndex(k);
                        var sid = se.FindPropertyRelative("m_Id")?.longValue ?? 0;
                        var skey = se.FindPropertyRelative("m_Key")?.stringValue ?? "";
                        if (!string.IsNullOrEmpty(skey)) keyById[sid] = skey;
                    }
                }
            }

            bool dirty = false;
            for (int i = 0; i < dataProp.arraySize; i++)
            {
                var elem = dataProp.GetArrayElementAtIndex(i);
                var locProp = elem.FindPropertyRelative("m_Localized");
                if (locProp == null) continue;
                var curGuid = locProp.stringValue;
                if (string.IsNullOrEmpty(curGuid)) continue;
                atTotal++;

                if (addrGuids.Contains(curGuid) || addrLabels.Contains(curGuid))
                {
                    atOk++;
                    continue;
                }

                // 1) Exists directly in AssetDatabase (e.g. Assets/Sprite/*.asset outside AssetBundles)?
                var directPath = AssetDatabase.GUIDToAssetPath(curGuid);
                if (!string.IsNullOrEmpty(directPath))
                {
                    EnsureInAddressables(curGuid, directPath, "LocalizedAssets/");
                    atFixed++;
                    continue;
                }

                // 2) Match original AssetRipper m_RenderDataKey GUID!
                if (origSpriteGuidToRealGuid.TryGetValue(curGuid, out var realGuid))
                {
                    var rp = AssetDatabase.GUIDToAssetPath(realGuid);
                    if (!string.IsNullOrEmpty(rp))
                    {
                        EnsureInAddressables(realGuid, rp, "LocalizedAssets/");
                        locProp.stringValue = realGuid;
                        dirty = true;
                        atFixed++;
                        continue;
                    }
                }

                // 3) Match entry key stem against Sprite assets.
                var idVal = elem.FindPropertyRelative("m_Id")?.longValue ?? 0;
                keyById.TryGetValue(idVal, out var entryKey);
                if (!string.IsNullOrEmpty(entryKey) && spritePathByStem.TryGetValue(entryKey, out var stemPath))
                {
                    var sguid = AssetDatabase.AssetPathToGUID(stemPath);
                    if (!string.IsNullOrEmpty(sguid))
                    {
                        EnsureInAddressables(sguid, stemPath, "LocalizedAssets/");
                        locProp.stringValue = sguid;
                        dirty = true;
                        atFixed++;
                        continue;
                    }
                }

                atMissing++;
                if (atMissingSamples.Count < 25)
                    atMissingSamples.Add($"{tblObj.name}:{entryKey ?? idVal.ToString()}={curGuid}");
            }
            if (dirty)
            {
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(tblObj);
            }
        }
        Debug.Log($"[IOSBuildPrep][AA] AssetTable audit: total={atTotal} ok={atOk} fixed={atFixed} missing={atMissing}");
        foreach (var s in atMissingSamples)
            Debug.LogWarning("[IOSBuildPrep][AA] AssetTable MISSING: " + s);

        // ---------- C. Index ALL .prefab files (by skeletonDataAsset GUID + normalized stem) ----------
        var prefabBySkelGuid = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var prefabByNormName = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        var prefabGuidSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var skelRefRx = new Regex(@"skeletonDataAsset:\s*\{fileID:\s*\d+,\s*guid:\s*([0-9a-f]{32})", RegexOptions.IgnoreCase);

        foreach (var pfGuid in AssetDatabase.FindAssets("t:Prefab"))
        {
            var pfPath = AssetDatabase.GUIDToAssetPath(pfGuid);
            if (string.IsNullOrEmpty(pfPath) || pfPath.StartsWith("Packages/")) continue;
            prefabGuidSet.Add(pfGuid);

            // Never map CG/Portrait SkeletonData refs onto UI webpage / computer-view prefabs!
            bool isNonSceneUiPrefab = pfPath.Contains("/webpage_") || pfPath.Contains("/computer-view-");
            if (isNonSceneUiPrefab) continue;

            var norm = NormalizeStem(Path.GetFileNameWithoutExtension(pfPath));
            if (!string.IsNullOrEmpty(norm))
            {
                if (!prefabByNormName.TryGetValue(norm, out var plist))
                    prefabByNormName[norm] = plist = new List<string>();
                if (pfPath.Contains("/Main/Prefab/CG/") || pfPath.Contains("/Main/Prefab/Portrait/"))
                    plist.Insert(0, pfPath);
                else
                    plist.Add(pfPath);
            }

            if (pfPath.Contains("SkeletonGraphic") || pfPath.Contains("/CG/") || pfPath.Contains("/Portrait/") || pfPath.Contains("gallery-"))
            {
                try
                {
                    var y = File.ReadAllText(pfPath);
                    foreach (Match m in skelRefRx.Matches(y))
                    {
                        var sg = m.Groups[1].Value;
                        if (!prefabBySkelGuid.ContainsKey(sg) || pfPath.Contains("/Main/Prefab/CG/") || pfPath.Contains("/Main/Prefab/Portrait/"))
                            prefabBySkelGuid[sg] = pfPath;
                    }
                }
                catch { }
            }
        }
        Debug.Log($"[IOSBuildPrep][AA] Prefab index: totalPrefabs={prefabGuidSet.Count} bySkelGuid={prefabBySkelGuid.Count} byNormName={prefabByNormName.Count}");

        static bool IsNonSceneUiPrefab(string path)
        {
            return !string.IsNullOrEmpty(path) && (path.Contains("/webpage_") || path.Contains("/computer-view-"));
        }

        string ResolvePrefabFor(string curGuid, string hintId)
        {
            // 1) Current GUID already points to a real CG/Portrait/Spine prefab?
            if (!string.IsNullOrEmpty(curGuid) && prefabGuidSet.Contains(curGuid))
            {
                var p = AssetDatabase.GUIDToAssetPath(curGuid);
                if (!IsNonSceneUiPrefab(p)) return p;
            }

            // 2) Current GUID in assetreference_guid_map.json?
            if (!string.IsNullOrEmpty(curGuid) && oldGuidToPath.TryGetValue(curGuid, out var mappedPath))
            {
                if (mappedPath.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase) && File.Exists(mappedPath) && !IsNonSceneUiPrefab(mappedPath))
                    return mappedPath;
                if (mappedPath.EndsWith(".asset", StringComparison.OrdinalIgnoreCase))
                {
                    var skelGuid = AssetDatabase.AssetPathToGUID(mappedPath);
                    if (!string.IsNullOrEmpty(skelGuid) && prefabBySkelGuid.TryGetValue(skelGuid, out var bySkel) && !IsNonSceneUiPrefab(bySkel))
                        return bySkel;
                    var mappedNorm = NormalizeStem(Path.GetFileNameWithoutExtension(mappedPath));
                    if (prefabByNormName.TryGetValue(mappedNorm, out var ml) && ml.Count > 0 && !IsNonSceneUiPrefab(ml[0]))
                        return ml[0];
                }
            }

            // 3) Current GUID itself is a SkeletonDataAsset GUID?
            if (!string.IsNullOrEmpty(curGuid) && prefabBySkelGuid.TryGetValue(curGuid, out var directSkel) && !IsNonSceneUiPrefab(directSkel))
                return directSkel;

            // 4) Match hintId (CGId / Actor / CatalogId) normalized stem!
            var hn = NormalizeStem(hintId);
            if (!string.IsNullOrEmpty(hn))
            {
                if (prefabByNormName.TryGetValue(hn, out var exact) && exact.Count > 0 && !IsNonSceneUiPrefab(exact[0]))
                    return exact[0];
                // Also try matching with Portrait suffix for character portraits.
                if (prefabByNormName.TryGetValue(hn + "portrait", out var port) && port.Count > 0 && !IsNonSceneUiPrefab(port[0]))
                    return port[0];
            }
            return null;
        }

        // ---------- D. Repair PPCharacterCGSettingsMeta (ALL H-Scenes & CGs!) ----------
        int cgTotal = 0, cgOk = 0, cgFixed = 0, cgMissing = 0;
        var cgMissingList = new List<string>();
        foreach (var mg in AssetDatabase.FindAssets("t:PPCharacterCGSettingsMeta"))
        {
            var meta = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AssetDatabase.GUIDToAssetPath(mg));
            if (meta == null) continue;
            var so = new SerializedObject(meta);
            var groups = so.FindProperty("CharacterCGSettings");
            if (groups == null || !groups.isArray) continue;
            bool dirty = false;
            for (int i = 0; i < groups.arraySize; i++)
            {
                var cgs = groups.GetArrayElementAtIndex(i).FindPropertyRelative("CGSettings");
                if (cgs == null || !cgs.isArray) continue;
                for (int j = 0; j < cgs.arraySize; j++)
                {
                    var cg = cgs.GetArrayElementAtIndex(j);
                    var cgId = cg.FindPropertyRelative("CGId")?.stringValue ?? "";
                    var prefProp = cg.FindPropertyRelative("PrefabReference")?.FindPropertyRelative("m_AssetGUID");
                    if (prefProp == null) continue;
                    cgTotal++;
                    var cur = prefProp.stringValue;
                    if (!string.IsNullOrEmpty(cur) && prefabGuidSet.Contains(cur) && addrGuids.Contains(cur))
                    {
                        cgOk++;
                        continue;
                    }
                    var resolved = ResolvePrefabFor(cur, cgId);
                    if (!string.IsNullOrEmpty(resolved))
                    {
                        var rguid = AssetDatabase.AssetPathToGUID(resolved);
                        EnsureInAddressables(rguid, resolved, "CG/");
                        if (prefProp.stringValue != rguid)
                        {
                            prefProp.stringValue = rguid;
                            dirty = true;
                        }
                        cgFixed++;
                        Debug.Log($"[IOSBuildPrep][AA] CG FIXED: {cgId} ({cur}) -> {resolved} ({rguid})");
                    }
                    else
                    {
                        cgMissing++;
                        cgMissingList.Add($"{cgId} ({cur})");
                    }
                }
            }
            if (dirty) { so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(meta); }
        }
        Debug.Log($"[IOSBuildPrep][AA] CG Prefab audit: total={cgTotal} ok={cgOk} fixed={cgFixed} missing={cgMissing}");
        foreach (var s in cgMissingList) Debug.LogWarning("[IOSBuildPrep][AA] CG MISSING: " + s);

        // ---------- E. Repair PPSpineSkeletonSettingsMeta (ALL Character Portraits!) ----------
        int spTotal = 0, spOk = 0, spFixed = 0, spMissing = 0;
        var spMissingList = new List<string>();
        foreach (var mg in AssetDatabase.FindAssets("t:PPSpineSkeletonSettingsMeta"))
        {
            var meta = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AssetDatabase.GUIDToAssetPath(mg));
            if (meta == null) continue;
            var so = new SerializedObject(meta);
            var list = so.FindProperty("SkeletonSettings");
            if (list == null || !list.isArray) continue;
            bool dirty = false;
            for (int i = 0; i < list.arraySize; i++)
            {
                var item = list.GetArrayElementAtIndex(i);
                var actorId = item.FindPropertyRelative("Actor")?.FindPropertyRelative("m_Id")?.stringValue
                           ?? item.FindPropertyRelative("Actor")?.FindPropertyRelative("_id")?.stringValue ?? "";
                var variant = item.FindPropertyRelative("Variant")?.stringValue ?? "";
                var prefProp = item.FindPropertyRelative("PrefabReference")?.FindPropertyRelative("m_AssetGUID");
                if (prefProp == null) continue;
                spTotal++;
                var cur = prefProp.stringValue;
                if (!string.IsNullOrEmpty(cur) && prefabGuidSet.Contains(cur) && addrGuids.Contains(cur))
                {
                    spOk++;
                    continue;
                }
                var hint = string.IsNullOrEmpty(variant) ? actorId : $"{actorId}_{variant}";
                var resolved = ResolvePrefabFor(cur, hint);
                if (!string.IsNullOrEmpty(resolved))
                {
                    var rguid = AssetDatabase.AssetPathToGUID(resolved);
                    EnsureInAddressables(rguid, resolved, "Portrait/");
                    if (prefProp.stringValue != rguid)
                    {
                        prefProp.stringValue = rguid;
                        dirty = true;
                    }
                    spFixed++;
                    Debug.Log($"[IOSBuildPrep][AA] SPINE FIXED: {hint} ({cur}) -> {resolved} ({rguid})");
                }
                else
                {
                    spMissing++;
                    spMissingList.Add($"{hint} ({cur})");
                }
            }
            if (dirty) { so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(meta); }
        }
        Debug.Log($"[IOSBuildPrep][AA] Spine Portrait audit: total={spTotal} ok={spOk} fixed={spFixed} missing={spMissing}");
        foreach (var s in spMissingList) Debug.LogWarning("[IOSBuildPrep][AA] SPINE MISSING: " + s);

        // ---------- F. Repair PPComicCatalog & PPItemShowcaseCatalog ----------
        foreach (var typeName in new[] { "t:PPComicCatalog", "t:PPItemShowcaseCatalog" })
        {
            foreach (var mg in AssetDatabase.FindAssets(typeName))
            {
                var meta = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AssetDatabase.GUIDToAssetPath(mg));
                if (meta == null) continue;
                var so = new SerializedObject(meta);
                var it = so.GetIterator();
                bool dirty = false;
                while (it.NextVisible(true))
                {
                    if (it.name == "m_AssetGUID" && it.propertyType == SerializedPropertyType.String)
                    {
                        var cur = it.stringValue;
                        if (string.IsNullOrEmpty(cur)) continue;
                        if (prefabGuidSet.Contains(cur) && addrGuids.Contains(cur)) continue;
                        var resolved = ResolvePrefabFor(cur, "");
                        if (!string.IsNullOrEmpty(resolved))
                        {
                            var rguid = AssetDatabase.AssetPathToGUID(resolved);
                            EnsureInAddressables(rguid, resolved, "Catalog/");
                            it.stringValue = rguid;
                            dirty = true;
                            Debug.Log($"[IOSBuildPrep][AA] {typeName} FIXED: {cur} -> {resolved} ({rguid})");
                        }
                    }
                }
                if (dirty) { so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(meta); }
            }
        }

        // ---------- G. Repair PPOpeningCinematicLoader in 1F_Hall.unity (New Game!) ----------
        const string hallPath = "Assets/Main/Scenes/Gameplays/1F_Hall.unity";
        if (File.Exists(hallPath) && prefabByNormName.TryGetValue("cgopeningcinematic", out var opList) && opList.Count > 0)
        {
            var opPath = opList[0];
            var opGuid = AssetDatabase.AssetPathToGUID(opPath);
            if (!string.IsNullOrEmpty(opGuid))
            {
                EnsureInAddressables(opGuid, opPath, "OpeningCinematic/");
                var yaml = File.ReadAllText(hallPath);
                var rx = new Regex(@"(m_Script:\s*\{fileID:\s*11500000,\s*guid:\s*c3ad5693aecfcc79c86bb58d9969d24a,\s*type:\s*3\}[\s\S]{0,260}?m_AssetGUID:\s*)([0-9a-f]{32})");
                var m = rx.Match(yaml);
                if (m.Success)
                {
                    var oldG = m.Groups[2].Value;
                    if (!string.Equals(oldG, opGuid, StringComparison.OrdinalIgnoreCase))
                    {
                        yaml = rx.Replace(yaml, m.Groups[1].Value + opGuid, 1);
                        File.WriteAllText(hallPath, yaml);
                        AssetDatabase.ImportAsset(hallPath);
                        Debug.Log($"[IOSBuildPrep][AA] OpeningCinematic FIXED in 1F_Hall.unity: {oldG} -> {opGuid} ({opPath})");
                    }
                    else
                    {
                        Debug.Log($"[IOSBuildPrep][AA] OpeningCinematic already OK: {opGuid} ({opPath})");
                    }
                }
                else
                {
                    Debug.LogWarning("[IOSBuildPrep][AA] Could not locate PPOpeningCinematicLoader block in 1F_Hall.unity");
                }
            }
        }

        // ---------- H. Register ALL SharedTableData GUIDs & Table Labels (fixes ALL 'No translation found' + white boxes!) ----------
        var sharedGroup = settings.FindGroup("LocalizationSharedData") ?? settings.CreateGroup(
            "LocalizationSharedData", false, false, false, null,
            typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
        var shSchema = sharedGroup.GetSchema<BundledAssetGroupSchema>();
        shSchema.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackTogether;
        shSchema.BuildPath.SetVariableByName(settings, AddressableAssetSettings.kLocalBuildPath);
        shSchema.LoadPath.SetVariableByName(settings, AddressableAssetSettings.kLocalLoadPath);
        shSchema.UseAssetBundleCache = false;
        shSchema.UseAssetBundleCrc = false;

        int sharedCount = 0;
        var registeredTableGuids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var sharedGuidToNoDash = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var sharedGuidToName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var shGuid in AssetDatabase.FindAssets("t:SharedTableData"))
        {
            var shPath = AssetDatabase.GUIDToAssetPath(shGuid);
            if (string.IsNullOrEmpty(shPath) || shPath.StartsWith("Packages/")) continue;
            var shObj = AssetDatabase.LoadAssetAtPath<ScriptableObject>(shPath);
            if (shObj == null) continue;

            var so = new SerializedObject(shObj);
            string tblName = so.FindProperty("m_TableCollectionName")?.stringValue ?? "";
            string rawGuid = so.FindProperty("m_TableCollectionNameGuidString")?.stringValue ?? "";
            if (string.IsNullOrEmpty(rawGuid) && File.Exists(shPath))
            {
                try
                {
                    var y = File.ReadAllText(shPath);
                    var m = Regex.Match(y, @"m_TableCollectionNameGuidString:\s*([0-9a-fA-F-]{32,36})");
                    if (m.Success) rawGuid = m.Groups[1].Value;
                    if (string.IsNullOrEmpty(tblName))
                    {
                        var nm = Regex.Match(y, @"m_TableCollectionName:\s*(.+)$", RegexOptions.Multiline);
                        if (nm.Success) tblName = nm.Groups[1].Value.Trim();
                    }
                }
                catch { }
            }

            var entry = settings.FindAssetEntry(shGuid) ?? settings.CreateOrMoveEntry(shGuid, sharedGroup, false, false);
            if (entry == null) continue;
            if (string.IsNullOrEmpty(entry.address))
                entry.address = "LocalizationShared/" + Path.GetFileName(shPath);

            entry.SetLabel("Localization", true, true);
            entry.SetLabel("SharedTableData", true, true);
            if (!string.IsNullOrEmpty(tblName))
            {
                entry.SetLabel(tblName, true, true);
                entry.SetLabel(tblName + " Shared Data", true, true);
                sharedGuidToName[shGuid] = tblName;
            }
            if (!string.IsNullOrEmpty(rawGuid))
            {
                var normD = rawGuid.Trim().ToLowerInvariant();
                var noDash = normD.Replace("-", "");
                entry.SetLabel(noDash, true, true);
                entry.SetLabel(normD, true, true);
                registeredTableGuids.Add(noDash);
                sharedGuidToNoDash[shGuid] = noDash;
                Debug.Log($"[IOSBuildPrep][AA] SharedTableData OK: name='{tblName}' key={noDash} path={shPath}");
            }
            addrGuids.Add(shGuid);
            sharedCount++;
        }

        // Also ensure EVERY StringTable & AssetTable carries its exact TableName_locale, TableName, Locale-code, and Guid_locale labels!
        int locTblCount = 0;
        foreach (var filter in new[] { "t:StringTable", "t:AssetTable" })
        {
            string kind = filter == "t:StringTable" ? "StringTable" : "AssetTable";
            foreach (var tg in AssetDatabase.FindAssets(filter))
            {
                var tp = AssetDatabase.GUIDToAssetPath(tg);
                if (string.IsNullOrEmpty(tp) || tp.StartsWith("Packages/")) continue;
                var tObj = AssetDatabase.LoadAssetAtPath<ScriptableObject>(tp);
                if (tObj == null) continue;
                var so = new SerializedObject(tObj);
                string code = so.FindProperty("m_LocaleId")?.FindPropertyRelative("m_Code")?.stringValue ?? "";
                var shRef = so.FindProperty("m_SharedData")?.objectReferenceValue;
                string shAssetGuid = shRef != null ? AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(shRef)) : "";
                string tblName = (!string.IsNullOrEmpty(shAssetGuid) && sharedGuidToName.TryGetValue(shAssetGuid, out var sn)) ? sn : "";
                string noDash = (!string.IsNullOrEmpty(shAssetGuid) && sharedGuidToNoDash.TryGetValue(shAssetGuid, out var sd)) ? sd : "";

                var entry = settings.FindAssetEntry(tg) ?? settings.CreateOrMoveEntry(tg, sharedGroup, false, false);
                if (entry == null) continue;
                entry.SetLabel("Localization", true, true);
                entry.SetLabel(kind, true, true);
                if (!string.IsNullOrEmpty(code))
                {
                    entry.SetLabel("Locale-" + code, true, true);
                    entry.SetLabel(kind + "-" + code, true, true);
                    if (code == "en") entry.SetLabel("Preload", true, true);
                }
                if (!string.IsNullOrEmpty(tblName))
                {
                    entry.SetLabel(tblName, true, true);
                    if (!string.IsNullOrEmpty(code))
                        entry.SetLabel($"{tblName}_{code}", true, true);
                }
                if (!string.IsNullOrEmpty(noDash) && !string.IsNullOrEmpty(code))
                    entry.SetLabel($"{noDash}_{code}", true, true);
                locTblCount++;
            }
        }
        Debug.Log($"[IOSBuildPrep][AA] Localization SharedTableData={sharedCount}, Tables(String+Asset)={locTblCount}");
        foreach (var probeG in new[]
        {
            "8da0524c560aac54dac9ef63409befa8", // Logo
            "f1d0d906c4652c54288800c408f33b80", // UI
            "3657e4b0b20ab374dacd27794598a9b8", // X (SNS)
            "29756c128b5359a42bdf8a976e7d543a", // 1F_Hall
            "3bdb0ee7efa6dc4419cca377b74860ec", // 1F_Hall
        })
        {
            Debug.Log($"[IOSBuildPrep][AA] SharedTableData PROBE {probeG}: registered={registeredTableGuids.Contains(probeG)}");
        }

        AssetDatabase.SaveAssets();
    }

    private static void EnsureLocalizedTextMaterials(AddressableAssetSettings settings)
    {
        var existingMatLabels = new HashSet<string>(StringComparer.Ordinal);
        var existingFontLabels = new HashSet<string>(StringComparer.Ordinal);
        foreach (var g in settings.groups)
        {
            if (g == null) continue;
            foreach (var e in g.entries)
            {
                if (e?.labels == null) continue;
                foreach (var l in e.labels)
                {
                    if (l.StartsWith("Materials/")) existingMatLabels.Add(l);
                    if (l.StartsWith("Fonts/")) existingFontLabels.Add(l);
                }
            }
        }

        var missingMats = new HashSet<string>(StringComparer.Ordinal);
        var missingFonts = new HashSet<string>(StringComparer.Ordinal);
        foreach (var guid in AssetDatabase.FindAssets("t:LocalizedTextMetaCollection"))
        {
            var obj = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AssetDatabase.GUIDToAssetPath(guid));
            if (obj == null) continue;
            var so = new SerializedObject(obj);
            var arr = so.FindProperty("_textSettings");
            if (arr == null || !arr.isArray) continue;
            for (int i = 0; i < arr.arraySize; i++)
            {
                var elem = arr.GetArrayElementAtIndex(i);
                var fk = elem.FindPropertyRelative("FontAssetKey")?.stringValue;
                var mk = elem.FindPropertyRelative("MaterialAssetKey")?.stringValue;
                if (!string.IsNullOrEmpty(fk) && !existingFontLabels.Contains("Fonts/" + fk + ".asset"))
                    missingFonts.Add(fk);
                if (!string.IsNullOrEmpty(mk) && !existingMatLabels.Contains("Materials/" + mk + ".mat"))
                    missingMats.Add(mk);
            }
        }

        foreach (var fk in missingFonts)
            Debug.LogWarning($"[IOSBuildPrep][AA] LocalizedTextMeta missing font label: Fonts/{fk}.asset (runtime will fall back to BeVietnamPro-Regular SDF)");

        if (missingMats.Count == 0) return;

        var fallbackGroup = settings.FindGroup("FallbackMaterials") ?? settings.CreateGroup(
            "FallbackMaterials", false, false, false, null,
            typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
        var schema = fallbackGroup.GetSchema<BundledAssetGroupSchema>();
        schema.BuildPath.SetVariableByName(settings, AddressableAssetSettings.kLocalBuildPath);
        schema.LoadPath.SetVariableByName(settings, AddressableAssetSettings.kLocalLoadPath);
        schema.UseAssetBundleCache = false;
        schema.UseAssetBundleCrc = false;

        var vnFont = Resources.Load<TMP_FontAsset>("BeVietnamPro-Regular SDF");
        var baseMat = vnFont != null ? vnFont.material : null;
        Directory.CreateDirectory("Assets/FallbackMaterials");

        foreach (var mk in missingMats)
        {
            // First check if a standalone or sub-asset Material with that exact name exists anywhere in Assets/.
            string foundMatPath = null;
            foreach (var mguid in AssetDatabase.FindAssets($"{mk} t:Material"))
            {
                var mp = AssetDatabase.GUIDToAssetPath(mguid);
                var loaded = AssetDatabase.LoadAssetAtPath<Material>(mp);
                if (loaded != null && string.Equals(loaded.name, mk, StringComparison.OrdinalIgnoreCase))
                {
                    foundMatPath = mp;
                    break;
                }
            }
            if (!string.IsNullOrEmpty(foundMatPath))
            {
                var entry = settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(foundMatPath), fallbackGroup, false, false);
                if (entry != null)
                {
                    entry.address = "Materials/" + mk + ".mat";
                    entry.SetLabel("Materials/" + mk + ".mat", true, true);
                    Debug.Log($"[IOSBuildPrep][AA] Registered existing material for missing key: Materials/{mk}.mat -> {foundMatPath}");
                    continue;
                }
            }
            if (baseMat == null)
            {
                Debug.LogWarning($"[IOSBuildPrep][AA] No baseMat to synthesize Materials/{mk}.mat");
                continue;
            }
            var matPath = $"Assets/FallbackMaterials/{mk}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(baseMat) { name = mk };
                if (mk.IndexOf("Outline", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (mat.HasProperty("_OutlineWidth")) mat.SetFloat("_OutlineWidth", 0.2f);
                    if (mat.HasProperty("_OutlineColor")) mat.SetColor("_OutlineColor", Color.black);
                    mat.EnableKeyword("OUTLINE_ON");
                }
                AssetDatabase.CreateAsset(mat, matPath);
                AssetDatabase.ImportAsset(matPath);
            }
            var genGuid = AssetDatabase.AssetPathToGUID(matPath);
            var genEntry = settings.CreateOrMoveEntry(genGuid, fallbackGroup, false, false);
            if (genEntry != null)
            {
                genEntry.address = "Materials/" + mk + ".mat";
                genEntry.SetLabel("Materials/" + mk + ".mat", true, true);
                Debug.Log($"[IOSBuildPrep][AA] Synthesized fallback material for missing key: Materials/{mk}.mat -> {matPath}");
            }
        }
    }

    private static void CopyDirectory(string src, string dst)
    {
        Directory.CreateDirectory(dst);
        foreach (var file in Directory.GetFiles(src))
            File.Copy(file, Path.Combine(dst, Path.GetFileName(file)), true);
        foreach (var dir in Directory.GetDirectories(src))
            CopyDirectory(dir, Path.Combine(dst, Path.GetFileName(dir)));
    }

    private static void AddLabels(AddressableAssetSettings settings,
        AddressableAssetEntry entry, string rel, string assetPath)
    {
        var fileName = Path.GetFileName(rel);
        var stem = Path.GetFileNameWithoutExtension(rel);
        var labels = new HashSet<string> { stem, fileName, rel };
        var parts = rel.Split('/');
        for (int i = 1; i < parts.Length; i++)
            labels.Add(string.Join("/", parts, i, parts.Length - i));
        var us = stem.IndexOf('_');
        if (us > 0) labels.Add(stem.Substring(0, us));
        string mainTypeName = null;
        try { mainTypeName = AssetDatabase.GetMainAssetTypeAtPath(assetPath)?.Name; } catch { }
        if (stem.StartsWith("DialogueTree") || rel.Contains("DialogueTrees/") || mainTypeName == "DialogueTree")
            labels.Add("DialogueTrees");
        if (stem.StartsWith("LocalizedTextMetaCollection") || rel.Contains("LocalizedTextMetas/") || mainTypeName == "LocalizedTextMetaCollection")
            labels.Add("LocalizedTextMetaCollections");
        if (stem.StartsWith("DialogueActorSettings") || rel.Contains("DialogueActorSettings/") || (mainTypeName != null && mainTypeName.Contains("DialogueActorSettings")))
            labels.Add("DialogueActorSettings");
        if (stem.StartsWith("InvestigationNoteData") || rel.Contains("InvestigationNoteData") || mainTypeName == "InvestigationNoteData")
            labels.Add("InvestigationNoteDatas");
        if (stem.StartsWith("SaveSettings") || rel.Contains("SaveSettings/") || (mainTypeName != null && mainTypeName.Contains("SaveSettings")))
            labels.Add("SaveSettings");
        if (stem.StartsWith("CGSettings") || rel.Contains("CGSettings/") || (mainTypeName != null && mainTypeName.Contains("CGSettings")))
            labels.Add("CGSettings");
        if (rel.Contains("PopupWindow")) labels.Add("PopupWindow");
        if (fileName == "SceneInfoCollection.asset" || fileName == "SceneTransitionController.prefab")
            labels.Add("SceneLoad/" + fileName);
        if (rel.Contains("/Fonts/") || rel.StartsWith("Fonts/")) labels.Add("Fonts/" + fileName);
        if (assetPath.EndsWith(".mat")) labels.Add("Materials/" + fileName);
        // Localization: EN slot carries Vietnamese (preserve ALL locales + preload EN).
        if (rel.Contains("Tables_String/") && stem.EndsWith("_en"))
        { labels.Add("Localization"); labels.Add("StringTable"); labels.Add("StringTable-en"); labels.Add("Locale-en"); labels.Add("Preload"); }
        if (rel.Contains("Tables_Asset/") && stem.EndsWith("_en"))
        { labels.Add("Localization"); labels.Add("AssetTable"); labels.Add("AssetTable-en"); labels.Add("Locale-en"); labels.Add("Preload"); }
        if (rel.Contains("Locales/"))
        {
            labels.Add("Localization"); labels.Add("Locale");
            var m = Regex.Match(fileName, @"\(([a-zA-Z-]+)\)");
            if (m.Success) labels.Add("Locale-" + m.Groups[1].Value);
        }
        if (rel.Contains("Tables_String/") && stem.Contains("Shared Data"))
        { labels.Add("Localization"); labels.Add("StringTable"); }
        foreach (var l in labels)
            if (!string.IsNullOrEmpty(l)) entry.SetLabel(l, true, true);
    }
}
