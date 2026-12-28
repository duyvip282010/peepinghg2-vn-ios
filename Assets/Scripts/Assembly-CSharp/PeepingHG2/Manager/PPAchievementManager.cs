using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using PeepingHG2.Steam;

namespace PeepingHG2.Manager
{
	public class PPAchievementManager : PPMangerBase
	{
		public const string ACH_RANK_TRAINEE = "ACH_RANK_TRAINEE";

		public const string ACH_RANK_EMPLOYEE = "ACH_RANK_EMPLOYEE";

		public const string ACH_RANK_MANAGER = "ACH_RANK_MANAGER";

		public const string ACH_RANK_BOSS = "ACH_RANK_BOSS";

		public const string ACH_HANDSOAP_USED = "ACH_HANDSOAP_USED";

		public const string ACH_ALL_PANTIES_COLLECTED = "ACH_ALL_PANTIES_COLLECTED";

		public const string ACH_ALL_SOCKS_COLLECTED = "ACH_ALL_SOCKS_COLLECTED";

		public const string ACH_ALL_BRAS_COLLECTED = "ACH_ALL_BRAS_COLLECTED";

		public const string ACH_ALL_BUTT_PICS_SOLD = "ACH_ALL_BUTT_PICS_SOLD";

		public const string ACH_LET_ME_DO_IT_FOR_U = "ACH_LET_ME_DO_IT_FOR_U";

		public const string ACH_IORI_ROOM_ENTERED = "ACH_IORI_ROOM_ENTERED";

		public const string ACH_IORI_TOY = "ACH_IORI_TOY";

		public const string ACH_ANN_ROOM_ENTERED = "ACH_ANN_ROOM_ENTERED";

		public const string ACH_ANN_TOY = "ACH_ANN_TOY";

		public const string ACH_RIN_ROOM_ENTERED = "ACH_RIN_ROOM_ENTERED";

		public const string ACH_RIN_TOY = "ACH_RIN_TOY";

		public const string ACH_HIMARI_ROOM_ENTERED = "ACH_HIMARI_ROOM_ENTERED";

		public const string ACH_HIMARI_TOY = "ACH_HIMARI_TOY";

		public const string ACH_ALL_SKILLS_LEARNED = "ACH_ALL_SKILLS_LEARNED";

		public const string ACH_ALL_CLUB_ITEMS_PURCHASED = "ACH_ALL_CLUB_ITEMS_PURCHASED";

		public const string ACH_ALL_IORI_CG_UNLOCKED = "ACH_ALL_IORI_CG_UNLOCKED";

		public const string ACH_ALL_ANN_CG_UNLOCKED = "ACH_ALL_ANN_CG_UNLOCKED";

		public const string ACH_ALL_RIN_CG_UNLOCKED = "ACH_ALL_RIN_CG_UNLOCKED";

		public const string ACH_ALL_HIMARI_CG_UNLOCKED = "ACH_ALL_HIMARI_CG_UNLOCKED";

		public const string ACH_ALL_CG_UNLOCKED = "ACH_ALL_CG_UNLOCKED";

		public const string ACH_ALL_SPRITES_UNLOCKED = "ACH_ALL_SPRITES_UNLOCKED";

		public const string STAT_PANTIES = "STAT_PANTIES";

		public const string STAT_SOCKS = "STAT_SOCKS";

		public const string STAT_BRAS = "STAT_BRAS";

		public const string STAT_BUTT_PICS_SOLD = "STAT_BUTT_PICS_SOLD";

		public const string STAT_SKILLS = "STAT_SKILLS";

		public const string STAT_CLUB_ITEMS = "STAT_CLUB_ITEMS";

		public const string STAT_CG_IORI = "STAT_CG_IORI";

		public const string STAT_CG_ANN = "STAT_CG_ANN";

		public const string STAT_CG_RIN = "STAT_CG_RIN";

