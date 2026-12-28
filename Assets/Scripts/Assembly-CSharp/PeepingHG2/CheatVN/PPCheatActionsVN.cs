// PeepingHG2 VN iOS — cheat actions (waves 1-7)
// All calls go through the game's own public APIs found in decompiled C#.
// No auto-submit: every action runs only from a tap in PPCheatMenuVN.
using System;
using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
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

    // ---------- Wave 1: Gallery / CG / recollection ----------
    // Single unlock store: SaveService_Gallery.UnlockedGalleryIds.
    // All IDs are reachable anywhere via PPSceneFinder.AchievementMeta
    // (AllCgIds + SpriteIds, auto-generated from gallery_stories_meta),
    // so this works from gameplay/main menu, not only the gallery scene.
    public static int UnlockAllGallery(bool markViewed = true)
    {
        var save = Singleton<PPRootApplication>.Instance?.GallerySave;
        var meta = Finder?.AchievementMeta;
        if (save == null || meta == null) return -1;

        var ids = new HashSet<string>();
        foreach (var id in meta.AllCgIds) if (!string.IsNullOrEmpty(id)) ids.Add(id);
        foreach (var id in meta.SpriteIds) if (!string.IsNullOrEmpty(id)) ids.Add(id);
        foreach (var g in meta.CgIdsByActor)
            if (g?.CgIds != null)
                foreach (var id in g.CgIds) if (!string.IsNullOrEmpty(id)) ids.Add(id);
        if (Finder.DesignConfig?.AllSkillsLearnedGalleryIds != null)
            foreach (var id in Finder.DesignConfig.AllSkillsLearnedGalleryIds)
                if (!string.IsNullOrEmpty(id)) ids.Add(id);

        SnapshotGalleryOnce(save); // reversible: keep pre-cheat state
        var data = save.GetRecordData();
        if (markViewed)
            foreach (var id in ids)
                if (!data.ViewedGalleryIds.Contains(id)) data.ViewedGalleryIds.Add(id);
        int before = data.UnlockedGalleryIds.Count;
        save.UnlockGalleries(ids); // dedups, saves, fires OnGalleryUpdated
        save.Save();
        return data.UnlockedGalleryIds.Count - before;
    }

    private const string GallerySnapshotKey = "cheatvn_gallery_snapshot";
    private static void SnapshotGalleryOnce(SaveService_Gallery save)
    {
        if (PlayerPrefs.HasKey(GallerySnapshotKey)) return;
        var d = save.GetRecordData();
        PlayerPrefs.SetString(GallerySnapshotKey,
            string.Join("\n", d.UnlockedGalleryIds) + "\u0001" + string.Join("\n", d.ViewedGalleryIds));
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
        return true;
    }
    private static List<string> SplitLines(string s) =>
        string.IsNullOrEmpty(s) ? new List<string>()
        : s.Split('\n').Where(x => !string.IsNullOrEmpty(x)).ToList();

    // ---------- Wave 2: Max money / rank / per-character values ----------
    // No affection stat exists. Per-character progression =
    // CharacterHornyValues (unbounded dict, display max 100),
    // Rin shame value 0-100, cloze-note favorability (derived).
    public static void MaxMoneyAndRank()
    {
        var gm = App?.GameManager; if (gm == null) return;
        gm.UpdateGold(999999);
        gm.AddWorkPerformance(999999); // PromoteIfReached -> Boss, fires events
    }

    public static void MaxCharacterValues()
    {
        var gm = App?.GameManager; if (gm == null) return;
        foreach (var actor in ActorIds)
        {
            int cur = gm.GetHornyValue(actor);
            if (cur < 100) gm.AddHornyValue(actor, 100 - cur);
        }
        App.KeywordManager?.SetShameValue(0); // Rin, clamped 0-100 by game
    }

    public static int UnlockAllKeywords()
    {
        var km = App?.KeywordManager; if (km?.KeywordsDic == null) return -1;
        int n = 0;
        foreach (var id in km.KeywordsDic.Keys.ToList())
            if (!km.HasCompletedKeyId(id)) { km.AddKeyword(id, notify: false); n++; }
        return n;
    }

    // ---------- Wave 3: Time — no day counter, weekday cycles Mon-Sun ----------
    // No energy/action points exist; time slots are the only economy.
    public static bool AdvanceSlot() => App?.GameTimeManager?.AdvanceTime(ignoreGate: true) ?? false;
    public static bool AdvanceDay() => App?.GameTimeManager?.AdvanceWeekday(ignoreGate: true) ?? false;
    public static void JumpTo(PPWeekday day, PPTimeOfDay slot) =>
        App?.GameTimeManager?.JumpTo(day, slot);

    // ---------- Wave 4: Routes / endings ----------
    // No ending system in code: 4 parallel routes (Main/Iori/Rin/Himari)
    // gated by event/condition IDs. Blindly adding ALL conditions is
    // unsafe (satisfies SkipConditions -> stories permanently skipped),
    // so this wave = targeted event jump only, chosen by the player.
    public static void JumpToEvent(string eventId)
    {
        if (string.IsNullOrWhiteSpace(eventId)) return;
        App?.StoryManager?.UpdateCurrentStoryModelByEventId(eventId.Trim());
    }
    public static void AddCondition(string conditionId)
    {
        if (string.IsNullOrWhiteSpace(conditionId)) return;
        App?.StoryManager?.AddCompletedConditionId(conditionId.Trim());
    }

    // ---------- Wave 5: Items + skills ----------
    public static int GiveAllItems(int countEach = 1)
    {
        var gm = App?.GameManager; if (gm?.ItemList == null) return -1;
        int n = 0;
        foreach (var item in gm.ItemList)
            for (int i = 0; i < countEach; i++)
                if (gm.AddItem(item.ItemId)) n++; // bypasses price/rank/sold-out
        return n;
    }

    public static int LearnAllSkills()
    {
        var app = App; if (app?.SkillManager == null) return -1;
        app.GameManager.UpdateGold(999999);
        foreach (var s in app.SkillManager.Skills)
            if (s.RequireConditionIds != null)
                foreach (var c in s.RequireConditionIds)
                    app.StoryManager.AddCompletedConditionId(c);
        int guard = 0;
        while (!app.SkillManager.AreAllSkillsLearned() && guard++ < 50)
            foreach (var s in app.SkillManager.Skills)
                if (app.SkillManager.CanLearn(s.SkillId))
                    app.SkillManager.Learn(s.SkillId); // keeps condition/gallery side effects
        return app.SkillManager.LearnedSkillIds.Count;
    }

    // ---------- Wave 6: Dialogue fast-forward + game speed ----------
    // Built-in: DialoguePlaybackMode.Fast = 4x typewriter, 0.1s/line,
    // applies to unread lines too, options still stop for choice.
    // Speed cheat 1-12x stacks via Time.timeScale; applier is
    // PPCheatCodeListener.UpdateSpeedCheat gated by EnableInGameCheat,
    // so the iOS build must keep that component alive (see notes).
    public static void SetFastDialogue(bool on) =>
        Core?.SetDialoguePlaybackMode(on ? DialoguePlaybackMode.Fast : DialoguePlaybackMode.Manual);
    public static void SetAutoDialogue(bool on) =>
        Core?.SetDialoguePlaybackMode(on ? DialoguePlaybackMode.Auto : DialoguePlaybackMode.Manual);
    public static void SetGameSpeed(bool on, float scale) => Core?.SetGameSpeedCheat(on, scale);
    public static void SetStorySpeed(bool on, float scale) => Core?.SetStorySpeedCheat(on, scale);
    public static bool SkipCurrentStory()
    {
        var app = App;
        if (app == null || !app.CanSkipCurrentStory) return false; // monitor stories only in vanilla
        app.SkipCurrentStory();
        return true;
    }

    // ---------- Wave 7: Export / import save via clipboard ----------
    // JSON-native: PPProgressSnapshotSerializer + ApplySnapshot already exist.
    public static bool ExportSaveToClipboard()
    {
        var slm = App?.SaveLoadManager; if (slm == null) return false;
        var data = slm.CaptureSnapshot();
        if (data == null) return false;
        GUIUtility.systemCopyBuffer = PPProgressSnapshotSerializer.ToJson(data);
        return true;
    }

    public static bool ImportSaveFromClipboard()
    {
        var app = App; if (app?.SaveLoadManager == null) return false;
        if (app.IsDialogueRunning || !app.CanReloadGameplayScene) return false;
        var data = PPProgressSnapshotSerializer.FromJson(GUIUtility.systemCopyBuffer);
        if (data == null) return false;
        // Validator deletes pre-1.0.0 saves; stamp current version.
        if (string.IsNullOrEmpty(data.SaveGameVersion)) data.SaveGameVersion = "1.0.0";
        app.SaveLoadManager.ApplySnapshot(data);
        app.ReloadGameplayScene();
        return true;
    }
}
}
