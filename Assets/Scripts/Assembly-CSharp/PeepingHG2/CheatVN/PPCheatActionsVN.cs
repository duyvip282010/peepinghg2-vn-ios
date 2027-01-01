// PeepingHG2 VN iOS — cheat actions (overhauled & verified against real game APIs).
// Every call runs ONLY from a user tap in PPCheatMenuVN (never auto-mutates save).
// Works across ALL scenes (Logo, MainMenu, Gallery, 1F_Hall) for gallery unlock!
using System;
using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.CheatVN
{
public static class PPCheatActionsVN
{
    private static PPMainApplication App => Singleton<PPMainApplication>.Instance;
    private static PPCoreApplication Core => Singleton<PPCoreApplication>.Instance;
    private static PPSceneFinder Finder => Singleton<PPSceneFinder>.Instance;

    public static readonly string[] ActorIds =
        { "IoriSato", "RinNakano", "HimariKimura", "AnnShimizu", "IchikaTakahashi" };

    private const string GallerySnapshotKey = "cheatvn_gallery_snapshot";
    private const int SafeMaxGold = 9999999;

    // ---------- 1. Gallery / CG / Sprite / Party ----------
    // Collects IDs from EVERY available source so unlocking works on
    // MainMenu, Gallery, AND gameplay (Finder is NULL outside 1F_Hall!).
    public static int UnlockAllGallery(bool markViewed = true, out string detail)
    {
        detail = "";
        var save = Singleton<PPRootApplication>.Instance?.GallerySave;
        if (save == null)
        {
            detail = "Chưa khởi tạo dữ liệu lưu Gallery.";
            return -1;
        }

        var ids = CollectAllGalleryIds();
        if (ids.Count == 0)
        {
            detail = "Không tìm thấy danh sách ID Gallery.";
            return -1;
        }

        SnapshotGalleryOnce(save);
        var data = save.GetRecordData();
        if (data.UnlockedGalleryIds == null) data.UnlockedGalleryIds = new List<string>();
        if (data.ViewedGalleryIds == null) data.ViewedGalleryIds = new List<string>();

        int before = data.UnlockedGalleryIds.Count;
        bool viewedChanged = false;
        if (markViewed)
        {
            var viewedSet = new HashSet<string>(data.ViewedGalleryIds);
            foreach (var id in ids)
            {
                if (viewedSet.Add(id))
                {
                    data.ViewedGalleryIds.Add(id);
                    viewedChanged = true;
                }
            }
        }

        save.UnlockGalleries(ids); // dedups, saves, fires OnGalleryUpdated
        if (viewedChanged || data.UnlockedGalleryIds.Count == before)
        {
            save.Save();
        }

        // Refresh Gallery UI immediately if the user is inside the Gallery scene.
        try { Singleton<PPGalleryView>.Instance?.RefreshCurrentViewFromCheat(); }
        catch (Exception e) { Debug.LogWarning("[CheatVN] Gallery refresh skipped: " + e.Message); }

        int added = Math.Max(0, data.UnlockedGalleryIds.Count - before);
        detail = $"Tổng {data.UnlockedGalleryIds.Count}/{ids.Count} mục đã mở.";
        return added;
    }

    public static int UnlockAllGallery(bool markViewed = true) => UnlockAllGallery(markViewed, out _);

    private static HashSet<string> CollectAllGalleryIds()
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);

        void AddMeta(PPAchievementMeta meta)
        {
            if (meta == null) return;
            if (meta.AllCgIds != null)
                foreach (var id in meta.AllCgIds) if (!string.IsNullOrEmpty(id)) ids.Add(id);
            if (meta.SpriteIds != null)
                foreach (var id in meta.SpriteIds) if (!string.IsNullOrEmpty(id)) ids.Add(id);
            if (meta.CgIdsByActor != null)
                foreach (var g in meta.CgIdsByActor)
                    if (g?.CgIds != null)
                        foreach (var id in g.CgIds) if (!string.IsNullOrEmpty(id)) ids.Add(id);
        }

        // 1) Gameplay Finder references
        AddMeta(Finder?.AchievementMeta);
        if (Finder?.DesignConfig?.AllSkillsLearnedGalleryIds != null)
            foreach (var id in Finder.DesignConfig.AllSkillsLearnedGalleryIds)
                if (!string.IsNullOrEmpty(id)) ids.Add(id);

        // 2) Any loaded meta in memory (Gallery scene loads PPGalleryStoriesMeta directly)
        foreach (var meta in Resources.FindObjectsOfTypeAll<PPAchievementMeta>())
            AddMeta(meta);
        foreach (var stories in Resources.FindObjectsOfTypeAll<PPGalleryStoriesMeta>())
        {
            if (stories?.Entries == null) continue;
            foreach (var e in stories.Entries)
                if (e != null && !string.IsNullOrEmpty(e.Id)) ids.Add(e.Id);
        }

        // 3) Build-time exported complete ID list (works on Logo / MainMenu / anywhere!)
        var txt = Resources.Load<TextAsset>("cheatvn_gallery_ids");
        if (txt != null && !string.IsNullOrEmpty(txt.text))
        {
            foreach (var line in txt.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var id = line.Trim();
                if (!string.IsNullOrEmpty(id)) ids.Add(id);
            }
        }
        return ids;
    }

    private static void SnapshotGalleryOnce(SaveService_Gallery save)
    {
        if (PlayerPrefs.HasKey(GallerySnapshotKey)) return;
        var d = save.GetRecordData();
        var unlocked = d.UnlockedGalleryIds ?? new List<string>();
        var viewed = d.ViewedGalleryIds ?? new List<string>();
        PlayerPrefs.SetString(GallerySnapshotKey,
            string.Join("\n", unlocked) + "\u0001" + string.Join("\n", viewed));
        PlayerPrefs.Save();
    }

    public static bool RestoreGallerySnapshot()
    {
        var save = Singleton<PPRootApplication>.Instance?.GallerySave;
        if (save == null || !PlayerPrefs.HasKey(GallerySnapshotKey)) return false;
        var parts = PlayerPrefs.GetString(GallerySnapshotKey).Split('\u0001');
        var d = save.GetRecordData();
        d.UnlockedGalleryIds = SplitLines(parts.ElementAtOrDefault(0));
        d.ViewedGalleryIds = SplitLines(parts.ElementAtOrDefault(1));
        save.Save();
        PlayerPrefs.DeleteKey(GallerySnapshotKey);
        PlayerPrefs.Save();
        try { Singleton<PPGalleryView>.Instance?.RefreshCurrentViewFromCheat(); } catch { }
        return true;
    }

    private static List<string> SplitLines(string s) =>
        string.IsNullOrEmpty(s) ? new List<string>()
        : s.Split('\n').Where(x => !string.IsNullOrEmpty(x)).ToList();

    // ---------- 2. Max money / rank / per-character stats ----------
    public static bool MaxMoneyAndRank()
    {
        var gm = App?.GameManager;
        if (gm == null) return false;
        int needGold = SafeMaxGold - gm.CurrentGold;
        if (needGold > 0) gm.UpdateGold(needGold);
        if (gm.CurrentWorkState != PPWorkState.Boss)
            gm.AddWorkPerformance(999999);
        return true;
    }

    public static bool MaxCharacterValues()
    {
        var gm = App?.GameManager;
        if (gm == null) return false;
        foreach (var actor in ActorIds)
        {
            int cur = gm.GetHornyValue(actor);
            if (cur < 100) gm.AddHornyValue(actor, 100 - cur);
        }
        App.KeywordManager?.SetShameValue(0); // Rin, clamped 0-100 & auto-unlocks display
        return true;
    }

    public static int UnlockAllKeywords()
    {
        var km = App?.KeywordManager;
        if (km?.KeywordsDic == null) return -1;
        int n = 0;
        foreach (var id in km.KeywordsDic.Keys.ToList())
        {
            if (!km.HasCompletedKeyId(id))
            {
                km.AddKeyword(id, notify: false);
                n++;
            }
        }
        return n;
    }

    // ---------- 3. Time ----------
    public static bool AdvanceSlot() => App?.GameTimeManager?.AdvanceTime(ignoreGate: true) ?? false;
    public static bool AdvanceDay() => App?.GameTimeManager?.AdvanceWeekday(ignoreGate: true) ?? false;
    public static bool JumpTo(PPWeekday day, PPTimeOfDay slot)
    {
        if (App?.GameTimeManager == null) return false;
        App.GameTimeManager.JumpTo(day, slot);
        return true;
    }

    // ---------- 4. Routes / Events / Conditions ----------
    public static bool JumpToEvent(string eventId)
    {
        if (App?.StoryManager == null || string.IsNullOrWhiteSpace(eventId)) return false;
        App.StoryManager.UpdateCurrentStoryModelByEventId(eventId.Trim());
        return true;
    }

    public static bool AddCondition(string conditionId)
    {
        if (App?.StoryManager == null || string.IsNullOrWhiteSpace(conditionId)) return false;
        App.StoryManager.AddCompletedConditionId(conditionId.Trim());
        return true;
    }

    // ---------- 5. Items + Skills ----------
    public static int GiveAllItems(int countEach = 1)
    {
        var gm = App?.GameManager;
        if (gm?.ItemList == null) return -1;
        int n = 0;
        foreach (var item in gm.ItemList)
        {
            if (item == null || string.IsNullOrEmpty(item.ItemId)) continue;
            for (int i = 0; i < countEach; i++)
                if (gm.AddItem(item.ItemId)) n++;
        }
        return n;
    }

    public static int LearnAllSkills()
    {
        var app = App;
        if (app?.SkillManager == null || app.GameManager == null || app.StoryManager == null)
            return -1;

        int needGold = SafeMaxGold - app.GameManager.CurrentGold;
        if (needGold > 0) app.GameManager.UpdateGold(needGold);

        foreach (var s in app.SkillManager.Skills)
        {
            if (s?.RequireConditionIds == null) continue;
            foreach (var c in s.RequireConditionIds)
            {
                if (string.IsNullOrEmpty(c)) continue;
                // Handle dynamic condition prefixes properly (matches PPStoryManager.HasCompletedConditionId).
                if (c.StartsWith("item_"))
                {
                    if (!app.GameManager.HasItemInBag(c)) app.GameManager.AddItem(c);
                }
                else if (c.StartsWith("work_"))
                {
                    if (app.GameManager.CurrentWorkState != PPWorkState.Boss)
                        app.GameManager.AddWorkPerformance(999999);
                }
                else if (c.StartsWith("Key_"))
                {
                    if (app.KeywordManager != null && !app.KeywordManager.HasCompletedKeyId(c))
                        app.KeywordManager.AddKeyword(c, notify: false);
                }
                else
                {
                    app.StoryManager.AddCompletedConditionId(c);
                }
            }
        }

        int guard = 0;
        while (!app.SkillManager.AreAllSkillsLearned() && guard++ < 60)
        {
            bool learnedAny = false;
            foreach (var s in app.SkillManager.Skills)
            {
                if (s != null && app.SkillManager.CanLearn(s.SkillId))
                {
                    if (app.SkillManager.Learn(s.SkillId)) learnedAny = true;
                }
            }
            if (!learnedAny) break;
        }
        app.SkillManager.UnlockAllSkillsLearnedGalleries();
        return app.SkillManager.LearnedSkillIds.Count;
    }

    // ---------- 6. Dialogue fast-forward + speed ----------
    public static bool SetFastDialogue(bool on)
    {
        if (Core == null) return false;
        Core.SetDialoguePlaybackMode(on ? DialoguePlaybackMode.Fast : DialoguePlaybackMode.Manual);
        return true;
    }
    public static bool SetAutoDialogue(bool on)
    {
        if (Core == null) return false;
        Core.SetDialoguePlaybackMode(on ? DialoguePlaybackMode.Auto : DialoguePlaybackMode.Manual);
        return true;
    }
    public static bool SetGameSpeed(bool on, float scale)
    {
        if (Core == null) return false;
        Core.SetGameSpeedCheat(on, scale);
        return true;
    }
    public static bool SetStorySpeed(bool on, float scale)
    {
        if (Core == null) return false;
        Core.SetStorySpeedCheat(on, scale);
        return true;
    }
    public static bool SkipCurrentStory()
    {
        var app = App;
        if (app == null || !app.CanSkipCurrentStory) return false;
        app.SkipCurrentStory();
        return true;
    }

    // ---------- 7. Save export / import ----------
    public static bool ExportSaveToClipboard(out string err)
    {
        err = "";
        try
        {
            var slm = App?.SaveLoadManager;
            if (slm == null) { err = "Cần vào trong game (không ở menu chính)."; return false; }
            var data = slm.CaptureSnapshot();
            if (data == null) { err = "Chưa có dữ liệu save để xuất."; return false; }
            GUIUtility.systemCopyBuffer = PPProgressSnapshotSerializer.ToJson(data);
            return true;
        }
        catch (Exception e) { err = e.Message; return false; }
    }

    public static bool ImportSaveFromClipboard(out string err)
    {
        err = "";
        try
        {
            var app = App;
            if (app?.SaveLoadManager == null) { err = "Cần vào trong game (không ở menu chính)."; return false; }
            if (app.IsDialogueRunning || !app.CanReloadGameplayScene)
            { err = "Không thể nạp save khi đang hội thoại hoặc chuyển cảnh."; return false; }
            var raw = GUIUtility.systemCopyBuffer;
            if (string.IsNullOrWhiteSpace(raw)) { err = "Clipboard đang trống."; return false; }
            var data = PPProgressSnapshotSerializer.FromJson(raw);
            if (data == null) { err = "Nội dung clipboard không phải save hợp lệ."; return false; }
            if (string.IsNullOrEmpty(data.SaveGameVersion)) data.SaveGameVersion = Application.version;
            app.SaveLoadManager.ApplySnapshot(data);
            app.ReloadGameplayScene();
            return true;
        }
        catch (Exception e) { err = e.Message; return false; }
    }
}
}