		public const string STAT_CG_HIMARI = "STAT_CG_HIMARI";

		public const string STAT_CG_ALL = "STAT_CG_ALL";

		public const string STAT_SPRITES = "STAT_SPRITES";

		public static readonly string[] AllAchievementIds = new string[26]
		{
			"ACH_RANK_TRAINEE", "ACH_RANK_EMPLOYEE", "ACH_RANK_MANAGER", "ACH_RANK_BOSS", "ACH_HANDSOAP_USED", "ACH_ALL_PANTIES_COLLECTED", "ACH_ALL_SOCKS_COLLECTED", "ACH_ALL_BRAS_COLLECTED", "ACH_ALL_BUTT_PICS_SOLD", "ACH_LET_ME_DO_IT_FOR_U",
			"ACH_IORI_ROOM_ENTERED", "ACH_IORI_TOY", "ACH_ANN_ROOM_ENTERED", "ACH_ANN_TOY", "ACH_RIN_ROOM_ENTERED", "ACH_RIN_TOY", "ACH_HIMARI_ROOM_ENTERED", "ACH_HIMARI_TOY", "ACH_ALL_SKILLS_LEARNED", "ACH_ALL_CLUB_ITEMS_PURCHASED",
			"ACH_ALL_IORI_CG_UNLOCKED", "ACH_ALL_ANN_CG_UNLOCKED", "ACH_ALL_RIN_CG_UNLOCKED", "ACH_ALL_HIMARI_CG_UNLOCKED", "ACH_ALL_CG_UNLOCKED", "ACH_ALL_SPRITES_UNLOCKED"
		};

		private const string CONDITION_HANDSOAP = "weekly_touch_handsoap";

		private const string CONDITION_PREFIX_STORY_UNLOCK = "achv_";

		private static readonly string[] s_ButtPicSoldConditions = new string[4] { "sale_IoriButtPic", "sale_AnnButtPic", "sale_RinButtPic", "sale_HimariButtPic" };

		private const string ACTOR_IORI = "IoriSato";

		private const string ACTOR_ANN = "AnnShimizu";

		private const string ACTOR_RIN = "RinNakano";

		private const string ACTOR_HIMARI = "HimariKimura";

		private static readonly (PPWorkState State, string Achievement)[] s_WorkStateAchievements = new (PPWorkState, string)[3]
		{
			(PPWorkState.Staff, "ACH_RANK_EMPLOYEE"),
			(PPWorkState.Manager, "ACH_RANK_MANAGER"),
			(PPWorkState.Boss, "ACH_RANK_BOSS")
		};

		private static readonly (PPLocationType Location, string Achievement)[] s_RoomAchievements = new (PPLocationType, string)[4]
		{
			(PPLocationType.F4_Room_Iori, "ACH_IORI_ROOM_ENTERED"),
			(PPLocationType.F4_Room_Ann, "ACH_ANN_ROOM_ENTERED"),
			(PPLocationType.F4_Room_Rin, "ACH_RIN_ROOM_ENTERED"),
			(PPLocationType.F4_Room_Manager, "ACH_HIMARI_ROOM_ENTERED")
		};

		private static readonly (string Keyword, string Achievement)[] s_ToyAchievements = new (string, string)[4]
		{
			("Key_IoriToy", "ACH_IORI_TOY"),
			("Key_AnnToy", "ACH_ANN_TOY"),
			("Key_RinToy", "ACH_RIN_TOY"),
			("Key_HimariToy", "ACH_HIMARI_TOY")
		};

		private static readonly (string Actor, string Stat, string Achievement)[] s_UnderwearAchievements = new (string, string, string)[3]
		{
			("IoriSato", "STAT_PANTIES", "ACH_ALL_PANTIES_COLLECTED"),
			("RinNakano", "STAT_SOCKS", "ACH_ALL_SOCKS_COLLECTED"),
			("HimariKimura", "STAT_BRAS", "ACH_ALL_BRAS_COLLECTED")
		};

