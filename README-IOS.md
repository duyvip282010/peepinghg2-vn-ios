# PeepingHG2 iOS port — Stage A export

Source: PeepingHG2 v1.2.0 (Horny Doge), Unity 6000.2.7f2 Mono Windows build.
Exported 2026-12-28 with AssetRipper 2.1.0 (supports Unity 3.5–6000.6),
GroupByBundleName, Hybrid scripts (Assembly-CSharp + firstpass decompiled,
third-party as DLL in Assets/Plugins), Dummy shaders, PNG textures.
16009/16009 assets exported, 3 import warnings (1 unreadable MonoBehaviour).

Layout: Assets/AssetBundles/<bundle-hash>/ = bundled assets grouped by
original Addressables bundle (127 dirs); Assets/Main/Scenes = 7 scenes
(Logo is the only EditorBuildSettings scene; rest load via Addressables
"Scenes/<name>.unity"); Assets/StreamingAssets = FMOD banks only
(Windows Addressables `aa/` copy removed — rebuild for iOS; originals in
../game). AuxiliaryFiles/GameAssemblies = reference DLLs (not imported).

## Hard visual constraint (Ethan, 2026-12-28)
Razor sharp, no crash on iPhone 7 Plus. **Never downscale textures/sprites.**
- All 3237 PNG texture metas: maxTextureSize = native (297 textures >2048,
  max 12288 HDRI, several 8192 CG), iPhone override ASTC 4x4 (format 48),
  CompressedHQ, compressionQuality 100. Enforced on reimport by
  Assets/Editor/IOSImportGuard.cs.
- Mipmaps enabled for Default/Normal textures (465); sprite atlases (2772)
  keep original mipmap setting to avoid atlas bleeding.
- Native resolution rendering; no resolution scaling.

## Crash prevention (memory, not quality)
iPhone 7 Plus = A10, 3GB RAM. Single 8192 CG = ~64MB ASTC4x4+mips,
12288 HDRI ~100MB. Budget: keep resident textures < ~700MB.
- Addressables: release every handle (Addressables.Release / ReleaseInstance),
  unload scenes before loading next, no LoadAssetAsync without matching release.
- Async loading only (LoadSceneAsync/InstantiateAsync), never Resources.Load
  of large assets on main thread; preload next CG while current displays, then
  release previous.
- Pool dialogue portraits/Spine objects; Addressables.InstantiateAsync +
  ReleaseInstance instead of Instantiate/Destroy churn.
- FMOD: load Voice bank for active locale only (ja OR zh-TW), unload on switch.
- Resources.UnloadUnusedAssets + GC after scene transitions (loading screen).
- Managed stripping Disabled (NodeCanvas/VContainer/Localization reflection).

## iOS PlayerSettings (set)
bundle id local.peepinghg2.vn, min iOS 15.0, IL2CPP, ARM64
(platformArchitecture iPhone:1), landscape-only autorotate, Linear color,
InputSystem-only (activeInputHandler:1), allowUnsafeCode, 1920x1080 design.

## Packages needed (Stage B — do not just add: GUID remap required)
AssetRipper GUIDs for package scripts differ from real package GUIDs;
adding a package while its DLL sits in Assets/Plugins duplicates the
assembly, and removing the DLL breaks MonoBehaviour script links until
GUIDs are remapped by class name. Plan per package: add package, remap
GUIDs, delete DLL.
- com.unity.render-pipelines.universal (URP 17.2 for 6000.2) + NiloToon URP
  (original package; exported shaders are Dummy — materials keep properties)
- com.unity.addressables 2.7.3 (exact, from aa/settings.json) — rebuild
  groups from Assets/AssetBundles/<hash> dirs + catalog addresses
  (Scenes/<name>.unity, Assets/Main/...); 107 hash-named bundles =
  pack-separately, plus localization-*, scenes_generic, defaultlocalgroup,
  timelines bundles
- com.unity.localization (EN/JA/zh-CN/zh-TW/KO; VN tables patched into EN
  slot — see ../vn, Be Vietnam Pro TMP fallback required)
