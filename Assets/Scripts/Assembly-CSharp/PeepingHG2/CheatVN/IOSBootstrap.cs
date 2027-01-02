// PeepingHG2 VN iOS — clean touch, audio diagnostics & memory bootstrap (v10).
// - Safe-area round Pause/Close (II) + KeyMaking Hold (KT) buttons.
// - Keeps BeVietnamPro-Regular SDF in TMP fallback table on newly loaded bundles.
// - Reactive low-memory cleanup (Application.lowMemory) prevents iPhone 7 Plus Jetsam kills.
// - Collapsible corner error pill (! N): keeps FIRST 4 unique root-cause errors + latest 2
//   so the original cause (e.g. FMOD init / Addressables) is NEVER overwritten by cascades.
//   Starts collapsed so gameplay/CGs stay completely clean; tap to view/copy/clear!
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            var go = new GameObject("IOSBootstrap");
            DontDestroyOnLoad(go);
            go.AddComponent<IOSBootstrap>();
            PPCheatMenuVN.EnsureInstance();
        }

        private readonly List<string> _firstErrors = new List<string>();
        private readonly List<string> _recentErrors = new List<string>();
        private readonly HashSet<string> _seenConds = new HashSet<string>();
        private int _totalErrorCount;
        private bool _logOpen;
        private bool _logDirty;

        private GameObject _badgeGo;
        private Text _badgeText;
        private GameObject _panelGo;
        private Text _errorText;

        private TMP_FontAsset _vnFont;
        private Font _uiFont;
        private Sprite _circleSprite;
        private RectTransform _canvasRt;
        private RectTransform _pauseRt;
        private RectTransform _checkRt;
        private RectTransform _badgeRt;
        private Keyboard _virtualKeyboard;
        private float _lastLowMemCleanup;

        private void Awake()
        {
            Application.logMessageReceived += OnLogMessage;
            Application.lowMemory += OnLowMemory;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.None;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Application.targetFrameRate = 60;

            _circleSprite = PPCheatMenuVN.CreateCircleSprite(128);
            _vnFont = Resources.Load<TMP_FontAsset>("BeVietnamPro-Regular SDF");
            _uiFont = Resources.Load<Font>("BeVietnamPro-Regular")
                ?? Font.CreateDynamicFontFromOSFont("Arial", 26);
            SceneManager.sceneLoaded += OnSceneLoaded;

            BuildUi();
            BuildErrorOverlay();
            EnsureVnFontFallbackOnce();
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= OnLogMessage;
            Application.lowMemory -= OnLowMemory;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnLogMessage(string cond, string stack, LogType type)
        {
            if (type != LogType.Exception && type != LogType.Error) return;
            _totalErrorCount++;
            string sceneName = "";
            try { sceneName = SceneManager.GetActiveScene().name; } catch { }
            string shortStack = string.Join("\n", (stack ?? "").Split('\n').Take(4));
            string entry = $"[{sceneName}] {cond}\n{shortStack}";

            if (_seenConds.Add(cond) && _firstErrors.Count < 4)
            {
                _firstErrors.Add(entry);
            }
            else
            {
                _recentErrors.Add(entry);
                if (_recentErrors.Count > 2) _recentErrors.RemoveAt(0);
            }
            _logDirty = true;
        }

        private void OnLowMemory()
        {
            if (Time.realtimeSinceStartup - _lastLowMemCleanup < 2f) return;
            _lastLowMemCleanup = Time.realtimeSinceStartup;
            Resources.UnloadUnusedAssets();
            System.GC.Collect();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Cursor.visible = false;
            PositionButtonsForSafeArea();
            StartCoroutine(PostSceneCleanupAndFontPass());
        }

        private IEnumerator PostSceneCleanupAndFontPass()
        {
            yield return null;
            yield return null;
            EnsureVnFontFallbackOnce();
            yield return Resources.UnloadUnusedAssets();
        }

        private void Update()
        {
            KeyMakingCheckPressed = _keyMakingHeld && !_prevHeld;
            KeyMakingCheckReleased = !_keyMakingHeld && _prevHeld;
            _prevHeld = _keyMakingHeld;
            if (Cursor.visible) Cursor.visible = false;

            if (_logDirty)
            {
                _logDirty = false;
                RefreshErrorUi();
            }
        }

        private void RefreshErrorUi()
        {
            bool hasErr = _totalErrorCount > 0;
            if (_badgeGo != null && _badgeGo.activeSelf != hasErr)
                _badgeGo.SetActive(hasErr);
            if (_badgeText != null)
                _badgeText.text = $"! {_totalErrorCount}";
            if (_errorText != null)
                _errorText.text = BuildCombinedLog();
        }

        private string BuildCombinedLog()
        {
            var sb = new StringBuilder();
            sb.Append($"[iOS v10] {SceneManager.GetActiveScene().name} | errors={_totalErrorCount}\n");
            for (int i = 0; i < _firstErrors.Count; i++)
            {
                sb.Append($"--- ROOT #{i + 1} ---\n");
                sb.Append(_firstErrors[i]).Append('\n');
            }
            for (int i = 0; i < _recentErrors.Count; i++)
            {
                sb.Append($"--- RECENT #{i + 1} ---\n");
                sb.Append(_recentErrors[i]).Append('\n');
            }
            return sb.ToString();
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
            if (_canvasRt == null) return;
            if (_pauseRt != null)
                _pauseRt.anchoredPosition = PPCheatMenuVN.ClampToCanvasSafeArea(
                    new Vector2(860f, 440f), _pauseRt.sizeDelta, _canvasRt);
            if (_checkRt != null)
                _checkRt.anchoredPosition = PPCheatMenuVN.ClampToCanvasSafeArea(
                    new Vector2(860f, -410f), _checkRt.sizeDelta, _canvasRt);
            if (_badgeRt != null)
                _badgeRt.anchoredPosition = PPCheatMenuVN.ClampToCanvasSafeArea(
                    new Vector2(-870f, 465f), _badgeRt.sizeDelta, _canvasRt);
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

        private void BuildErrorOverlay()
        {
            var canvas = new GameObject("IOS Debug Canvas").AddComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32002;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvas.gameObject.AddComponent<GraphicRaycaster>();

            // Collapsed corner badge (hidden unless errors occur).
            _badgeGo = new GameObject("ErrBadge");
            _badgeGo.transform.SetParent(canvas.transform, false);
            _badgeRt = _badgeGo.AddComponent<RectTransform>();
            _badgeRt.anchorMin = _badgeRt.anchorMax = new Vector2(0.5f, 0.5f);
            _badgeRt.pivot = new Vector2(0.5f, 0.5f);
            _badgeRt.sizeDelta = new Vector2(110f, 52f);
            var bImg = _badgeGo.AddComponent<Image>();
            bImg.color = new Color(0.75f, 0.18f, 0.15f, 0.85f);
            var bBtn = _badgeGo.AddComponent<Button>();
            bBtn.targetGraphic = bImg;
            bBtn.onClick.AddListener(() =>
            {
                _logOpen = !_logOpen;
                _panelGo.SetActive(_logOpen);
                if (_logOpen && _errorText != null) _errorText.text = BuildCombinedLog();
            });
            var btGo = new GameObject("Txt");
            btGo.transform.SetParent(_badgeGo.transform, false);
            var btRt = btGo.AddComponent<RectTransform>();
            btRt.anchorMin = Vector2.zero; btRt.anchorMax = Vector2.one;
            btRt.offsetMin = btRt.offsetMax = Vector2.zero;
            _badgeText = btGo.AddComponent<Text>();
            _badgeText.font = _uiFont;
            _badgeText.fontSize = 26;
            _badgeText.color = Color.white;
            _badgeText.alignment = TextAnchor.MiddleCenter;
            _badgeText.raycastTarget = false;
            _badgeGo.SetActive(false);

            // Expandable log panel (starts hidden!).
            _panelGo = new GameObject("ErrPanel");
            _panelGo.transform.SetParent(canvas.transform, false);
            var prt = _panelGo.AddComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.5f, 0.5f);
            prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(1580f, 820f);
            _panelGo.AddComponent<Image>().color = new Color(0.05f, 0.06f, 0.10f, 0.94f);

            MakePanelBtn(_panelGo.transform, "Copy", new Vector2(-220f, 360f), new Color(0.18f, 0.45f, 0.78f, 1f), () =>
            {
                GUIUtility.systemCopyBuffer = BuildCombinedLog();
            });
            MakePanelBtn(_panelGo.transform, "Clear", new Vector2(-20f, 360f), new Color(0.45f, 0.35f, 0.15f, 1f), () =>
            {
                _firstErrors.Clear(); _recentErrors.Clear(); _seenConds.Clear();
                _totalErrorCount = 0; _logOpen = false;
                _panelGo.SetActive(false); RefreshErrorUi();
            });
            MakePanelBtn(_panelGo.transform, "Close", new Vector2(180f, 360f), new Color(0.75f, 0.22f, 0.20f, 1f), () =>
            {
                _logOpen = false; _panelGo.SetActive(false);
            });

            var textGo = new GameObject("ErrorText");
            textGo.transform.SetParent(_panelGo.transform, false);
            var trt = textGo.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(28f, 24f);
            trt.offsetMax = new Vector2(-28f, -96f);
            _errorText = textGo.AddComponent<Text>();
            _errorText.fontSize = 21;
            _errorText.color = new Color(1f, 0.88f, 0.45f, 0.98f);
            _errorText.raycastTarget = false;
            _errorText.font = _uiFont;
            _errorText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _errorText.verticalOverflow = VerticalWrapMode.Truncate;
            _panelGo.SetActive(false);

            PositionButtonsForSafeArea();
        }

        private void MakePanelBtn(Transform parent, string label, Vector2 pos, Color bgCol, System.Action onClick)
        {
            var go = new GameObject("LogBtn_" + label);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(170f, 58f);
            var img = go.AddComponent<Image>();
            img.color = bgCol;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onClick?.Invoke());
            var tgo = new GameObject("Label");
            tgo.transform.SetParent(go.transform, false);
            var trt = tgo.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = trt.offsetMax = Vector2.zero;
            var txt = tgo.AddComponent<Text>();
            txt.text = label; txt.font = _uiFont; txt.fontSize = 26;
            txt.color = Color.white; txt.alignment = TextAnchor.MiddleCenter;
            txt.raycastTarget = false;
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
            public System.Action OnDown, OnUp;
            public void OnPointerDown(PointerEventData e) => OnDown?.Invoke();
            public void OnPointerUp(PointerEventData e) => OnUp?.Invoke();
            public void OnPointerExit(PointerEventData e) => OnUp?.Invoke();
        }
    }
}