		private static readonly (string Actor, string Stat, string Achievement)[] s_ActorCgAchievements = new (string, string, string)[4]
		{
			("IoriSato", "STAT_CG_IORI", "ACH_ALL_IORI_CG_UNLOCKED"),
			("AnnShimizu", "STAT_CG_ANN", "ACH_ALL_ANN_CG_UNLOCKED"),
			("RinNakano", "STAT_CG_RIN", "ACH_ALL_RIN_CG_UNLOCKED"),
			("HimariKimura", "STAT_CG_HIMARI", "ACH_ALL_HIMARI_CG_UNLOCKED")
		};

		private readonly IAchievementService m_Service;

		private readonly PPAchievementMeta m_Meta;

		private readonly PPSkillTreeMeta m_SkillTreeMeta;

		private bool m_Ready;

		private bool m_Subscribed;

		private bool IsActive
		{
			get
			{
				if (m_Ready && m_Service != null)
				{
					return m_Service.IsAvailable;
				}
				return false;
			}
		}

		public static PPAchievementManager Create(IAchievementService service, PPAchievementMeta meta, PPSkillTreeMeta skillTreeMeta)
		{
			if (meta == null)
			{
				PPLog.Warning("[Achievement] PPSceneFinder 沒有指定成就設定（achievement_meta），畫廊類成就不會判定");
			}
			return new PPAchievementManager(service, meta, skillTreeMeta);
		}

		private PPAchievementManager(IAchievementService service, PPAchievementMeta meta, PPSkillTreeMeta skillTreeMeta)
		{
			m_Service = service;
			m_Meta = meta;
			m_SkillTreeMeta = skillTreeMeta;
		}

		public void SubscribeEvents()
		{
			if (!m_Subscribed)
			{
				m_Subscribed = true;
				m_GameManager.GameModel.OnWorkStateChanged += EvaluateWorkState;
				m_GameManager.GameModel.OnLocationFirstVisited += HandleLocationFirstVisited;
				m_GameManager.UnderwearModel.OnUnderwearCollected += HandleUnderwearCollected;
				m_GameManager.OnItemListUpdated += EvaluateShop;
				m_StoryManager.OnConditionIdChangedWithId += HandleConditionIdChanged;
				m_KeywordManager.OnKeywordUpdated += EvaluateToys;
				m_MainApplication.SkillManager.OnLearnedSkillsUpdated += EvaluateSkills;
				SaveService_Gallery gallerySave = Singleton<PPRootApplication>.Instance.GallerySave;
				if (gallerySave != null)
				{
					gallerySave.OnGalleryUpdated += EvaluateGallery;
				}
			}
		}

		public void UnsubscribeEvents()
		{
			if (!m_Subscribed)
			{
				return;
			}
			m_Subscribed = false;
			PPMainApplication mainApplication = m_MainApplication;
			if (mainApplication != null)
			{
				if (mainApplication.GameManager != null)
				{
					mainApplication.GameManager.GameModel.OnWorkStateChanged -= EvaluateWorkState;
					mainApplication.GameManager.GameModel.OnLocationFirstVisited -= HandleLocationFirstVisited;
					mainApplication.GameManager.UnderwearModel.OnUnderwearCollected -= HandleUnderwearCollected;
					mainApplication.GameManager.OnItemListUpdated -= EvaluateShop;
				}
				if (mainApplication.StoryManager != null)
				{
					mainApplication.StoryManager.OnConditionIdChangedWithId -= HandleConditionIdChanged;
				}
				if (mainApplication.KeywordManager != null)
				{
					mainApplication.KeywordManager.OnKeywordUpdated -= EvaluateToys;
				}
				if (mainApplication.SkillManager != null)
				{
					mainApplication.SkillManager.OnLearnedSkillsUpdated -= EvaluateSkills;
				}
			}
			SaveService_Gallery saveService_Gallery = ((Singleton<PPRootApplication>.Instance != null) ? Singleton<PPRootApplication>.Instance.GallerySave : null);
			if (saveService_Gallery != null)
			{
				saveService_Gallery.OnGalleryUpdated -= EvaluateGallery;
			}
		}

