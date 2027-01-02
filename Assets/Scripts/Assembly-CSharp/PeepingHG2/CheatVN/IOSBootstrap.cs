// PeepingHG2 VN iOS — ultra-safe boot, touch, full scrollable crash-persistent logger & memory bootstrap (v12).
// Key v12 hardening (keeps 100% of v11 features & fixes):
// - PPCheatMenuVN.EnsureInstance() runs FIRST inside its own try/catch so MOD is never lost.
// - Per-step try/catch + lightweight boot breadcrumb (ios_v12_boot.txt) detects any launch abort.
// - Uses main-thread Application.logMessageReceived (matching v10, which booted cleanly).
// - Replaces Stopwatch with Time.realtimeSinceStartup (no System.Diagnostics startup risk on IL2CPP).
// - Builds ErrPanel (ScrollRect + RectMask2D + VerticalLayoutGroup + ContentSizeFitter) LAZILY on first badge tap!
// - NEVER invokes GetIOSAudioSessionDiag (native P/Invoke) or RuntimeManager.GetIosAudioDiag() automatically
//   during boot or periodic disk saves; runs them ONLY when the user explicitly taps "Audio Diag" or "Copy ALL".
// - Reads previous ios_v12_last.log, ios_v11_last.log, or incomplete ios_v12_boot.txt into PREV!
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PeepingHG2.CheatVN
{
    public class IOSBootstrap : MonoBehaviour
    {
        public static bool KeyMakingCheckPressed { get; private set; }
        public static bool KeyMakingCheckReleased { get; private set; }
        private static bool _keyMakingHeld;
        private static bool _prevHeld;

        public static Vector2 PointerPosition => PPPointerUtil.GetPointerScreenPosition();

        private static string BootCrumbPath => Path.Combine(Application.persistentDataPath, "ios_v14_boot.txt");

        private static void WriteCrumb(string step)
        {
            try { File.AppendAllText(BootCrumbPath, step + "\n", Encoding.UTF8); }
            catch { }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            try
            {
                if (File.Exists(BootCrumbPath))
                {
                    string prev = File.ReadAllText(BootCrumbPath, Encoding.UTF8);
                    if (!string.IsNullOrEmpty(prev) && !prev.Contains("6_frame1"))
                    {
                        _incompletePrevBoot = prev;
                    }
                }
                File.WriteAllText(BootCrumbPath, "0_init\n", Encoding.UTF8);
            }
            catch { }

            try
            {
                PPCheatMenuVN.EnsureInstance();
                WriteCrumb("1_cheat_ok");
            }
            catch (Exception e)
            {
                WriteCrumb("1_cheat_err:" + e.Message);
            }

            try
            {
                var go = new GameObject("IOSBootstrap");
                DontDestroyOnLoad(go);
                go.AddComponent<IOSBootstrap>();
            }
            catch (Exception e)
            {
                WriteCrumb("1_boot_go_err:" + e.Message);
            }
        }

        private static string _incompletePrevBoot = "";

        private sealed class LogEntry
        {
            public string Key;
            public string TimeStr;
            public string Scene;
            public string Header;
            public string Body;
            public int Count;
            public Text RowText;
        }

        private const int MaxUniqueEntries = 250;
        private const int MaxDiagLines = 60;
        private const string LogFileName = "ios_v14_last.log";
        private const string LegacyV11LogFileName = "ios_v13_last.log";

        private readonly List<LogEntry> _entries = new List<LogEntry>();
        private readonly Dictionary<string, LogEntry> _byKey = new Dictionary<string, LogEntry>(StringComparer.Ordinal);
        private readonly List<string> _diagLines = new List<string>();
        private readonly List<LogEntry> _pendingNewRows = new List<LogEntry>();
        private readonly List<LogEntry> _pendingUpdateRows = new List<LogEntry>();

        private string _prevCrashLog = "";
        private string _lastAudioDiag = "(tap 'Audio Diag' or 'Copy ALL' to query live FMOD + AVAudioSession)";
        private bool _showingPrevCrash;
        private int _totalErrorCount;
        private bool _logOpen;
        private bool _panelBuilt;
        private bool _dirtyUi;
        private bool _dirtyDisk;
        private bool _firstFrameMarked;
        private float _lastDiskSave;
        private string _logFilePath;

        private Canvas _debugCanvas;
        private GameObject _badgeGo;
        private Text _badgeText;
        private GameObject _panelGo;
        private Text _summaryText;
        private Text _copyBtnText;
        private RectTransform _contentRt;
        private ScrollRect _scrollRect;
        private GameObject _prevBannerGo;
        private Text _prevBannerText;

        private TMP_FontAsset _vnFont;
        private Font _uiFont;
        private Sprite _circleSprite;
        private RectTransform _canvasRt;
        private RectTransform _pauseRt;
        private RectTransform _checkRt;
        private RectTransform _badgeRt;
        private Keyboard _virtualKeyboard;
        private float _lastLowMemCleanup;
        private float _copyFlashUntil;

        private void Awake()
        {
            try { _logFilePath = Path.Combine(Application.persistentDataPath, LogFileName); } catch { }
            LoadPreviousCrashLog();

            try
            {
                Application.logMessageReceived += OnLogMessage;
                Application.lowMemory += OnLowMemory;
            }
            catch { }

            try
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.None;
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
                Application.targetFrameRate = 60;
            }
            catch { }

            try { _circleSprite = PPCheatMenuVN.CreateCircleSprite(128); } catch { }
            try { _vnFont = Resources.Load<TMP_FontAsset>("BeVietnamPro-Regular SDF"); } catch { }
            try
            {
                _uiFont = Resources.Load<Font>("BeVietnamPro-Regular")
                    ?? Font.CreateDynamicFontFromOSFont("Arial", 24);
            }
            catch { }

            try { SceneManager.sceneLoaded += OnSceneLoaded; } catch { }

            try { BuildUi(); WriteCrumb("2_ui_ok"); }
            catch (Exception e) { WriteCrumb("2_ui_err:" + e.Message); }

            try { BuildBadgeOnly(); WriteCrumb("3_badge_ok"); }
            catch (Exception e) { WriteCrumb("3_badge_err:" + e.Message); }

            try { EnsureVnFontFallbackOnce(); WriteCrumb("4_font_ok"); }
            catch (Exception e) { WriteCrumb("4_font_err:" + e.Message); }

            RefreshBadge();
            WriteCrumb("5_awake_done");
        }

        private void Start()
        {
            try
            {
                AddDiag($"[BOOT] iOS v14 | {SystemInfo.deviceModel} | OS={SystemInfo.operatingSystem} | RAM={SystemInfo.systemMemorySize}MB | GPU={SystemInfo.graphicsDeviceName}");
            }
            catch { }
        }

        private void OnDestroy()
        {
            try { Application.logMessageReceived -= OnLogMessage; } catch { }
            try { Application.lowMemory -= OnLowMemory; } catch { }
            try { SceneManager.sceneLoaded -= OnSceneLoaded; } catch { }
            SaveLogToDiskNow();
        }

        private void LoadPreviousCrashLog()
        {
            try
            {
                var sb = new StringBuilder();
                if (!string.IsNullOrEmpty(_incompletePrevBoot))
                {
                    sb.Append("=== INCOMPLETE PREVIOUS BOOT BREADCRUMBS ===\n");
                    sb.Append(_incompletePrevBoot).Append('\n');
                }
                if (!string.IsNullOrEmpty(_logFilePath) && File.Exists(_logFilePath))
                {
                    string raw = File.ReadAllText(_logFilePath, Encoding.UTF8);
                    if (!string.IsNullOrWhiteSpace(raw) && raw.Length > 20)
                    {
                        sb.Append(raw.Length > 50000 ? raw.Substring(0, 50000) + "\n...[truncated prev]" : raw);
                    }
                }
                else
                {
                    string v11Path = Path.Combine(Application.persistentDataPath, LegacyV11LogFileName);
                    if (File.Exists(v11Path))
                    {
                        string raw11 = File.ReadAllText(v11Path, Encoding.UTF8);
                        if (!string.IsNullOrWhiteSpace(raw11) && raw11.Length > 20)
                        {
                            sb.Append("=== FROM v11 LOG ===\n");
                            sb.Append(raw11.Length > 50000 ? raw11.Substring(0, 50000) + "\n...[truncated]" : raw11);
                        }
                    }
                }
                if (sb.Length > 0) _prevCrashLog = sb.ToString();
            }
            catch { }
        }

        private static string FormatElapsed()
        {
            int sec = Mathf.Max(0, (int)Time.realtimeSinceStartup);
            return $"{sec / 60:00}:{sec % 60:00}";
        }

        private void AddDiag(string line)
        {
            try
            {
                if (_diagLines.Count >= MaxDiagLines) _diagLines.RemoveAt(0);
                _diagLines.Add($"[{FormatElapsed()}] {line}");
                _dirtyDisk = true;
            }
            catch { }
        }

        private void OnLogMessage(string cond, string stack, LogType type)
        {
            try
            {
                if (cond == null) cond = "";
                if (type == LogType.Log || type == LogType.Warning)
                {
                    if (cond.Contains("[FMOD-IOS]") || cond.Contains("[LocalizationService]")
                        || cond.Contains("[AssetService]") || cond.Contains("[PPSpinePrefabLoader]")
                        || cond.Contains("[DialogueTreeProvider_NodeCanvas]") || cond.Contains("[PPOpeningCinematic")
                        || cond.Contains("[SCENE-FLOW]")
                        || cond.Contains("[PPGalleryApplication]") || cond.Contains("[CheatVN]"))
                    {
                        AddDiag(cond.Length > 220 ? cond.Substring(0, 220) + "..." : cond);
                        SaveLogToDiskNow();
                    }
                    return;
                }

                if (type != LogType.Exception && type != LogType.Error && type != LogType.Assert) return;

                string firstLine = cond;
                int nl = firstLine.IndexOf('\n');
                if (nl >= 0) firstLine = firstLine.Substring(0, nl);
                if (firstLine.Length > 180) firstLine = firstLine.Substring(0, 180);

                string shortStack = "";
                if (!string.IsNullOrEmpty(stack))
                {
                    var lines = stack.Split('\n');
                    int take = Math.Min(lines.Length, 8);
                    shortStack = string.Join("\n", lines, 0, take);
                }

                _totalErrorCount++;
                string key = type + "|" + firstLine;
                if (_byKey.TryGetValue(key, out var existing))
                {
                    existing.Count++;
                    if (!_pendingUpdateRows.Contains(existing)) _pendingUpdateRows.Add(existing);
                }
                else if (_entries.Count < MaxUniqueEntries)
                {
                    string sceneName = "";
                    try { sceneName = SceneManager.GetActiveScene().name; } catch { }
                    var e = new LogEntry
                    {
                        Key = key,
                        TimeStr = FormatElapsed(),
                        Scene = sceneName,
                        Header = type == LogType.Exception ? "EXC" : (type == LogType.Assert ? "ASR" : "ERR"),
                        Body = cond + (string.IsNullOrEmpty(shortStack) ? "" : "\n" + shortStack),
                        Count = 1
                    };
                    _byKey[key] = e;
                    _entries.Add(e);
                    _pendingNewRows.Add(e);
                    // Flush IMMEDIATELY on each brand-new unique error (never on duplicate spam) so hard kills keep it.
                    if (Time.realtimeSinceStartup - _lastDiskSave >= 0.2f || _entries.Count <= 12)
                    {
                        _lastDiskSave = Time.realtimeSinceStartup;
                        SaveLogToDiskNow();
                    }
                }
                _dirtyUi = true;
                _dirtyDisk = true;
            }
            catch { }
        }

        private void OnLowMemory()
        {
            try
            {
                AddDiag("[MEM] Application.lowMemory -> UnloadUnusedAssets + GC");
                if (Time.realtimeSinceStartup - _lastLowMemCleanup < 2f) return;
                _lastLowMemCleanup = Time.realtimeSinceStartup;
                Resources.UnloadUnusedAssets();
                GC.Collect();
            }
            catch { }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            try
            {
                AddDiag($"[SCENE] Loaded '{scene.name}' mode={mode}");
                WriteCrumb($"scene_{scene.name}");
                SaveLogToDiskNow();
                Cursor.visible = false;
                PositionButtonsForSafeArea();
                StartCoroutine(PostScenePass(mode == LoadSceneMode.Single));
            }
            catch { }
        }

        private IEnumerator PostScenePass(bool isSingleScene)
        {
            yield return null;
            yield return null;
            try { EnsureVnFontFallbackOnce(); } catch { }
            // Single-scene settle cleanup (never on additive loads during New Game!).
            if (isSingleScene)
            {
                yield return new WaitForSeconds(2.5f);
                yield return Resources.UnloadUnusedAssets();
            }
        }

        private void Update()
        {
            if (!_firstFrameMarked)
            {
                _firstFrameMarked = true;
                WriteCrumb("6_frame1");
            }

            KeyMakingCheckPressed = _keyMakingHeld && !_prevHeld;
            KeyMakingCheckReleased = !_keyMakingHeld && _prevHeld;
            _prevHeld = _keyMakingHeld;
            if (Cursor.visible) Cursor.visible = false;

            if (_copyFlashUntil > 0f && Time.realtimeSinceStartup >= _copyFlashUntil)
            {
                _copyFlashUntil = 0f;
                if (_copyBtnText != null) _copyBtnText.text = "Copy ALL";
            }

            if (_dirtyUi)
            {
                _dirtyUi = false;
                RefreshBadge();
                if (_logOpen && _panelBuilt) FlushPendingRows();
            }

            if (_dirtyDisk && Time.realtimeSinceStartup - _lastDiskSave >= 1.0f)
            {
                _dirtyDisk = false;
                _lastDiskSave = Time.realtimeSinceStartup;
                SaveLogToDiskNow();
            }
        }

        private void FlushPendingRows()
        {
            try
            {
                if (_contentRt == null) return;
                // First time panel opens, make sure any entries created before panel build have rows.
                for (int i = 0; i < _entries.Count; i++)
                {
                    var e = _entries[i];
                    if (e.RowText == null) e.RowText = CreateLogRow(e);
                }
                _pendingNewRows.Clear();

                for (int i = 0; i < _pendingUpdateRows.Count; i++)
                {
                    var e = _pendingUpdateRows[i];
                    if (e.RowText != null) e.RowText.text = FormatRowText(e);
                }
                _pendingUpdateRows.Clear();
                UpdateSummaryHeader();
            }
            catch { }
        }

        private void RefreshBadge()
        {
            try
            {
                bool hasPrev = !string.IsNullOrEmpty(_prevCrashLog);
                bool show = _totalErrorCount > 0 || hasPrev;
                if (_badgeGo != null && _badgeGo.activeSelf != show)
                    _badgeGo.SetActive(show);
                if (_badgeText != null)
                {
                    if (_totalErrorCount > 0)
                        _badgeText.text = hasPrev ? $"! {_totalErrorCount}+P" : $"! {_totalErrorCount}";
                    else
                        _badgeText.text = "PREV!";
                }
            }
            catch { }
        }

        private void UpdateSummaryHeader()
        {
            if (_summaryText == null) return;
            string sc = "";
            try { sc = SceneManager.GetActiveScene().name; } catch { }
            _summaryText.text = _showingPrevCrash
                ? $"[PREV SESSION LOG] Scene={sc} | tap 'Prev/Now' to return"
                : $"[iOS v14] Scene={sc} | total={_totalErrorCount} | unique={_entries.Count}/{MaxUniqueEntries} | kéo xuống xem hết";
        }

        private static string FormatRowText(LogEntry e)
        {
            string cnt = e.Count > 1 ? $" [x{e.Count}]" : "";
            return $"[{e.TimeStr}][{e.Scene}][{e.Header}]{cnt} {e.Body}";
        }

        private Text CreateLogRow(LogEntry e)
        {
            var go = new GameObject("Row_" + _contentRt.childCount);
            go.transform.SetParent(_contentRt, false);
            var txt = go.AddComponent<Text>();
            txt.font = _uiFont;
            txt.fontSize = 20;
            txt.color = e.Header == "EXC"
                ? new Color(1f, 0.55f, 0.45f, 1f)
                : new Color(1f, 0.88f, 0.48f, 1f);
            txt.alignment = TextAnchor.UpperLeft;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.raycastTarget = false;
            txt.text = FormatRowText(e);
            var csf = go.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return txt;
        }

        private string BuildFullReport(bool includeLiveAudio)
        {
            if (_showingPrevCrash && !string.IsNullOrEmpty(_prevCrashLog))
                return _prevCrashLog;

            if (includeLiveAudio)
            {
                _lastAudioDiag = QueryLiveAudioDiag();
            }

            var sb = new StringBuilder(4096);
            string sc = "";
            try { sc = SceneManager.GetActiveScene().name; } catch { }
            sb.Append("=== PeepingHG2 VN iOS v14 LOG ===\n");
            sb.Append($"Scene={sc} | Time={FormatElapsed()} | TotalErrors={_totalErrorCount} | UniqueErrors={_entries.Count}\n");
            sb.Append("=== AUDIO STATUS ===\n");
            sb.Append(_lastAudioDiag).Append('\n');
            sb.Append("=== DIAGNOSTICS ===\n");
            for (int i = 0; i < _diagLines.Count; i++)
                sb.Append(_diagLines[i]).Append('\n');
            sb.Append("=== ERRORS ===\n");
            for (int i = 0; i < _entries.Count; i++)
            {
                var e = _entries[i];
                sb.Append($"--- #{i + 1} ---\n");
                sb.Append(FormatRowText(e)).Append('\n');
            }
            return sb.ToString();
        }

#if UNITY_IOS && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void GetIOSAudioSessionDiag(StringBuilder buf, int bufSize);
#endif

        private static string QueryLiveAudioDiag()
        {
            string fmod = "";
            string av = "";
            try { fmod = FMODUnity.RuntimeManager.GetIosAudioDiag(); }
            catch (Exception e) { fmod = "fmodErr=" + e.Message; }
#if UNITY_IOS && !UNITY_EDITOR
            try
            {
                var buf = new StringBuilder(512);
                GetIOSAudioSessionDiag(buf, buf.Capacity);
                av = buf.ToString();
            }
            catch (Exception e) { av = "avErr=" + e.Message; }
#else
            av = "editor";
#endif
            return $"FMOD: {fmod}\nAVAudioSession: {av}";
        }

        private void SaveLogToDiskNow()
        {
            try
            {
                if (string.IsNullOrEmpty(_logFilePath)) return;
                if (_totalErrorCount == 0 && _diagLines.Count == 0) return;
                // Atomic pure managed write (.tmp -> Move) so a hard crash never truncates the log mid-line!
                string txt = BuildFullReport(false);
                if (!string.IsNullOrEmpty(txt))
                {
                    string tmp = _logFilePath + ".tmp";
                    File.WriteAllText(tmp, txt, Encoding.UTF8);
                    if (File.Exists(_logFilePath)) File.Delete(_logFilePath);
                    File.Move(tmp, _logFilePath);
                }
            }
            catch { }
        }

        private Keyboard GetOrCreateKeyboard()
        {
            if (Keyboard.current != null) return Keyboard.current;
            if (_virtualKeyboard == null || !_virtualKeyboard.added)
                _virtualKeyboard = InputSystem.AddDevice<Keyboard>("IOSVirtualKeyboard");
            return _virtualKeyboard;
        }

        private IEnumerator InjectEscape()
        {
            var kb = GetOrCreateKeyboard();
            if (kb == null) yield break;
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.Escape));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(kb, new KeyboardState());
        }

        private void BuildUi()
        {
            var canvas = new GameObject("IOS Touch Canvas").AddComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 31999;
            _canvasRt = canvas.GetComponent<RectTransform>();
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvas.gameObject.AddComponent<GraphicRaycaster>();

            var pause = MakeRound(canvas.transform, "II", out _pauseRt);
            pause.onClick.AddListener(() => StartCoroutine(InjectEscape()));

            var check = MakeRound(canvas.transform, "KT", out _checkRt);
            var trigger = check.gameObject.AddComponent<HoldTrigger>();
            trigger.OnDown = () => _keyMakingHeld = true;
            trigger.OnUp = () => _keyMakingHeld = false;

            PositionButtonsForSafeArea();
        }

        private void PositionButtonsForSafeArea()
        {
            try
            {
                if (_canvasRt == null) return;
                if (_pauseRt != null)
                    _pauseRt.anchoredPosition = PPCheatMenuVN.ClampToCanvasSafeArea(
                        new Vector2(860f, 440f), _pauseRt.sizeDelta, _canvasRt);
                if (_checkRt != null)
                    _checkRt.anchoredPosition = PPCheatMenuVN.ClampToCanvasSafeArea(
                        new Vector2(860f, -410f), _checkRt.sizeDelta, _canvasRt);
                if (_badgeRt != null)
                    _badgeRt.anchoredPosition = PPCheatMenuVN.ClampToCanvasSafeArea(
                        new Vector2(-855f, 465f), _badgeRt.sizeDelta, _canvasRt);
            }
            catch { }
        }

        private Button MakeRound(Transform parent, string label, out RectTransform rt)
        {
            var go = new GameObject("TouchBtn_" + label);
            go.transform.SetParent(parent, false);
            rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(108f, 108f);
            var img = go.AddComponent<Image>();
            img.sprite = _circleSprite;
            img.color = new Color(0.10f, 0.12f, 0.18f, 0.62f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            var textGo = new GameObject("Label");
            textGo.transform.SetParent(go.transform, false);
            var trt = textGo.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = trt.offsetMax = Vector2.zero;
            var txt = textGo.AddComponent<Text>();
            txt.text = label;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.fontSize = 36;
            txt.color = Color.white;
            txt.raycastTarget = false;
            txt.font = _uiFont;
            return btn;
        }

        private void BuildBadgeOnly()
        {
            _debugCanvas = new GameObject("IOS Debug Canvas").AddComponent<Canvas>();
            _debugCanvas.transform.SetParent(transform, false);
            _debugCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _debugCanvas.sortingOrder = 32002;
            var scaler = _debugCanvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            _debugCanvas.gameObject.AddComponent<GraphicRaycaster>();

            // Collapsed corner badge (hidden unless errors or a previous crash log exist).
            _badgeGo = new GameObject("ErrBadge");
            _badgeGo.transform.SetParent(_debugCanvas.transform, false);
            _badgeRt = _badgeGo.AddComponent<RectTransform>();
            _badgeRt.anchorMin = _badgeRt.anchorMax = new Vector2(0.5f, 0.5f);
            _badgeRt.pivot = new Vector2(0.5f, 0.5f);
            _badgeRt.sizeDelta = new Vector2(148f, 56f);
            var bImg = _badgeGo.AddComponent<Image>();
            bImg.color = new Color(0.78f, 0.16f, 0.14f, 0.90f);
            var bBtn = _badgeGo.AddComponent<Button>();
            bBtn.targetGraphic = bImg;
            bBtn.onClick.AddListener(OnToggleLogPanel);
            var btGo = new GameObject("Txt");
            btGo.transform.SetParent(_badgeGo.transform, false);
            var btRt = btGo.AddComponent<RectTransform>();
            btRt.anchorMin = Vector2.zero; btRt.anchorMax = Vector2.one;
            btRt.offsetMin = btRt.offsetMax = Vector2.zero;
            _badgeText = btGo.AddComponent<Text>();
            _badgeText.font = _uiFont;
            _badgeText.fontSize = 24;
            _badgeText.color = Color.white;
            _badgeText.alignment = TextAnchor.MiddleCenter;
            _badgeText.raycastTarget = false;
            _badgeGo.SetActive(false);

            PositionButtonsForSafeArea();
        }

        private void OnToggleLogPanel()
        {
            try
            {
                if (!_panelBuilt) EnsureLogPanelBuilt();
                _logOpen = !_logOpen;
                if (_panelGo != null) _panelGo.SetActive(_logOpen);
                if (_logOpen)
                {
                    if (_totalErrorCount == 0 && !string.IsNullOrEmpty(_prevCrashLog))
                    {
                        _showingPrevCrash = true;
                        TogglePrevView();
                    }
                    else
                    {
                        FlushPendingRows();
                        UpdateSummaryHeader();
                    }
                }
            }
            catch { }
        }

        private void EnsureLogPanelBuilt()
        {
            if (_panelBuilt || _debugCanvas == null) return;
            _panelBuilt = true;

            _panelGo = new GameObject("ErrPanel");
            _panelGo.transform.SetParent(_debugCanvas.transform, false);
            var prt = _panelGo.AddComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.5f, 0.5f);
            prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(1740f, 940f);
            _panelGo.AddComponent<Image>().color = new Color(0.04f, 0.05f, 0.09f, 0.96f);

            // Header bar.
            var sumGo = new GameObject("Summary");
            sumGo.transform.SetParent(_panelGo.transform, false);
            var srt = sumGo.AddComponent<RectTransform>();
            srt.anchorMin = new Vector2(0f, 1f); srt.anchorMax = new Vector2(1f, 1f);
            srt.pivot = new Vector2(0f, 1f);
            srt.offsetMin = new Vector2(28f, -66f); srt.offsetMax = new Vector2(-28f, -12f);
            _summaryText = sumGo.AddComponent<Text>();
            _summaryText.font = _uiFont; _summaryText.fontSize = 24;
            _summaryText.color = new Color(1f, 0.85f, 0.35f, 1f);
            _summaryText.alignment = TextAnchor.MiddleLeft;
            _summaryText.raycastTarget = false;

            // Toolbar buttons (including explicit Audio Diag!).
            _copyBtnText = MakePanelBtn(_panelGo.transform, "Copy ALL", new Vector2(-695f, 385f), 210f, new Color(0.14f, 0.48f, 0.86f, 1f), () =>
            {
                string full = BuildFullReport(true);
                GUIUtility.systemCopyBuffer = full;
                if (_copyBtnText != null) _copyBtnText.text = $"Copied ({full.Length}ch)";
                _copyFlashUntil = Time.realtimeSinceStartup + 2.0f;
            });
            MakePanelBtn(_panelGo.transform, "Audio Diag", new Vector2(-465f, 385f), 210f, new Color(0.12f, 0.58f, 0.46f, 1f), () =>
            {
                _lastAudioDiag = QueryLiveAudioDiag();
                AddDiag("[AUDIO] " + _lastAudioDiag.Replace("\n", " | "));
                _showingPrevCrash = true;
                TogglePrevViewWithText("=== LIVE AUDIO DIAGNOSTIC ===\n" + _lastAudioDiag + "\n\n=== DIAGNOSTICS ===\n" + string.Join("\n", _diagLines));
            });
            MakePanelBtn(_panelGo.transform, "Prev/Now", new Vector2(-235f, 385f), 200f, new Color(0.45f, 0.28f, 0.65f, 1f), () =>
            {
                _showingPrevCrash = !_showingPrevCrash;
                TogglePrevView();
            });
            MakePanelBtn(_panelGo.transform, "Clear ALL", new Vector2(-15f, 385f), 195f, new Color(0.55f, 0.36f, 0.12f, 1f), () =>
            {
                _entries.Clear(); _byKey.Clear(); _pendingNewRows.Clear(); _pendingUpdateRows.Clear();
                _totalErrorCount = 0;
                _prevCrashLog = ""; _showingPrevCrash = false;
                try { if (!string.IsNullOrEmpty(_logFilePath) && File.Exists(_logFilePath)) File.Delete(_logFilePath); } catch { }
                for (int i = _contentRt.childCount - 1; i >= 0; i--)
                    Destroy(_contentRt.GetChild(i).gameObject);
                TogglePrevView();
                RefreshBadge();
            });
            MakePanelBtn(_panelGo.transform, "Top", new Vector2(180f, 385f), 130f, new Color(0.22f, 0.28f, 0.38f, 1f), () =>
            {
                if (_scrollRect != null) _scrollRect.verticalNormalizedPosition = 1f;
            });
            MakePanelBtn(_panelGo.transform, "Bottom", new Vector2(335f, 385f), 145f, new Color(0.22f, 0.28f, 0.38f, 1f), () =>
            {
                if (_scrollRect != null) _scrollRect.verticalNormalizedPosition = 0f;
            });
            MakePanelBtn(_panelGo.transform, "Close", new Vector2(600f, 385f), 175f, new Color(0.76f, 0.20f, 0.18f, 1f), () =>
            {
                _logOpen = false; _panelGo.SetActive(false);
            });

            // ScrollRect + RectMask2D for 250+ error rows with smooth touch scrolling.
            var scrollGo = new GameObject("LogScroll");
            scrollGo.transform.SetParent(_panelGo.transform, false);
            var scRt = scrollGo.AddComponent<RectTransform>();
            scRt.anchorMin = Vector2.zero; scRt.anchorMax = Vector2.one;
            scRt.offsetMin = new Vector2(24f, 20f);
            scRt.offsetMax = new Vector2(-24f, -124f);
            _scrollRect = scrollGo.AddComponent<ScrollRect>();
            _scrollRect.horizontal = false;
            _scrollRect.vertical = true;
            _scrollRect.movementType = ScrollRect.MovementType.Elastic;
            _scrollRect.elasticity = 0.08f;
            _scrollRect.inertia = true;
            _scrollRect.decelerationRate = 0.12f;
            _scrollRect.scrollSensitivity = 36f;

            var vpGo = new GameObject("Viewport");
            vpGo.transform.SetParent(scrollGo.transform, false);
            var vpRt = vpGo.AddComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero; vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = vpRt.offsetMax = Vector2.zero;
            vpGo.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.01f);
            vpGo.AddComponent<RectMask2D>();

            var contentGo = new GameObject("Content");
            contentGo.transform.SetParent(vpGo.transform, false);
            _contentRt = contentGo.AddComponent<RectTransform>();
            _contentRt.anchorMin = new Vector2(0f, 1f); _contentRt.anchorMax = new Vector2(1f, 1f);
            _contentRt.pivot = new Vector2(0.5f, 1f);
            _contentRt.offsetMin = _contentRt.offsetMax = Vector2.zero;
            var vlg = contentGo.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.padding = new RectOffset(8, 8, 8, 24);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            contentGo.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            _scrollRect.viewport = vpRt;
            _scrollRect.content = _contentRt;

            _prevBannerGo = new GameObject("PrevCrashView");
            _prevBannerGo.transform.SetParent(vpGo.transform, false);
            var pbRt = _prevBannerGo.AddComponent<RectTransform>();
            pbRt.anchorMin = Vector2.zero; pbRt.anchorMax = Vector2.one;
            pbRt.offsetMin = new Vector2(8f, 8f); pbRt.offsetMax = new Vector2(-8f, -8f);
            _prevBannerText = _prevBannerGo.AddComponent<Text>();
            _prevBannerText.font = _uiFont; _prevBannerText.fontSize = 19;
            _prevBannerText.color = new Color(0.75f, 0.92f, 1f, 1f);
            _prevBannerText.alignment = TextAnchor.UpperLeft;
            _prevBannerText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _prevBannerText.verticalOverflow = VerticalWrapMode.Overflow;
            _prevBannerText.raycastTarget = false;
            _prevBannerGo.SetActive(false);

            _panelGo.SetActive(false);
        }

        private void TogglePrevView()
        {
            string pv = string.IsNullOrEmpty(_prevCrashLog) ? "(Không có log phiên trước)" : _prevCrashLog;
            TogglePrevViewWithText(pv);
        }

        private void TogglePrevViewWithText(string pv)
        {
            if (_prevBannerGo != null)
            {
                _prevBannerGo.SetActive(_showingPrevCrash);
                if (_showingPrevCrash && _prevBannerText != null)
                {
                    _prevBannerText.text = pv.Length > 12000 ? pv.Substring(0, 12000) + "\n...[bấm Copy ALL để lấy FULL]" : pv;
                }
            }
            if (_contentRt != null) _contentRt.gameObject.SetActive(!_showingPrevCrash);
            UpdateSummaryHeader();
        }

        private Text MakePanelBtn(Transform parent, string label, Vector2 pos, float w, Color bgCol, Action onClick)
        {
            var go = new GameObject("LogBtn_" + label);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(w, 58f);
            var img = go.AddComponent<Image>();
            img.color = bgCol;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => { try { onClick?.Invoke(); } catch { } });
            var tgo = new GameObject("Label");
            tgo.transform.SetParent(go.transform, false);
            var trt = tgo.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = trt.offsetMax = Vector2.zero;
            var txt = tgo.AddComponent<Text>();
            txt.text = label; txt.font = _uiFont; txt.fontSize = 23;
            txt.color = Color.white; txt.alignment = TextAnchor.MiddleCenter;
            txt.raycastTarget = false;
            return txt;
        }

        private void EnsureVnFontFallbackOnce()
        {
            if (_vnFont == null)
                _vnFont = Resources.Load<TMP_FontAsset>("BeVietnamPro-Regular SDF");
            if (_vnFont == null) return;

            try
            {
                if (TMP_Settings.instance != null)
                {
                    var fb = TMP_Settings.fallbackFontAssets;
                    if (fb != null && !fb.Contains(_vnFont)) fb.Insert(0, _vnFont);
                }
            }
            catch { }

            foreach (var fa in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
            {
                if (fa == null || fa == _vnFont) continue;
                fa.fallbackFontAssetTable ??= new List<TMP_FontAsset>();
                if (!fa.fallbackFontAssetTable.Contains(_vnFont))
                    fa.fallbackFontAssetTable.Insert(0, _vnFont);
            }
        }

        private class HoldTrigger : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
        {
            public Action OnDown, OnUp;
            public void OnPointerDown(PointerEventData e) => OnDown?.Invoke();
            public void OnPointerUp(PointerEventData e) => OnUp?.Invoke();
            public void OnPointerExit(PointerEventData e) => OnUp?.Invoke();
        }
    }
}