- com.unity.inputsystem 1.14.2 (exact from DLL; 21 game files use it)
- com.unity.cinemachine, com.unity.timeline, com.unity.ugui (TMP),
  com.unity.2d.animation/pixel-perfect/spriteshape/tilemap-extras,
  com.unity.splines, com.unity.animation.rigging, com.unity.burst,
  com.unity.collections, com.unity.mathematics, com.unity.visualscripting,
  com.unity.nuget.newtonsoft-json
- FMOD for Unity (iOS native libs; banks in StreamingAssets are
  cross-platform; FMODStudioSettings in Assets/Resources) + Resonance
- Spine-Unity runtime matching skeleton version (spine-unity.dll kept;
  shaders/materials from package)
- Keep as DLL: NodeCanvas+ParadoxNotion, DOTween Pro, AstarPathfinding,
  VContainer, UniTask, R3, Febucci TextAnimator, Coffee UIParticle, LWGUI,
  SRDebugger, GraphicMaterialOverride, BurstTriangulator, Clipper2,
  MackySoft SerializeReferenceExtensions, ToyoFarmingSims NodeCanvasMechanim
- Remove/stub for iOS: Steamworks.NET (2 game files), MCPForUnity,
  Unity.Recorder, Unity.MemoryProfiler, Timeline.Samples, spine examples,
  Febucci Demo

## Stage C+D (2026-12-28 evening)
Route decision: KEEP runtime DLLs in Assets/Plugins (31,058 MonoBehaviour
script refs resolve to DLL GUID+fileID; decompiled 2,008 .cs compile with
0 errors against them locally). Adding URP/Addressables/Localization/etc
packages would duplicate assemblies and require GUID remap of all refs —
not done. Only editor-side code is vendored: Addressables 2.7.3 +
ScriptableBuildPipeline 2.4.2 Editor sources in Assets/Editor/Vendored
(asmdefs trimmed of CCD refs). Packages/manifest.json stays modules-only.
- Steam/MCP/Recorder/MemoryProfiler/TimelineSamples/spine-examples/
  FebucciDemo removed; SteamManager/AchievementService stubbed no-op.
- FMOD 2.03.01 banks: Voice_zh-TW dropped (107MB), Voice_ja kept.
  iOS native libs are account-gated and unavailable -> silent managed
  stub FMODUnity.dll (source Tools/FMODStub, game compiles 0 errors
  against it). Restore sound by swapping real 2.03.x DLL + iOS .a libs.
- VN: 7,538/7,538 rows patched into EN string tables (7,201 + 337 added);
  BeVietnamPro-Regular.ttf in Assets/Main/Fonts, TMP fallback assigned
  pre-build by Assets/Editor/IOSBuildPrep.cs.
- Cheat: EnableInGameCheat=1, PPCheatMenuVN/PPCheatActionsVN in project
  (round MOD button, gallery unlock-all, horny/shame/time VN rows).
- Touch: IOSBootstrap round Pause/Close (Escape inject) + KeyMaking hold
  button (right-click alt), cursor off, unload-unused on scene load.
  Tap-to-move/hover: native EventSystem touch; PPPointerUtil touch-first.
- Shaders: 48 dummy bodies replaced with functional unlit vertex-color
  (Spine/URP Lit/NiloToon/UI) + TMP SDF approximation; 66 Hidden/* URP
  internal dummies kept (post-processing risk, may look flat/black spots).
- Addressables: IOSBuildPrep rebuilds groups from 127 AssetBundles dirs,
  heuristic addresses/labels + AssetReference original GUIDs as labels
  (86/96 mapped by name, assetreference_guid_map.json), localization
  labels Locale-en/StringTable-en/AssetTable-en, Scenes/<name>.unity.
- Repo: private namzoz282010-gif/peepinghg2-vn-ios. Git = code/small;
  AssetBundles+StreamingAssets (~2.8GB) = release assets-v1 split tar.
  Workflow Unity 6000.2.7f2 export + macOS unsigned IPA (Hospital pattern).
- BLOCKERS: UNITY_EMAIL/UNITY_PASSWORD secrets missing (only
  UNITY_LICENSE set from Ethan ulf; secret values cannot copy between
  repos — Ethan must add email/password like Hospital). FMOD iOS libs
  missing (silent stub). NiloToon/URP post shaders dummy.
