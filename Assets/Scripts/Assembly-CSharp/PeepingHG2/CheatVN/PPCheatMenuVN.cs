// PeepingHG2 VN iOS — touch cheat menu.
// Round "MOD" button (bottom-left, safe-area aware) opens a code-built
// panel; no prefab needed. Vietnamese labels, Be Vietnam Pro Regular
// fallback is assigned by the iOS build (TMP default font asset).
// Toggle states persist in PlayerPrefs and re-apply on launch.
// Bootstrap: add this component to a DontDestroyOnLoad object, or call
// PPCheatMenuVN.EnsureInstance() from the iOS bootstrap scene.
using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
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
    private GameObject _panel;
    private TextMeshProUGUI _status;
    private TMP_InputField _eventInput;

    private const string KFast = "cheatvn_fast_dialogue";
    private const string KGameSpeedOn = "cheatvn_game_speed_on";
    private const string KGameSpeed = "cheatvn_game_speed";
    private const string KStorySpeedOn = "cheatvn_story_speed_on";
    private const string KStorySpeed = "cheatvn_story_speed";

    private void Awake()
    {
        if (_instance != null && _instance != this) { Destroy(gameObject); return; }
        _instance = this;
        BuildUi();
        ApplyPersistedToggles();
    }

    private void ApplyPersistedToggles()
    {
        // Speed/dialogue cheats are not persisted by the game itself.
        PPCheatActionsVN.SetFastDialogue(PlayerPrefs.GetInt(KFast, 0) == 1);
        PPCheatActionsVN.SetGameSpeed(PlayerPrefs.GetInt(KGameSpeedOn, 0) == 1,
            PlayerPrefs.GetFloat(KGameSpeed, 2f));
        PPCheatActionsVN.SetStorySpeed(PlayerPrefs.GetInt(KStorySpeedOn, 0) == 1,
            PlayerPrefs.GetFloat(KStorySpeed, 4f));
    }

    // ---------------- UI construction ----------------
    private void BuildUi()
    {
        _canvas = new GameObject("CheatVN Canvas").AddComponent<Canvas>();
        _canvas.transform.SetParent(transform, false);
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.sortingOrder = 32000;
        var scaler = _canvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        _canvas.gameObject.AddComponent<GraphicRaycaster>();

        // Round MOD button, bottom-left above safe area.
        var btn = MakeRoundButton(_canvas.transform, "MOD", 110f,
            new Vector2(0f, 0f), new Vector2(80f, 80f));
        btn.onClick.AddListener(() => _panel.SetActive(!_panel.activeSelf));

        _panel = new GameObject("CheatVN Panel");
        _panel.transform.SetParent(_canvas.transform, false);
        var panelRt = _panel.AddComponent<RectTransform>();
        panelRt.anchorMin = new Vector2(0.5f, 0.5f);
        panelRt.anchorMax = new Vector2(0.5f, 0.5f);
        panelRt.sizeDelta = new Vector2(980f, 860f);
        var bg = _panel.AddComponent<Image>();
        bg.color = new Color(0.08f, 0.08f, 0.12f, 0.94f);

        var scrollGo = new GameObject("Scroll");
        scrollGo.transform.SetParent(_panel.transform, false);
        var scrollRt = scrollGo.AddComponent<RectTransform>();
        Stretch(scrollRt, 24f);
        var scroll = scrollGo.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        var viewport = new GameObject("Viewport");
        viewport.transform.SetParent(scrollGo.transform, false);
        Stretch(viewport.AddComponent<RectTransform>(), 0f);
        viewport.AddComponent<Image>().color = Color.clear;
        viewport.AddComponent<Mask>().showMaskGraphic = false;
        var content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        var contentRt = content.AddComponent<RectTransform>();
        contentRt.anchorMin = new Vector2(0f, 1f);
        contentRt.anchorMax = new Vector2(1f, 1f);
        contentRt.pivot = new Vector2(0.5f, 1f);
        var layout = content.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 14f;
        layout.padding = new RectOffset(8, 8, 8, 8);
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        content.AddComponent<ContentSizeFitter>().verticalFit =
            ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = viewport.GetComponent<RectTransform>();
        scroll.content = contentRt;

        var t = content.transform;
        AddTitle(t, "MOD — PeepingHG2 Việt hoá");
        _status = AddLabel(t, "Chạm để bật cheat. Không tự chạy gì cả.");

        AddSection(t, "Thư viện");
        AddButton(t, "Mở khoá toàn bộ Gallery / cảnh H", () =>
            SetStatus($"Đã mở thêm {PPCheatActionsVN.UnlockAllGallery()} mục gallery."));
        AddButton(t, "Khôi phục gallery trước khi cheat", () =>
            SetStatus(PPCheatActionsVN.RestoreGallerySnapshot()
                ? "Đã khôi phục gallery." : "Chưa có bản chụp gallery."));

        AddSection(t, "Chỉ số");
        AddButton(t, "Max tiền + thăng chức tối đa", () =>
            { PPCheatActionsVN.MaxMoneyAndRank(); SetStatus("Tiền và chức vụ đã max."); });
        AddButton(t, "Max độ dâm mọi nhân vật + xấu hổ Rin về 0", () =>
            { PPCheatActionsVN.MaxCharacterValues(); SetStatus("Đã max chỉ số nhân vật."); });
        AddButton(t, "Mở khoá toàn bộ từ khoá", () =>
            SetStatus($"Đã mở thêm {PPCheatActionsVN.UnlockAllKeywords()} từ khoá."));

        AddSection(t, "Thời gian");
        AddButton(t, "Qua buổi tiếp theo (bỏ qua khoá)", () =>
            SetStatus(PPCheatActionsVN.AdvanceSlot() ? "Đã qua buổi." : "Chưa qua được buổi."));
        AddButton(t, "Qua ngày tiếp theo (bỏ qua khoá)", () =>
            SetStatus(PPCheatActionsVN.AdvanceDay() ? "Đã qua ngày." : "Chưa qua được ngày."));

        AddSection(t, "Vật phẩm / Kỹ năng");
        AddButton(t, "Nhận toàn bộ vật phẩm x1", () =>
            SetStatus($"Đã nhận {PPCheatActionsVN.GiveAllItems(1)} vật phẩm."));
        AddButton(t, "Nhận toàn bộ vật phẩm x10", () =>
            SetStatus($"Đã nhận {PPCheatActionsVN.GiveAllItems(10)} vật phẩm."));
        AddButton(t, "Học toàn bộ kỹ năng", () =>
            SetStatus($"Đã học {PPCheatActionsVN.LearnAllSkills()} kỹ năng."));

        AddSection(t, "Hội thoại / Tốc độ");
        AddToggle(t, "Tua nhanh hội thoại (kể cả chưa đọc)", KFast, on =>
            PPCheatActionsVN.SetFastDialogue(on));
        AddButton(t, "Bỏ qua cốt truyện hiện tại (nếu game cho phép)", () =>
            SetStatus(PPCheatActionsVN.SkipCurrentStory()
                ? "Đang bỏ qua…" : "Đoạn này game không cho bỏ qua."));
        AddSpeedRow(t, "Tốc độ game", KGameSpeedOn, KGameSpeed, 2f,
            (on, v) => PPCheatActionsVN.SetGameSpeed(on, v));
        AddSpeedRow(t, "Tốc độ cốt truyện", KStorySpeedOn, KStorySpeed, 4f,
            (on, v) => PPCheatActionsVN.SetStorySpeed(on, v));

        AddSection(t, "Route / Ending (nhảy sự kiện)");
        _eventInput = AddInput(t, "Nhập EventId, ví dụ 0_001");
        AddButton(t, "Nhảy tới sự kiện", () =>
            { PPCheatActionsVN.JumpToEvent(_eventInput.text); SetStatus("Đã nhảy sự kiện."); });
        AddButton(t, "Thêm điều kiện (ConditionId ở ô trên)", () =>
            { PPCheatActionsVN.AddCondition(_eventInput.text); SetStatus("Đã thêm điều kiện."); });

        AddSection(t, "Save");
        AddButton(t, "Xuất save vào clipboard", () =>
            SetStatus(PPCheatActionsVN.ExportSaveToClipboard()
                ? "Đã copy save. Dán ra chỗ an toàn." : "Xuất save thất bại."));
        AddButton(t, "Nhập save từ clipboard", () =>
            SetStatus(PPCheatActionsVN.ImportSaveFromClipboard()
                ? "Đang nạp save…" : "Nhập thất bại: clipboard không phải save hợp lệ, hoặc đang hội thoại."));

        AddButton(t, "Đóng", () => _panel.SetActive(false));
        _panel.SetActive(false);
    }

    private void SetStatus(string s) { if (_status != null) _status.text = s; }

    // ---------------- small builders ----------------
    private static void Stretch(RectTransform rt, float pad)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(pad, pad); rt.offsetMax = new Vector2(-pad, -pad);
    }

    private Button MakeRoundButton(Transform parent, string label, float size,
        Vector2 anchor, Vector2 pos)
    {
        var go = new GameObject("CheatVN " + label);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(size, size);
        var img = go.AddComponent<Image>();
        img.color = new Color(0.85f, 0.35f, 0.1f, 0.9f);
        // Circle sprite is assigned by iOS build theme; square fallback is fine.
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        var txt = MakeText(go.transform, label, 34f);
        Stretch(txt.rectTransform, 0f);
        txt.alignment = TextAlignmentOptions.Center;
        return btn;
    }

    private static TextMeshProUGUI MakeText(Transform parent, string text, float size)
    {
        var go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = Color.white;
        tmp.enableWordWrapping = true;
        return tmp;
    }

    private void AddTitle(Transform parent, string text)
    {
        var tmp = MakeText(parent, text, 44f);
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.gameObject.AddComponent<LayoutElement>().preferredHeight = 64f;
    }
    private void AddSection(Transform parent, string text)
    {
        var tmp = MakeText(parent, text, 36f);
        tmp.color = new Color(1f, 0.75f, 0.4f);
        tmp.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;
    }
    private TextMeshProUGUI AddLabel(Transform parent, string text)
    {
        var tmp = MakeText(parent, text, 30f);
        tmp.gameObject.AddComponent<LayoutElement>().preferredHeight = 76f;
        return tmp;
    }

    private void AddButton(Transform parent, string label, System.Action onClick)
    {
        var go = new GameObject("Btn " + label);
        go.transform.SetParent(parent, false);
        go.AddComponent<LayoutElement>().preferredHeight = 84f;
        var img = go.AddComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.28f, 0.95f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(() => onClick());
        var txt = MakeText(go.transform, label, 32f);
        Stretch(txt.rectTransform, 12f);
        txt.alignment = TextAlignmentOptions.Center;
    }

    private void AddToggle(Transform parent, string label, string prefKey,
        System.Action<bool> onChanged)
    {
        bool state = PlayerPrefs.GetInt(prefKey, 0) == 1;
        AddButton(parent, $"{label}: {(state ? "BẬT" : "TẮT")}", () => { });
        var btn = parent.GetChild(parent.childCount - 1).GetComponent<Button>();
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

    private void AddSpeedRow(Transform parent, string label, string onKey,
        string valKey, float def, System.Action<bool, float> apply)
    {
        bool on = PlayerPrefs.GetInt(onKey, 0) == 1;
        float val = PlayerPrefs.GetFloat(valKey, def);
        AddButton(parent, "", () => { });
        var btn = parent.GetChild(parent.childCount - 1).GetComponent<Button>();
        var txt = btn.GetComponentInChildren<TextMeshProUGUI>();
        void Refresh() => txt.text = $"{label}: {(on ? "BẬT" : "TẮT")} x{val:0} (chạm: đổi mức)";
        Refresh();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() =>
        {
            // Cycle: off -> x2 -> x4 -> x8 -> x12 -> off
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
        go.AddComponent<LayoutElement>().preferredHeight = 84f;
        go.AddComponent<Image>().color = new Color(0.15f, 0.15f, 0.2f, 0.95f);
        var input = go.AddComponent<TMP_InputField>();
        var textGo = new GameObject("Text");
        textGo.transform.SetParent(go.transform, false);
        var tmp = textGo.AddComponent<TextMeshProUGUI>();
        tmp.fontSize = 32f; tmp.color = Color.white;
        Stretch(tmp.rectTransform, 12f);
        var phGo = new GameObject("Placeholder");
        phGo.transform.SetParent(go.transform, false);
        var ph = phGo.AddComponent<TextMeshProUGUI>();
        ph.text = placeholder; ph.fontSize = 32f;
        ph.color = new Color(1f, 1f, 1f, 0.45f);
        Stretch(ph.rectTransform, 12f);
        input.textComponent = tmp;
        input.placeholder = ph;
        return input;
    }
}
}
