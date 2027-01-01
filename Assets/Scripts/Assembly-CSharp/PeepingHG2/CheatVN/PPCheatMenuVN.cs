// PeepingHG2 VN iOS — touch cheat menu (overhauled).
// - Round DRAGGABLE "MOD" floating logo button (smooth finger drag, clamped
//   inside Screen.safeArea, position persisted in PlayerPrefs, drag vs tap safe).
// - Guaranteed crisp Be Vietnam Pro Vietnamese font on EVERY label/button/input.
// - Safe-area aware panel with large finger-friendly buttons & smooth ScrollRect.
// - Re-applies persisted speed/dialogue toggles cleanly whenever a scene loads.
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PeepingHG2.CheatVN
{
public class PPCheatMenuVN : MonoBehaviour
{
    private static PPCheatMenuVN _instance;
    public static void EnsureInstance()
    {
        if (_instance != null) return;
        var go = new GameObject("PPCheatMenuVN");
        DontDestroyOnLoad(go);
        _instance = go.AddComponent<PPCheatMenuVN>();
    }

    private Canvas _canvas;
    private RectTransform _canvasRt;
    private RectTransform _modBtnRt;
    private GameObject _panel;
    private TextMeshProUGUI _status;
    private TMP_InputField _eventInput;
    private TMP_FontAsset _vnFont;
    private Sprite _circleSprite;

    private const string KFast = "cheatvn_fast_dialogue";
    private const string KGameSpeedOn = "cheatvn_game_speed_on";
    private const string KGameSpeed = "cheatvn_game_speed";
    private const string KStorySpeedOn = "cheatvn_story_speed_on";
    private const string KStorySpeed = "cheatvn_story_speed";
    private const string KBtnX = "cheatvn_modbtn_x";
    private const string KBtnY = "cheatvn_modbtn_y";

    private void Awake()
    {
        if (_instance != null && _instance != this) { Destroy(gameObject); return; }
        _instance = this;
        _circleSprite = CreateCircleSprite(128);
        LoadVnFont();
        BuildUi();
        SceneManager.sceneLoaded += OnSceneLoaded;
        StartCoroutine(ApplyPersistedWhenReady());
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(ApplyPersistedWhenReady());
        ClampButtonToSafeArea();
    }

    private TMP_FontAsset LoadVnFont()
    {
        if (_vnFont != null) return _vnFont;
        _vnFont = Resources.Load<TMP_FontAsset>("BeVietnamPro-Regular SDF");
        if (_vnFont == null && TMP_Settings.instance != null)
        {
            var ttf = Resources.Load<Font>("BeVietnamPro-Regular");
            if (ttf != null)
            {
                try
                {
                    _vnFont = TMP_FontAsset.CreateFontAsset(ttf);
                    _vnFont.name = "BeVietnamPro-Regular SDF (runtime)";
                }
                catch (Exception e) { Debug.LogWarning("[CheatVN] runtime font skipped: " + e.Message); }
            }
        }
        return _vnFont;
    }

    private IEnumerator ApplyPersistedWhenReady()
    {
        for (int i = 0; i < 20; i++)
        {
            if (PPCheatActionsVN.SetFastDialogue(PlayerPrefs.GetInt(KFast, 0) == 1))
            {
                PPCheatActionsVN.SetGameSpeed(PlayerPrefs.GetInt(KGameSpeedOn, 0) == 1,
                    PlayerPrefs.GetFloat(KGameSpeed, 2f));
                PPCheatActionsVN.SetStorySpeed(PlayerPrefs.GetInt(KStorySpeedOn, 0) == 1,
                    PlayerPrefs.GetFloat(KStorySpeed, 4f));
                yield break;
            }
            yield return new WaitForSeconds(0.5f);
        }
    }

    // ---------------- UI construction ----------------
    private void BuildUi()
    {
        _canvas = new GameObject("CheatVN Canvas").AddComponent<Canvas>();
        _canvas.transform.SetParent(transform, false);
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.sortingOrder = 32001;
        _canvasRt = _canvas.GetComponent<RectTransform>();
        var scaler = _canvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        _canvas.gameObject.AddComponent<GraphicRaycaster>();

        // Draggable round MOD floating logo button.
        _modBtnRt = BuildDraggableModButton(_canvas.transform);

        // Centered panel (safe-area aware size).
        _panel = new GameObject("CheatVN Panel");
        _panel.transform.SetParent(_canvas.transform, false);
        var panelRt = _panel.AddComponent<RectTransform>();
        panelRt.anchorMin = new Vector2(0.5f, 0.5f);
        panelRt.anchorMax = new Vector2(0.5f, 0.5f);
        panelRt.sizeDelta = new Vector2(1060f, 900f);
        var bg = _panel.AddComponent<Image>();
        bg.color = new Color(0.07f, 0.08f, 0.13f, 0.96f);

        // Top close button (easy thumb tap).
        var topClose = new GameObject("TopClose");
        topClose.transform.SetParent(_panel.transform, false);
        var tcRt = topClose.AddComponent<RectTransform>();
        tcRt.anchorMin = tcRt.anchorMax = new Vector2(1f, 1f);
        tcRt.pivot = new Vector2(1f, 1f);
        tcRt.anchoredPosition = new Vector2(-18f, -18f);
        tcRt.sizeDelta = new Vector2(84f, 84f);
        var tcImg = topClose.AddComponent<Image>();
        tcImg.sprite = _circleSprite;
        tcImg.color = new Color(0.85f, 0.25f, 0.22f, 0.95f);
        var tcBtn = topClose.AddComponent<Button>();
        tcBtn.targetGraphic = tcImg;
        tcBtn.onClick.AddListener(() => _panel.SetActive(false));
        var tcTxt = MakeText(topClose.transform, "X", 40f);
        Stretch(tcTxt.rectTransform, 0f);
        tcTxt.alignment = TextAlignmentOptions.Center;

        var scrollGo = new GameObject("Scroll");
        scrollGo.transform.SetParent(_panel.transform, false);
        var scrollRt = scrollGo.AddComponent<RectTransform>();
        scrollRt.anchorMin = Vector2.zero;
        scrollRt.anchorMax = Vector2.one;
        scrollRt.offsetMin = new Vector2(28f, 28f);
        scrollRt.offsetMax = new Vector2(-28f, -110f);
        var scroll = scrollGo.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Elastic;
        scroll.elasticity = 0.08f;
        scroll.inertia = true;
        scroll.decelerationRate = 0.12f;
        scroll.scrollSensitivity = 32f;

        var viewport = new GameObject("Viewport");
        viewport.transform.SetParent(scrollGo.transform, false);
        Stretch(viewport.AddComponent<RectTransform>(), 0f);
        viewport.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.01f);
        viewport.AddComponent<RectMask2D>(); // sharper & cheaper than stencil Mask on iPhone!

        var content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        var contentRt = content.AddComponent<RectTransform>();
        contentRt.anchorMin = new Vector2(0f, 1f);
        contentRt.anchorMax = new Vector2(1f, 1f);
        contentRt.pivot = new Vector2(0.5f, 1f);
        var layout = content.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 14f;
        layout.padding = new RectOffset(8, 8, 8, 24);
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        content.AddComponent<ContentSizeFitter>().verticalFit =
            ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = viewport.GetComponent<RectTransform>();
        scroll.content = contentRt;

        // Title header above scroll area.
        var header = MakeText(_panel.transform, "MOD — PeepingHG2 Việt hoá", 42f);
        var hrt = header.rectTransform;
        hrt.anchorMin = new Vector2(0f, 1f);
        hrt.anchorMax = new Vector2(1f, 1f);
        hrt.pivot = new Vector2(0f, 1f);
        hrt.offsetMin = new Vector2(36f, -96f);
        hrt.offsetMax = new Vector2(-116f, -18f);
        header.alignment = TextAlignmentOptions.MidlineLeft;
        header.color = new Color(1f, 0.85f, 0.45f);

        var t = content.transform;
        _status = AddLabel(t, "Chạm để bật cheat. Kéo nút MOD để di chuyển vị trí.");

        AddSection(t, "Thư viện (chạy ở MỌI màn hình)");
        AddButton(t, "Mở khoá toàn bộ Gallery / cảnh H", () =>
        {
            int added = PPCheatActionsVN.UnlockAllGallery(true, out string detail);
            SetStatus(added < 0 ? detail : $"Đã mở thêm {added} mục. {detail}");
        });
        AddButton(t, "Khôi phục Gallery trước khi cheat", () =>
            SetStatus(PPCheatActionsVN.RestoreGallerySnapshot()
                ? "Đã khôi phục Gallery về ban đầu." : "Chưa có bản chụp Gallery."));

        AddSection(t, "Chỉ số (trong màn chơi)");
        AddButton(t, "Max tiền (9.999.999) + thăng chức tối đa", () =>
            SetStatus(PPCheatActionsVN.MaxMoneyAndRank()
                ? "Tiền và chức vụ đã đạt mức tối đa." : "Hãy vào màn chơi (1F_Hall) để dùng."));
        AddButton(t, "Max chỉ số 5 nhân vật + xấu hổ Rin = 0", () =>
            SetStatus(PPCheatActionsVN.MaxCharacterValues()
                ? "Đã max chỉ số cả 5 nhân vật." : "Hãy vào màn chơi (1F_Hall) để dùng."));
        AddButton(t, "Mở khoá toàn bộ từ khoá", () =>
        {
            int n = PPCheatActionsVN.UnlockAllKeywords();
            SetStatus(n < 0 ? "Hãy vào màn chơi (1F_Hall) để dùng." : $"Đã mở thêm {n} từ khoá.");
        });

        AddSection(t, "Thời gian");
        AddButton(t, "Qua buổi tiếp theo (bỏ qua khoá)", () =>
            SetStatus(PPCheatActionsVN.AdvanceSlot() ? "Đã chuyển sang buổi tiếp theo." : "Hãy vào màn chơi để dùng."));
        AddButton(t, "Qua ngày tiếp theo (bỏ qua khoá)", () =>
            SetStatus(PPCheatActionsVN.AdvanceDay() ? "Đã chuyển sang ngày tiếp theo." : "Hãy vào màn chơi để dùng."));

        AddSection(t, "Vật phẩm / Kỹ năng");
        AddButton(t, "Nhận toàn bộ vật phẩm x1", () =>
        {
            int n = PPCheatActionsVN.GiveAllItems(1);
            SetStatus(n < 0 ? "Hãy vào màn chơi để dùng." : $"Đã nhận {n} vật phẩm.");
        });
        AddButton(t, "Nhận toàn bộ vật phẩm x10", () =>
        {
            int n = PPCheatActionsVN.GiveAllItems(10);
            SetStatus(n < 0 ? "Hãy vào màn chơi để dùng." : $"Đã nhận {n} vật phẩm.");
        });
        AddButton(t, "Học toàn bộ kỹ năng + mở Gallery kỹ năng", () =>
        {
            int n = PPCheatActionsVN.LearnAllSkills();
            SetStatus(n < 0 ? "Hãy vào màn chơi để dùng." : $"Đã học đủ {n} kỹ năng.");
        });

        AddSection(t, "Hội thoại / Tốc độ");
        AddToggle(t, "Tua nhanh hội thoại (kể cả chưa đọc)", KFast, on =>
        {
            bool ok = PPCheatActionsVN.SetFastDialogue(on);
            SetStatus(ok ? "Đã cập nhật tốc độ hội thoại." : "Đã lưu; tự bật khi vào game.");
        });
        AddButton(t, "Bỏ qua cốt truyện hiện tại (nếu game cho phép)", () =>
            SetStatus(PPCheatActionsVN.SkipCurrentStory()
                ? "Đang bỏ qua..." : "Đoạn này game không cho phép bỏ qua."));
        AddSpeedRow(t, "Tốc độ game", KGameSpeedOn, KGameSpeed, 2f,
            (on, v) =>
            {
                bool ok = PPCheatActionsVN.SetGameSpeed(on, v);
                SetStatus(ok ? $"Tốc độ game: {(on ? "x" + v : "Bình thường")}." : "Đã lưu; tự bật khi vào game.");
            });
        AddSpeedRow(t, "Tốc độ cốt truyện", KStorySpeedOn, KStorySpeed, 4f,
            (on, v) =>
            {
                bool ok = PPCheatActionsVN.SetStorySpeed(on, v);
                SetStatus(ok ? $"Tốc độ cốt truyện: {(on ? "x" + v : "Bình thường")}." : "Đã lưu; tự bật khi vào game.");
            });

        AddSection(t, "Route / Sự kiện");
        _eventInput = AddInput(t, "Nhập EventId / ConditionId (vd: 0_001)");
        AddButton(t, "Nhảy tới sự kiện", () =>
            SetStatus(PPCheatActionsVN.JumpToEvent(_eventInput.text)
                ? "Đã nhảy sự kiện." : "Kiểm tra EventId hoặc vào màn chơi."));
        AddButton(t, "Thêm điều kiện (ConditionId ở ô trên)", () =>
            SetStatus(PPCheatActionsVN.AddCondition(_eventInput.text)
                ? "Đã thêm điều kiện." : "Kiểm tra ConditionId hoặc vào màn chơi."));

        AddSection(t, "Sao lưu Save");
        AddButton(t, "Xuất save vào clipboard", () =>
            SetStatus(PPCheatActionsVN.ExportSaveToClipboard(out string err)
                ? "Đã copy save vào clipboard." : "Thất bại: " + err));
        AddButton(t, "Nhập save từ clipboard", () =>
            SetStatus(PPCheatActionsVN.ImportSaveFromClipboard(out string err)
                ? "Đang nạp save..." : "Thất bại: " + err));

        AddButton(t, "Đóng menu", () => _panel.SetActive(false));
        _panel.SetActive(false);
    }

    private RectTransform BuildDraggableModButton(Transform parent)
    {
        var go = new GameObject("CheatVN MOD");
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(118f, 118f);

        // Restore saved position or default bottom-left inside safe area.
        float defaultX = -820f;
        float defaultY = -410f;
        rt.anchoredPosition = new Vector2(
            PlayerPrefs.GetFloat(KBtnX, defaultX),
            PlayerPrefs.GetFloat(KBtnY, defaultY));

        // Soft dark halo ring for clarity on bright or dark scenes.
        var ring = go.AddComponent<Image>();
        ring.sprite = _circleSprite;
        ring.color = new Color(0.95f, 0.42f, 0.12f, 0.94f);

        var inner = new GameObject("Inner");
        inner.transform.SetParent(go.transform, false);
        Stretch(inner.AddComponent<RectTransform>(), 7f);
        var innerImg = inner.AddComponent<Image>();
        innerImg.sprite = _circleSprite;
        innerImg.color = new Color(0.14f, 0.10f, 0.18f, 0.92f);
        innerImg.raycastTarget = false;

        var txt = MakeText(go.transform, "MOD", 32f);
        Stretch(txt.rectTransform, 0f);
        txt.alignment = TextAlignmentOptions.Center;
        txt.color = new Color(1f, 0.92f, 0.72f);
        txt.raycastTarget = false;

        var drag = go.AddComponent<DraggableButton>();
        drag.CanvasRt = _canvasRt;
        drag.TargetRt = rt;
        drag.OnTap = () => _panel.SetActive(!_panel.activeSelf);
        drag.OnDragEnd = pos =>
        {
            PlayerPrefs.SetFloat(KBtnX, pos.x);
            PlayerPrefs.SetFloat(KBtnY, pos.y);
            PlayerPrefs.Save();
        };

        ClampButtonToSafeArea(rt);
        return rt;
    }

    private void ClampButtonToSafeArea(RectTransform rt = null)
    {
        if (rt == null) rt = _modBtnRt;
        if (rt == null || _canvasRt == null) return;
        rt.anchoredPosition = ClampToCanvasSafeArea(rt.anchoredPosition, rt.sizeDelta, _canvasRt);
    }

    public static Vector2 ClampToCanvasSafeArea(Vector2 anchoredPos, Vector2 size, RectTransform canvasRt)
    {
        if (canvasRt == null || Screen.width <= 0 || Screen.height <= 0) return anchoredPos;
        Rect sa = Screen.safeArea;
        float halfW = canvasRt.rect.width * 0.5f;
        float halfH = canvasRt.rect.height * 0.5f;
        float sx = canvasRt.rect.width / Screen.width;
        float sy = canvasRt.rect.height / Screen.height;
        float padX = size.x * 0.5f + 8f;
        float padY = size.y * 0.5f + 8f;
        float minX = (sa.xMin * sx) - halfW + padX;
        float maxX = (sa.xMax * sx) - halfW - padX;
        float minY = (sa.yMin * sy) - halfH + padY;
        float maxY = (sa.yMax * sy) - halfH - padY;
        if (minX > maxX) minX = maxX = 0f;
        if (minY > maxY) minY = maxY = 0f;
        return new Vector2(Mathf.Clamp(anchoredPos.x, minX, maxX), Mathf.Clamp(anchoredPos.y, minY, maxY));
    }

    public static Sprite CreateCircleSprite(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        float c = (size - 1) * 0.5f;
        float r = c - 1.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                float a = Mathf.Clamp01(r - d + 1f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    private void SetStatus(string s) { if (_status != null) _status.text = s; }

    private static void Stretch(RectTransform rt, float pad)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(pad, pad); rt.offsetMax = new Vector2(-pad, -pad);
    }

    private TextMeshProUGUI MakeText(Transform parent, string text, float size)
    {
        var go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        var font = LoadVnFont();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = Color.white;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;
        return tmp;
    }

    private void AddTitle(Transform parent, string text)
    {
        var tmp = MakeText(parent, text, 42f);
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.gameObject.AddComponent<LayoutElement>().preferredHeight = 64f;
    }

    private void AddSection(Transform parent, string text)
    {
        var tmp = MakeText(parent, text, 34f);
        tmp.color = new Color(1f, 0.78f, 0.42f);
        tmp.gameObject.AddComponent<LayoutElement>().preferredHeight = 50f;
    }

    private TextMeshProUGUI AddLabel(Transform parent, string text)
    {
        var tmp = MakeText(parent, text, 28f);
        tmp.color = new Color(0.86f, 0.9f, 0.98f);
        tmp.gameObject.AddComponent<LayoutElement>().preferredHeight = 72f;
        return tmp;
    }

    private Button AddButton(Transform parent, string label, Action onClick)
    {
        var go = new GameObject("Btn");
        go.transform.SetParent(parent, false);
        go.AddComponent<LayoutElement>().preferredHeight = 92f;
        var img = go.AddComponent<Image>();
        img.color = new Color(0.19f, 0.21f, 0.30f, 0.96f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        var colors = btn.colors;
        colors.pressedColor = new Color(0.32f, 0.36f, 0.50f, 1f);
        btn.colors = colors;
        btn.onClick.AddListener(() => onClick());
        var txt = MakeText(go.transform, label, 31f);
        Stretch(txt.rectTransform, 14f);
        txt.alignment = TextAlignmentOptions.Center;
        return btn;
    }

    private void AddToggle(Transform parent, string label, string prefKey, Action<bool> onChanged)
    {
        bool state = PlayerPrefs.GetInt(prefKey, 0) == 1;
        var btn = AddButton(parent, $"{label}: {(state ? "BẬT" : "TẮT")}", () => { });
        var txt = btn.GetComponentInChildren<TextMeshProUGUI>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() =>
        {
            state = !state;
            PlayerPrefs.SetInt(prefKey, state ? 1 : 0);
            PlayerPrefs.Save();
            txt.text = $"{label}: {(state ? "BẬT" : "TẮT")}";
            onChanged(state);
        });
    }

    private void AddSpeedRow(Transform parent, string label, string onKey, string valKey, float def, Action<bool, float> apply)
    {
        bool on = PlayerPrefs.GetInt(onKey, 0) == 1;
        float val = PlayerPrefs.GetFloat(valKey, def);
        var btn = AddButton(parent, "", () => { });
        var txt = btn.GetComponentInChildren<TextMeshProUGUI>();
        void Refresh() => txt.text = $"{label}: {(on ? $"BẬT x{val:0}" : "TẮT")} (chạm đổi mức)";
        Refresh();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() =>
        {
            if (!on) { on = true; val = 2f; }
            else if (val < 4f) val = 4f;
            else if (val < 8f) val = 8f;
            else if (val < 12f) val = 12f;
            else on = false;
            PlayerPrefs.SetInt(onKey, on ? 1 : 0);
            PlayerPrefs.SetFloat(valKey, val);
            PlayerPrefs.Save();
            Refresh();
            apply(on, val);
        });
    }

    private TMP_InputField AddInput(Transform parent, string placeholder)
    {
        var go = new GameObject("Input");
        go.transform.SetParent(parent, false);
        go.AddComponent<LayoutElement>().preferredHeight = 92f;
        go.AddComponent<Image>().color = new Color(0.13f, 0.14f, 0.21f, 0.96f);
        var input = go.AddComponent<TMP_InputField>();
        var font = LoadVnFont();

        var textGo = new GameObject("Text");
        textGo.transform.SetParent(go.transform, false);
        var tmp = textGo.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.fontSize = 31f;
        tmp.color = Color.white;
        Stretch(tmp.rectTransform, 14f);

        var phGo = new GameObject("Placeholder");
        phGo.transform.SetParent(go.transform, false);
        var ph = phGo.AddComponent<TextMeshProUGUI>();
        if (font != null) ph.font = font;
        ph.text = placeholder;
        ph.fontSize = 31f;
        ph.color = new Color(1f, 1f, 1f, 0.45f);
        Stretch(ph.rectTransform, 14f);

        input.textComponent = tmp;
        input.placeholder = ph;
        return input;
    }

    private class DraggableButton : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform CanvasRt;
        public RectTransform TargetRt;
        public Action OnTap;
        public Action<Vector2> OnDragEnd;

        private Vector2 _dragOffset;
        private Vector2 _downScreenPos;
        private bool _dragged;
        private const float DragThresholdPx = 14f;

        public void OnPointerDown(PointerEventData eventData)
        {
            _dragged = false;
            _downScreenPos = eventData.position;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                CanvasRt, eventData.position, eventData.pressEventCamera, out var localPt))
            {
                _dragOffset = TargetRt.anchoredPosition - localPt;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_dragged && Vector2.Distance(eventData.position, _downScreenPos) < DragThresholdPx)
                return;
            _dragged = true;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                CanvasRt, eventData.position, eventData.pressEventCamera, out var localPt))
            {
                TargetRt.anchoredPosition = ClampToCanvasSafeArea(localPt + _dragOffset, TargetRt.sizeDelta, CanvasRt);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (_dragged)
            {
                OnDragEnd?.Invoke(TargetRt.anchoredPosition);
            }
            else
            {
                OnTap?.Invoke();
            }
        }
    }
}
}
