// PeepingHG2 VN iOS — touch bootstrap (Stage C+D).
// Round on-screen buttons: Pause/Close (top-right, injects Escape so the
// game's own Pause/Close actions fire), KeyMaking check hold-button
// (bottom-right, replaces right-click), MOD cheat button comes from
// PPCheatMenuVN. Cursor hidden, tap-to-move is native via EventSystem.
// Memory: unload unused assets after every scene load (iPhone 7 Plus 3GB).
using System.Collections;
using System.Collections.Generic;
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

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            var go = new GameObject("IOSBootstrap");
            DontDestroyOnLoad(go);
            go.AddComponent<IOSBootstrap>();
            PPCheatMenuVN.EnsureInstance();
        }

        private string _lastError = "";
        private Text _debugText;
        private TMP_FontAsset _vnFont;
        private string _fontStatus = "font: pending";
        private float _nextFontFix;

        private void Awake()
        {
            Application.logMessageReceived += (cond, stack, type) =>
            {
                if (type == LogType.Exception || type == LogType.Error)
                    _lastError = cond + "\n" + string.Join("\n", (stack ?? "").Split('\n').Take(6));
            };
            try { EnsureTmpSettings(); } catch (System.Exception e) { _fontStatus = "font ERR " + e.Message; }
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.None;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Application.targetFrameRate = 60;
            SceneManager.sceneLoaded += OnSceneLoaded;
            try { BuildUi(); } catch (System.Exception e) { _lastError = "BuildUi: " + e.Message; }
            BuildDebugOverlay();
            StartCoroutine(FontFixLoop());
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
                _debugText.text = "[debug v8] scene: " + SceneManager.GetActiveScene().name
                    + " t=" + (int)Time.realtimeSinceStartup + "s " + _fontStatus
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
            var tmp = textGo.AddComponent<Text>();
            tmp.text = label;
            tmp.alignment = TextAnchor.MiddleCenter;
            tmp.fontSize = 40;
            tmp.color = Color.white;
            tmp.raycastTarget = false;
            tmp.font = Resources.Load<Font>("BeVietnamPro-Regular")
                ?? Font.CreateDynamicFontFromOSFont("Arial", 40);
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
            _debugText = go.AddComponent<Text>();
            _debugText.fontSize = 30;
            _debugText.color = new Color(1f, 0.85f, 0.3f, 0.95f);
            _debugText.raycastTarget = false;
            _debugText.font = Resources.Load<Font>("BeVietnamPro-Regular")
                ?? Font.CreateDynamicFontFromOSFont("Arial", 30);
        }

        // v7: bundle TMP fonts (Cubic_11/DOSGothic, static atlas) lack
        // Vietnamese glyphs -> menu text invisible / "??" tofu. Prep-time
        // fallback never reached reused v5 bundles. Build a dynamic
        // Be Vietnam Pro SDF at runtime and register it as global +
        // per-font fallback, then refresh every TMP text. Repeat: menu
        // and settings are built async from Addressables.
        private IEnumerator FontFixLoop()
        {
            for (int i = 0; i < 40; i++)
            {
                try { FixFonts(); } catch (System.Exception e) { _fontStatus = "font ERR " + e.Message; }
                yield return new WaitForSeconds(i < 10 ? 1f : 3f);
            }
        }

        private void FixFonts()
        {
            EnsureTmpSettings();
            if (_vnFont == null)
            {
                var ttf = Resources.Load<Font>("BeVietnamPro-Regular");
                if (ttf == null) { _fontStatus = "font: ttf missing"; return; }
                _vnFont = TMP_FontAsset.CreateFontAsset(ttf);
                _vnFont.name = "BeVietnamPro-Regular SDF (runtime)";
            }
            int fonts = 0, texts = 0;
            try
            {
                if (TMP_Settings.instance != null)
                {
                    var fb = TMP_Settings.fallbackFontAssets;
                    if (fb != null && !fb.Contains(_vnFont)) fb.Add(_vnFont);
                }
            } catch { }
            foreach (var fa in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
            {
                if (fa == null || fa == _vnFont) continue;
                fa.fallbackFontAssetTable ??= new List<TMP_FontAsset>();
                if (!fa.fallbackFontAssetTable.Contains(_vnFont))
                { fa.fallbackFontAssetTable.Add(_vnFont); fonts++; }
            }
            foreach (var t in Resources.FindObjectsOfTypeAll<TextMeshProUGUI>())
            {
                if (t == null) continue;
                if (t.font == null) t.font = _vnFont;
                t.ForceMeshUpdate();
                texts++;
            }
            _fontStatus = "font: VN fallback ok fonts+" + fonts + " texts=" + texts;
        }

        // v8 root fix: Assets/Resources/TMP Settings.asset carries an
        // AssetRipper DLL script GUID that does not bind to the ugui TMP
        // package, so TMP_Settings.instance is null in the player and
        // every TMP text NREs in get_defaultStyleSheet (Ethan v7 shot).
        // Recreate a valid settings + style sheet at runtime, before the
        // first scene renders, and point default/fallback at Be Vietnam Pro.
        private void EnsureTmpSettings()
        {
            // Settings BEFORE CreateFontAsset: it NREs in
            // TMP_Settings.clearDynamicDataOnBuild while instance is null.
            var settings = TMP_Settings.instance;
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<TMP_Settings>();
                settings.name = "TMP Settings (runtime v8)";
                foreach (var f in typeof(TMP_Settings).GetFields(
                    System.Reflection.BindingFlags.Static |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Public))
                    if (f.FieldType == typeof(TMP_Settings)) f.SetValue(null, settings);
            }
            var flags = System.Reflection.BindingFlags.Instance |
                        System.Reflection.BindingFlags.NonPublic |
                        System.Reflection.BindingFlags.Public;
            void SetField(string name, object value)
            {
                var f = typeof(TMP_Settings).GetField(name, flags);
                if (f != null) f.SetValue(settings, value);
            }
            object GetField(string name) =>
                typeof(TMP_Settings).GetField(name, flags)?.GetValue(settings);

            if (_vnFont == null)
            {
                var ttf = Resources.Load<Font>("BeVietnamPro-Regular");
                if (ttf != null)
                {
                    _vnFont = TMP_FontAsset.CreateFontAsset(ttf);
                    _vnFont.name = "BeVietnamPro-Regular SDF (runtime)";
                }
            }
            if (_vnFont != null)
            {
                SetField("m_defaultFontAsset", _vnFont);
                var fb = GetField("m_fallbackFontAssets") as List<TMP_FontAsset>
                         ?? new List<TMP_FontAsset>();
                if (!fb.Contains(_vnFont)) fb.Add(_vnFont);
                SetField("m_fallbackFontAssets", fb);
            }
            if (GetField("m_defaultStyleSheet") == null)
            {
                var sheet = ScriptableObject.CreateInstance<TMP_StyleSheet>();
                sheet.name = "Default Style Sheet (runtime v8)";
                var styles = new List<TMP_Style>
                {
                    MakeTmpStyle("Normal", "", ""),
                    MakeTmpStyle("H1", "<size=2em><b>", "</b></size>"),
                    MakeTmpStyle("H2", "<size=1.5em><b>", "</b></size>"),
                    MakeTmpStyle("H3", "<size=1.17em><b>", "</b></size>"),
                    MakeTmpStyle("Quote", "<i><size=75%>", "</size></i>"),
                    MakeTmpStyle("Link", "<u>", "</u>"),
                    MakeTmpStyle("Title", "<size=125%><b><align=center>", "</align></b></size>"),
                };
                typeof(TMP_StyleSheet).GetField("m_StyleList", flags)
                    ?.SetValue(sheet, styles);
                typeof(TMP_StyleSheet).GetMethod("RefreshStyles", flags)
                    ?.Invoke(sheet, null);
                SetField("m_defaultStyleSheet", sheet);
            }
            _fontStatus = "font: TMP settings=" + (TMP_Settings.instance != null)
                + " style=" + (GetField("m_defaultStyleSheet") != null)
                + " vn=" + (_vnFont != null);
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