		public void SetNotReady()
		{
			m_Ready = false;
		}

		public void SetReadyAndEvaluateAll()
		{
			m_Ready = true;
			EvaluateAll();
		}

		public void NotifyContractSigned()
		{
			if (IsActive)
			{
				m_Service.Unlock("ACH_RANK_TRAINEE");
			}
		}

		public void UnlockFromStory(string apiName)
		{
			if (string.IsNullOrEmpty(apiName))
			{
				PPLog.Warning("[Achievement] 「解鎖成就」節點沒有選成就");
				return;
			}
			if (!AllAchievementIds.Contains(apiName))
			{
				PPLog.Warning("[Achievement] 「解鎖成就」節點的成就不存在：" + apiName);
				return;
			}
			m_StoryManager.SeedCompletedConditionIds(new string[1] { "achv_" + apiName });
			if (IsActive)
			{
				m_Service.Unlock(apiName);
			}
		}

		private void EvaluateAll()
		{
			if (IsActive)
			{
				if (!string.IsNullOrEmpty(m_GameManager.PlayerName))
				{
					m_Service.Unlock("ACH_RANK_TRAINEE");
				}
				EvaluateWorkState();
				EvaluateHandSoap();
				EvaluateUnderwear();
				EvaluateButtPics();
				EvaluateRooms();
				EvaluateToys();
				EvaluateSkills();
				EvaluateShop();
				EvaluateGallery();
				EvaluateStoryUnlocks();
			}
		}

		private void EvaluateStoryUnlocks()
		{
			string[] allAchievementIds = AllAchievementIds;
			foreach (string text in allAchievementIds)
			{
				if (m_StoryManager.HasCompletedConditionId("achv_" + text))
				{
					m_Service.Unlock(text);
				}
			}
		}

		private void EvaluateWorkState()
		{
			if (!IsActive)
			{
				return;
			}
			PPWorkState currentWorkState = m_GameManager.CurrentWorkState;
			(PPWorkState, string)[] array = s_WorkStateAchievements;
			for (int i = 0; i < array.Length; i++)
			{
				var (pPWorkState, apiName) = array[i];
				if (currentWorkState >= pPWorkState)
				{
					m_Service.Unlock(apiName);
				}
			}
		}

		private void EvaluateHandSoap()
		{
			if (IsActive && m_StoryManager.HasCompletedConditionId("weekly_touch_handsoap"))
			{
				m_Service.Unlock("ACH_HANDSOAP_USED");
			}
		}

		private void EvaluateUnderwear()
		{
			if (IsActive)
			{
				PPUnderwearModel underwearModel = m_GameManager.UnderwearModel;
				(string, string, string)[] array = s_UnderwearAchievements;
				for (int i = 0; i < array.Length; i++)
				{
					(string, string, string) tuple = array[i];
					string item = tuple.Item1;
					string item2 = tuple.Item2;
					string item3 = tuple.Item3;
					IReadOnlyList<string> allUnderwearIds = underwearModel.GetAllUnderwearIds(item);
					ReportProgress(item2, item3, Enumerable.Count(allUnderwearIds, underwearModel.HasCollected), allUnderwearIds.Count);
				}
			}
		}

		private void EvaluateButtPics()
		{
			if (IsActive)
			{
				int count = s_ButtPicSoldConditions.Count(m_StoryManager.HasCompletedConditionId);
				ReportProgress("STAT_BUTT_PICS_SOLD", "ACH_ALL_BUTT_PICS_SOLD", count, s_ButtPicSoldConditions.Length);
			}
		}

