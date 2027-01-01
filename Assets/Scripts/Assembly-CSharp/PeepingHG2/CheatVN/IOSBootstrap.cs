// PeepingHG2 VN iOS — clean touch & memory bootstrap for iPhone 7 Plus and up.
// - NO MakeTmpStyle/Activator.CreateInstance crash (TMP Settings is valid natively).
// - Safe-area round Pause/Close (II) + KeyMaking Hold (KT) buttons with smooth
//   anti-aliased circles; injects virtual Keyboard Escape even on physical iPhone.
// - Ensures BeVietnamPro-Regular SDF stays in TMP fallback table on newly loaded bundles.
// - Reactive low-memory cleanup (Application.lowMemory) prevents iPhone 7 Plus Jetsam kills.
// - Minimal unobtrusive error pill (hidden unless an actual Error/Exception fires).
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

        private string _lastError = "";
        private Text _errorText;
        private TMP_FontAsset _vnFont;
        private Sprite _circleSprite;
        private RectTransform _canvasRt;
        private RectTransform _pauseRt;
        private RectTransform _checkRt;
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
            Input.multiTouchEnabled = false; // crisp single-finger taps across UI & minigames

            _circleSprite = PPCheatMenuVN.CreateCircleSprite(128);
            _vnFont = Resources.Load<TMP_FontAsset>("BeVietnamPro-Regular SDF");
            SceneManager.sceneLoaded += OnSceneLoaded;

            BuildUi();
            BuildErrorPill();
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
            if (type == LogType.Exception || type == LogType.Error)
                _lastError = cond + "\n" + string.Join("\n", (stack ?? "").Split('\n').Take(4));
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

            if (_errorText != null)
            {
                bool show = !string.IsNullOrEmpty(_lastError);
                if (_errorText.gameObject.activeSelf != show)
                    _errorText.gameObject.SetActive(show);
                if (show)
                    _errorText.text = "[iOS v9] " + SceneManager.GetActiveScene().name + "\n" + _lastError;
            }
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
            if (_canvasRt == null || _pauseRt == null || _checkRt == null) return;
            _pauseRt.anchoredPosition = PPCheatMenuVN.ClampToCanvasSafeArea(
                new Vector2(860f, 440f), _pauseRt.sizeDelta, _canvasRt);
            _checkRt.anchoredPosition = PPCheatMenuVN.ClampToCanvasSafeArea(
                new Vector2(860f, -410f), _checkRt.sizeDelta, _canvasRt);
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
            txt.font = Resources.Load<Font>("BeVietnamPro-Regular")
                ?? Font.CreateDynamicFontFromOSFont("Arial", 36);
            return btn;
        }

        private void BuildErrorPill()
        {
            var canvas = new GameObject("IOS Debug Canvas").AddComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32002;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            var go = new GameObject("ErrorText");
            go.transform.SetParent(canvas.transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f); rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(20f, -20f);
            rt.sizeDelta = new Vector2(1500f, 260f);
            _errorText = go.AddComponent<Text>();
            _errorText.fontSize = 24;
            _errorText.color = new Color(1f, 0.85f, 0.35f, 0.95f);
            _errorText.raycastTarget = false;
            _errorText.font = Resources.Load<Font>("BeVietnamPro-Regular")
                ?? Font.CreateDynamicFontFromOSFont("Arial", 24);
            go.SetActive(false);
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
