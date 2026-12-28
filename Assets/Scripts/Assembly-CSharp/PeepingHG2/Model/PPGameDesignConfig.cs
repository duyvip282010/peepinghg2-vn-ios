using System.Collections.Generic;
using FMODUnity;
using LuXuan.UI;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "game_design_config", menuName = "PeepingHG2/設計設定 (Game Design Config)")]
	public class PPGameDesignConfig : ScriptableObject
	{
		[Header("技能商店啟用")]
		[Tooltip("開啟技能商店。關閉時：劇情節點 PPNode_ShowPageView 選「技能商店」會什麼都不做、直接結束節點，劇情照常推進。其他入口不受影響。")]
		public bool EnableSkillShop = true;

		[Header("技能樹全部學完的條件")]
		[Tooltip("skill_tree_meta 裡所有技能都學會時發的劇情 Condition id（PPSkillManager：學會最後一個技能時發；讀檔時若已全學完會靜默補回）。留空＝不發。不要用 scenario_／weekly_ 前綴，會被時間推進清掉。")]
		public string AllSkillsLearnedConditionId = "skill_all_learned";

		[Tooltip("上面的條件成立時解鎖的畫廊項目 ID（gallery_stories_meta 的 Entries）。學會最後一個技能當下解鎖，讀檔時條件已成立的存檔也會補解鎖。")]
		public List<string> AllSkillsLearnedGalleryIds = new List<string>();

		[Header("契約頁條款勾選框")]
		[Tooltip("開啟時契約頁前七條條款行首顯示勾選框，沒全勾就按確認只跳提示不簽名。關閉時勾選框全部隱藏、不檢查，回到只看名字有沒有填的原始規格（PPPageView_Contract 開頁時讀取）。")]
		public bool EnableContractAgreeCheckboxes = true;

		[Header("Toast 通知音效")]
		[Tooltip("PPNotificationManager 每發一則 toast（道具獲得／移除、Gallery 解鎖、羞恥值變動）就 PlayOneShot 一次；同物品連續獲得每次事件都播。留空＝不播。")]
		public EventReference ToastSfx;

		[Header("電腦登入過後略過登入")]
		[Tooltip("開啟時，木村樹電腦的門禁系統、有密碼的 NPC 電腦（凜、杏辦公室／房間）只要登入成功過一次，之後開啟就直接略過登入畫面。判斷看登入成功時發的條件（門禁 has_checked_secret_gate、NPC 電腦 prefab 的 _conditionID_hacked；杏的兩台共用 hacked_Ann_Computer，登入一台另一台也略過）。關閉＝每次開都要登入（原行為）。條件不管開關都會照常發，之後再開啟時舊進度也會生效。開啟頁面時讀取。")]
		public bool SkipComputerLoginAfterSuccess;

		[Tooltip("開啟時，NPC 電腦的聊天室密碼鎖解開過一次之後就不再上鎖（目前只有木村樹，條件 unlocked_Itsuki_Messenger，填在 prefab 的 m_ConditionId_MessengerUnlocked）。關閉＝每次開電腦都要重新輸入（原行為）。條件不管開關都會照常發。開啟電腦頁時讀取。")]
		public bool SkipMessengerLockAfterUnlock;

		[Header("加速鞋")]
		[Tooltip("背包裡有加速鞋（item_run）時主角移動速度的倍率，走路動畫播放速度跟著同倍率。2＝加 100%。PPInteractableManager 在背包變動與讀檔時重算，沒鞋子就回 1。")]
		[Min(0.1f)]
		public float RunShoesSpeedMultiplier = 2f;

		[Header("監視器安裝點位")]
		[Tooltip("安裝點位（未安裝的監視器互動區）要在這個劇情 Condition 成立後才看得到、才能互動。留空＝一律可見（舊行為）。PPMonitorManager 在讀檔收尾與每次 OnConditionIdChanged 重算；條件被移除時點位會跟著再度隱藏。不要用 scenario_／weekly_ 前綴，會被時間推進清掉。已安裝與 IsSetUpByDefault 的台不受影響。")]
		public string MonitorInstallPointVisibleConditionId = "monitor_install_unlocked";

		[Header("互動靠近點挑選方式")]
		[Tooltip("滑鼠點擊互動物、且該物件的 PPInteractableArea 有設定多個靠近點（Searchable Points）時，主角要走去哪一個。「離主角最近」＝以主角當下位置比直線距離；「離滑鼠點擊位置最近」＝以點擊的世界座標比直線距離（點物件哪一側就走哪一側）。每次點擊當下讀取，Play 中切換立即生效。只影響滑鼠點擊；鍵盤互動是原地觸發、不走靠近點。挑到的點也會決定物件互動動畫的朝向（StateView 的 UpdateFacingDirection）。")]
		public PPInteractApproachMode InteractApproachMode;

		[Header("CG／立繪載入方式（主遊戲）")]
		[Tooltip("關閉（預設）＝進遊戲場景時把全部 CG 與對話立繪預載進來，載入時間落在轉場黑幕裡，之後顯示不用等，整個場景期間佔著全部的記憶體。開啟＝要顯示時才載入該組 CG／該角色立繪，進場景較快、記憶體較省，但每組第一次顯示會卡一下（CG 依貼圖量約 0.1～0.4 秒、立繪約 0.05 秒）。PPMainApplication 初始化 CG／立繪畫面時讀取，Play 中切換要重新進場景才生效。畫廊固定按需載入，不看這個開關。")]
		public bool LoadSpineOnDemand;

		public const float DefaultInteractReachTolerance = 1f;

		[Header("互動靠近點到達容許距離")]
		[Tooltip("滑鼠點擊互動物、主角走完路之後，離靠近點（Searchable Point）在這個距離內才算走到、才會觸發互動。靠近點隔著牆到不了時，尋路會改走到同一區域內離它最近的位置，這個檢查用來擋掉「走到牆邊就觸發」。單位是世界座標的直線距離。0＝不檢查（舊行為）。只影響有設定靠近點的物件；遠距互動、監視器模式、鍵盤互動、沒設定靠近點的物件都不受影響。調太小會讓靠近點擺在不可走區邊緣的物件點了沒反應。")]
		[Min(0f)]
		public float InteractReachTolerance = 1f;

		[Header("遊戲內修改器")]
		[Tooltip("開啟時，在遊戲主場景按下 ↑ 起 4 秒內依序輸入 ↑↑↓↓←←→→ 會開啟遊戲內修改器（加金錢／加業績／給道具／加關鍵字／加條件／載入進度標籤）；按錯或逾時就重來。關閉＝PPCheatCodeListener 完全不監聽；正式包要不要留這個後門在這裡決定，不用改程式。每幀讀取，Play 中切換立即生效。")]
		public bool EnableInGameCheat = true;

		[Header("LQA 測試工具")]
		[Tooltip("開啟時，在遊戲主場景按 F10 開關 LQA 測試工具（左上角、換時間按鈕下方的小面板：加金幣、三角色嗅診）。與遊戲內修改器各自獨立。關閉＝F10 沒反應、已開的面板會收起。給 LQA 包用，正式包記得關。每幀讀取，Play 中切換立即生效。")]
		public bool EnableLQATestTool;

		[Header("點地面移動特效")]
		[Tooltip("滑鼠點地面、主角開始走路時，在點擊位置播一次點擊特效（PPClickMoveVfx）。點 UI、點互動物件不會播。關閉＝全遊戲都不播。每次點擊讀取，Play 中切換立即生效。")]
		public bool EnableClickMoveVfx = true;

		[Tooltip("勾選時，HCG（單 CG／雙 CG）顯示中不播點擊特效。HCG 期間主角通常已被鎖住、點地面本來就不會走路，這是保險。")]
		public bool HideClickMoveVfxDuringHCG;

		[Header("每日任務優先槽位")]
		[Tooltip("手上每日任務（上限 PPTaskManager.MAX_DAILY_TASKS 個）中，有幾格是「優先槽位」。優先槽位推新任務時，先從挑選池裡「玩家從來沒解過」的任務挑；一個都沒有才照一般規則從整個池挑。一般槽位規則不變。優先槽位不是固定位置，而是手上任務身上的標記：推新任務時，手上（剃除後）帶優先標記的任務少於這個數，這次推送就算優先槽位。0＝關閉（舊行為）。跨日推任務時讀取，Play 中切換下一次推送生效；調小時已標記的任務不會被趕走。")]
		[Range(0f, 5f)]
		public int PriorityDailyTaskSlotCount = 1;

		public const float DefaultBubbleMinDwellTime = 2f;

		[Header("對話泡泡打字機")]
		[Tooltip("泡泡文字全部打完之後，到泡泡開始淡出（或換下一句）之前，至少要停留的秒數。照正常打字速度打完後剩餘時間不夠這個秒數時，DialogueBubbleView 會自動加快打字速度來湊足；時段本身比這個秒數還短就直接整段顯示。時間夠用的泡泡完全不受影響。0＝只保證在消失前打完。Timeline 泡泡軌與 DialogueBubbleConfig 泡泡都適用，每次開始打字時讀取。")]
		[Min(0f)]
		public float BubbleMinDwellTime = 2f;

		[Tooltip("各語系的泡泡打字速度倍率，乘在泡泡 prefab 的 Characters Per Second 上（以繁中為 1）。字元數多的語系要打快一點，同一句話才會在差不多的時間內打完。預設值參照 Netflix 字幕閱讀速度的比例（英文 20、韓文 12、中文 9 字元／秒）；清單裡沒有的語系＝1。")]
		public List<PPBubbleLocaleSpeed> BubbleTypewriterLocaleSpeeds = new List<PPBubbleLocaleSpeed>
		{
			new PPBubbleLocaleSpeed
			{
				LocaleCode = "zh-TW",
				Multiplier = 1f
			},
			new PPBubbleLocaleSpeed
			{
				LocaleCode = "zh-CN",
				Multiplier = 1f
			},
			new PPBubbleLocaleSpeed
			{
				LocaleCode = "en",
				Multiplier = 2.2f
			},
			new PPBubbleLocaleSpeed
			{
				LocaleCode = "ko",
				Multiplier = 1.3f
			},
			new PPBubbleLocaleSpeed
			{
				LocaleCode = "ja",
				Multiplier = 1f
			}
		};

		public const float DefaultBubbleReadingCharactersPerSecond = 12f;

		[Tooltip("玩家閱讀泡泡文字的速度（字／秒），以繁中為基準；其他語系＝這個值 × 上面的語系倍率。Timeline 泡泡軌的 clip 結束時，如果照這個速度還沒讀完，泡泡會多留到讀完才淡出（Timeline 本身的時間不變；同一個角色的下一句開始或 Timeline 結束時會提早收掉）。「窺視/泡泡文字時間檢查」也用這個值判定，視窗上改的就是這一格。數字越小＝泡泡留越久。主對話框的 Auto 模式也用這個值（× 語系倍率）：沒有配音的台詞要顯示到照這個速度讀得完才自動推進。")]
		[Min(0.1f)]
		public float BubbleReadingCharactersPerSecond = 12f;

		public const PPHcgSfxDialogueMuteMode DefaultHcgSfxDialogueMuteMode = PPHcgSfxDialogueMuteMode.WhileDialogueUIShown;

		public const float DefaultHcgSfxDialogueVolumePercent = 25f;

		public const float DefaultHcgSfxDialogueFadeOutSeconds = 0.15f;

		public const float DefaultHcgSfxDialogueHoldSeconds = 0.3f;

		public const float DefaultHcgSfxDialogueFadeInSeconds = 0.6f;

		[Header("HCG 音效讓位給對話")]
		[Tooltip("主對話期間，CG 上 PPSpineSfxBinder 有勾「讓路給對話」的節拍（呻吟、喘氣等人聲）什麼時候壓低音量；沒勾的節拍（摩擦、體液聲）不受影響。「對話框開著就壓低」＝對話框開啟（含開啟動畫、玩家按 Hide 藏框）的整段期間都壓低，沒配音的台詞也一樣；「播放配音時才壓低」＝只在主對話配音播放中壓低，沒配音的台詞照原音量。還在播的音效會淡到壓低後的音量、不會被切斷，期間新觸發的也照常播、一開始就是壓低後的音量。泡泡對話與泡泡配音不算在內。主遊戲與畫廊回放都適用，每幀讀取，Play 中切換立即生效。")]
		public PPHcgSfxDialogueMuteMode HcgSfxDialogueMuteMode = PPHcgSfxDialogueMuteMode.WhileDialogueUIShown;

		[Header("HCG 音效讓路時的音量（%，0＝聽不到）")]
		[Tooltip("讓路期間，有勾「讓路給對話」的節拍剩多少音量。100＝不壓低，0＝完全聽不到。0 的時候音效仍在背景播放，對話結束會從播到的地方淡回來；聽不到的音效不會去壓掉沒讓路的音效（「播放時壓掉其他」）。每幀讀取，Play 中調整立即生效。")]
		[Range(0f, 100f)]
		public float HcgSfxDialogueVolumePercent = 25f;

		[Header("HCG 音效讓路的淡出／等待／淡回秒數")]
		[Tooltip("開始讓路時，從原音量淡到讓路音量要花幾秒。0＝瞬間壓低。")]
		[Min(0f)]
		public float HcgSfxDialogueFadeOutSeconds = 0.15f;

		[Tooltip("對話（配音）結束後，先維持讓路音量幾秒再開始恢復。期間下一句配音開始就繼續壓著，避免句與句之間音量忽大忽小。")]
		[Min(0f)]
		public float HcgSfxDialogueHoldSeconds = 0.3f;

		[Tooltip("等待結束後，從讓路音量淡回原音量要花幾秒。0＝瞬間恢復。")]
		[Min(0f)]
		public float HcgSfxDialogueFadeInSeconds = 0.6f;

		public const float DefaultHcgSfxCloseFadeOutSeconds = 0.5f;

		[Header("HCG 關閉時的音效淡出秒數")]
		[Tooltip("關閉 HCG 畫面（含雙 CG）時，PPSpineSfxBinder 還在播的音效要花幾秒淡出，不分節拍設定。0＝瞬間停掉。只管關閉畫面；直接換成另一個 CG 不套用。Timeline 的音效不受影響。")]
		[Min(0f)]
		public float HcgSfxCloseFadeOutSeconds = 0.5f;

		[Header("關鍵字提示色（流光）")]
		[Tooltip("對話、氣泡、場景、可點擊文字裡還沒蒐集的關鍵字的底色，以及一道從底色往高光色漸變、掃過文字的亮帶與整段呼吸。收完就變回文字原色；滑鼠停在上面時的 hover 色不受影響。四種關鍵字收集器每幀讀取，Play 中調整立即生效。畫廊、主選單沒有這份設定檔，會用程式預設值（TMP_LinkFlowSettings 的欄位預設）；要兩邊一致就把程式預設值一起改。")]
		public TMP_LinkFlowSettings KeywordLinkFlow = new TMP_LinkFlowSettings();

		[Header("影片關鍵字提示色（流光，寵物攝影機）")]
		[Tooltip("寵物攝影機影片上可蒐集關鍵字（例如車牌）的流光，跟上面一般關鍵字是同一套效果、獨立一組參數。影片裡的關鍵字一閃而過，預設比一般關鍵字更亮、更常掃過、呼吸更明顯。每幀讀取，Play 中調整立即生效。")]
		public TMP_LinkFlowSettings KeywordLinkFlow_Video = CreateVideoKeywordLinkFlowDefault();

		public static TMP_LinkFlowSettings CreateVideoKeywordLinkFlowDefault()
		{
			return new TMP_LinkFlowSettings
			{
				IdleColor = new Color32(64, 170, byte.MaxValue, byte.MaxValue),
				OverrideCustomIdleColor = true,
				EnableFlow = true,
				HighlightColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue),
				BandWidth = 3f,
				BandSpacing = 6f,
				Speed = 14f,
				Slant = 0.35f,
				BandStrength = 1f,
				PulseStrength = 0.6f,
				PulseFrequency = 2.5f
			};
		}

		public float GetBubbleTypewriterSpeedMultiplier(string localeCode)
		{
			if (BubbleTypewriterLocaleSpeeds == null || string.IsNullOrEmpty(localeCode))
			{
				return 1f;
			}
			foreach (PPBubbleLocaleSpeed bubbleTypewriterLocaleSpeed in BubbleTypewriterLocaleSpeeds)
			{
				if (bubbleTypewriterLocaleSpeed != null && bubbleTypewriterLocaleSpeed.LocaleCode == localeCode)
				{
					return Mathf.Max(bubbleTypewriterLocaleSpeed.Multiplier, 0.1f);
				}
			}
			return 1f;
		}
	}
}