		private void EvaluateRooms()
		{
			if (!IsActive)
			{
				return;
			}
			PPGameModel gameModel = m_GameManager.GameModel;
			(PPLocationType, string)[] array = s_RoomAchievements;
			for (int i = 0; i < array.Length; i++)
			{
				var (locationType, apiName) = array[i];
				if (gameModel.HasVisited(locationType))
				{
					m_Service.Unlock(apiName);
				}
			}
		}

		private void EvaluateToys()
		{
			if (!IsActive)
			{
				return;
			}
			(string, string)[] array = s_ToyAchievements;
			for (int i = 0; i < array.Length; i++)
			{
				var (keyword, apiName) = array[i];
				if (m_KeywordManager.HasCompletedKeyId(keyword))
				{
					m_Service.Unlock(apiName);
				}
			}
		}

		private void EvaluateSkills()
		{
			if (IsActive && !(m_SkillTreeMeta == null) && m_SkillTreeMeta.Skills != null)
			{
				PPSkillManager skillManager = m_MainApplication.SkillManager;
				List<string> list = (from s in m_SkillTreeMeta.Skills
					where s != null && !string.IsNullOrEmpty(s.SkillId)
					select s.SkillId).ToList();
				ReportProgress("STAT_SKILLS", "ACH_ALL_SKILLS_LEARNED", Enumerable.Count(list, skillManager.IsLearned), list.Count);
			}
		}

		private void EvaluateShop()
		{
			if (IsActive)
			{
				List<PPItemModel> shopItemList = m_GameManager.GetShopItemList();
				ReportProgress("STAT_CLUB_ITEMS", "ACH_ALL_CLUB_ITEMS_PURCHASED", Enumerable.Count(shopItemList, (PPItemModel item) => item.SoldNumber > 0), shopItemList.Count);
			}
		}

		private void EvaluateGallery()
		{
			if (!IsActive || m_Meta == null)
			{
				return;
			}
			SaveService_Gallery gallerySave = Singleton<PPRootApplication>.Instance.GallerySave;
			if (gallerySave != null)
			{
				(string, string, string)[] array = s_ActorCgAchievements;
				for (int i = 0; i < array.Length; i++)
				{
					(string, string, string) tuple = array[i];
					string item = tuple.Item1;
					string item2 = tuple.Item2;
					string item3 = tuple.Item3;
					IReadOnlyList<string> cgIds = m_Meta.GetCgIds(item);
					ReportProgress(item2, item3, Enumerable.Count(cgIds, gallerySave.IsUnlocked), cgIds.Count);
				}
				ReportProgress("STAT_CG_ALL", "ACH_ALL_CG_UNLOCKED", Enumerable.Count(m_Meta.AllCgIds, gallerySave.IsUnlocked), m_Meta.AllCgIds.Count);
				ReportProgress("STAT_SPRITES", "ACH_ALL_SPRITES_UNLOCKED", Enumerable.Count(m_Meta.SpriteIds, gallerySave.IsUnlocked), m_Meta.SpriteIds.Count);
			}
		}

		private void ReportProgress(string stat, string achievement, int count, int total)
		{
			if (total > 0)
			{
				m_Service.SetProgress(stat, count);
				if (count >= total)
				{
					m_Service.Unlock(achievement);
				}
			}
		}

		private void HandleLocationFirstVisited(PPLocationType location)
		{
			EvaluateRooms();
		}

		private void HandleUnderwearCollected(string itemId)
		{
			EvaluateUnderwear();
		}

		private void HandleConditionIdChanged(string conditionId)
		{
			if (!string.IsNullOrEmpty(conditionId))
			{
				if (conditionId == "weekly_touch_handsoap")
				{
					EvaluateHandSoap();
				}
				else if (s_ButtPicSoldConditions.Contains(conditionId))
				{
					EvaluateButtPics();
				}
			}
		}
	}
}
