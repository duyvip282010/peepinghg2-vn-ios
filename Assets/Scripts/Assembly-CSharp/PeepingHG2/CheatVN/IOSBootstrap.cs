// PeepingHG2 VN iOS — touch bootstrap (Stage C+D).
// Round on-screen buttons: Pause/Close (top-right, injects Escape so the
// game's own Pause/Close actions fire), KeyMaking check hold-button
// (bottom-right, replaces right-click), MOD cheat button comes from
// PPCheatMenuVN. Cursor hidden, tap-to-move is native via EventSystem.
// Memory: unload unused assets after every scene load (iPhone 7 Plus 3GB).
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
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

        public static Vector2 PointerPosition
        {
            get
            {
                var ts = Touchscreen.current;
                if (ts != null && ts.primaryTouch.press.isPressed)
                    return ts.primaryTouch.position.ReadValue();
                return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            var go = new GameObject("IOSBootstrap");
            DontDestroyOnLoad(go);
            go.AddComponent<IOSBootstrap>();
            PPCheatMenuVN.EnsureInstance();
        }

        private string _lastError = "";
        private TextMeshProUGUI _debugText;

        private void Awake()
        {
            Application.logMessageReceived += (cond, stack, type) =>
            {
                if (type == LogType.Exception || type == LogType.Error)
                    _lastError = cond + "\n" + string.Join("\n", (stack ?? "").Split('\n').Take(6));
            };
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.None;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Application.targetFrameRate = 60;
            SceneManager.sceneLoaded += OnSceneLoaded;
            BuildUi();
            BuildDebugOverlay();
        }

        private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Cursor.visible = false;
            StartCoroutine(UnloadUnused());
        }

        private IEnumerator UnloadUnused()
        {
            yield return null;
            yield return Resources.UnloadUnusedAssets();
            System.GC.Collect();
        }

        private void Update()
        {
            // Edge flags consumed by PPPageView_KeyMakingGame.HandleInput.
            KeyMakingCheckPressed = _keyMakingHeld && !_prevHeld;
            KeyMakingCheckReleased = !_keyMakingHeld && _prevHeld;
            _prevHeld = _keyMakingHeld;
            if (Cursor.visible) Cursor.visible = false;
            if (_debugText != null)
                _debugText.text = "[debug v6] scene: " + SceneManager.GetActiveScene().name
                    + " t=" + (int)Time.realtimeSinceStartup + "s"
                    + (string.IsNullOrEmpty(_lastError) ? "" : "\n" + _lastError);
        }

        private IEnumerator InjectEscape()
        {
            var kb = Keyboard.current;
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
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvas.gameObject.AddComponent<GraphicRaycaster>();

            // Pause / Close: same Escape path the game already handles
            // (Pause in Gameplay map, Close in Menu map).
            var pause = MakeRound(canvas.transform, "II", new Vector2(1f, 1f), new Vector2(-80f, -80f));
            pause.onClick.AddListener(() => StartCoroutine(InjectEscape()));

            // KeyMaking alt: hold to check (right-click replacement).
            var check = MakeRound(canvas.transform, "KT", new Vector2(1f, 0f), new Vector2(-80f, 80f));
            var trigger = check.gameObject.AddComponent<HoldTrigger>();
            trigger.OnDown = () => _keyMakingHeld = true;
            trigger.OnUp = () => _keyMakingHeld = false;
        }

        private Button MakeRound(Transform parent, string label, Vector2 anchor, Vector2 pos)
        {
            var go = new GameObject("TouchBtn_" + label);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(110f, 110f);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.1f, 0.1f, 0.14f, 0.55f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            var textGo = new GameObject("Label");
            textGo.transform.SetParent(go.transform, false);
            var trt = textGo.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = trt.offsetMax = Vector2.zero;
            var tmp = textGo.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 40f;
            tmp.color = Color.white;
            tmp.raycastTarget = false;
            return btn;
        }

        private void BuildDebugOverlay()
        {
            var canvas = new GameObject("IOS Debug Canvas").AddComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            var go = new GameObject("DebugText");
            go.transform.SetParent(canvas.transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f); rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(16f, -16f);
            rt.sizeDelta = new Vector2(1800f, 420f);
            _debugText = go.AddComponent<TextMeshProUGUI>();
            _debugText.fontSize = 30f;
            _debugText.color = new Color(1f, 0.85f, 0.3f, 0.95f);
            _debugText.raycastTarget = false;
        }

        private class HoldTrigger : MonoBehaviour,
            UnityEngine.EventSystems.IPointerDownHandler,
            UnityEngine.EventSystems.IPointerUpHandler
        {
            public System.Action OnDown, OnUp;
            public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e) => OnDown?.Invoke();
            public void OnPointerUp(UnityEngine.EventSystems.PointerEventData e) => OnUp?.Invoke();
        }
    }
}
