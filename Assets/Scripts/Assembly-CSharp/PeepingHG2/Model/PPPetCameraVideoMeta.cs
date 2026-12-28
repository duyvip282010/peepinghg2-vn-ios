using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPPetCameraVideoMeta
	{
		[Tooltip("影片唯一識別碼（用於已觀看紀錄存檔）。")]
		public string Id;

		[Tooltip("影片標題（顯示用，交由 UI 呈現）。")]
		public LocalizedString Title;

		[Tooltip("時間戳的格式化字串 table entry。佔位符：{0}=年 {1}=月 {2}=日 {3}=時 {4}=分 {5}=秒，例如：【{0}年 {1}月 {2}日 {3:00}時 {4:00}分】")]
		public LocalizedString TimestampEntry;

		[Tooltip("錄影時間戳（帶入上方格式化字串）。")]
		public PPPetCameraTimestamp Timestamp;

		[Tooltip("影片縮圖。")]
		public Sprite Thumbnail;

		[Tooltip("解鎖條件 ConditionId 清單，全部成立才解鎖（AND）。由 StoryManager.HasCompletedConditionId 判定；空白列略過。")]
		[PPConditionIdDropdown]
		public List<string> UnlockConditionIds = new List<string>();

		[Tooltip("解鎖所需關鍵字清單，全部已獲得才解鎖（AND），且要與上方條件同時成立。空白列略過；兩個清單都空＝預設解鎖。")]
		public List<PPKeywordId> RequiredKeywords = new List<PPKeywordId>();

		[Tooltip("播放來源（格式未定案，先以占位框架保留）。")]
		public PPPetCameraVideoSource Source;

		[Tooltip("影片上跟著畫面移動、可點擊蒐集的關鍵字軌跡（選填）。用「窺視/寵物攝影機/關鍵字軌跡標註」在 Play 模式中標註。")]
		public List<PPPetCameraKeywordTrack> KeywordTracks = new List<PPPetCameraKeywordTrack>();

		[Tooltip("玩家按下播放的瞬間觸發的劇情 trigger_id（選填）。有劇情可演時先演對話、影片停在當格，對話結束後自動播放；沒有就直接播放。\n只演一次請在劇情表該列的 next_condition_ids 與 skip_condition_ids 填同一個 condition。\n只有寵物攝影機會觸發；大樓監視器頁面忽略此欄（它開著時開頁的對話樹還在跑）。")]
		public PPTriggerId StoryTriggerId = new PPTriggerId();
	}
}
