using System.Collections.Generic;
using LuXuan.DialogueSystem;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "party_settings", menuName = "PeepingHG2/Party/Party 設定")]
	public class PPPartySettingsMeta : ScriptableObject
	{
		public const string ParticipantAnchorPrefix = "PartyAnchor_";

		public const string DuoAnchorNameA = "DuoAnchor_A";

		public const string DuoAnchorNameB = "DuoAnchor_B";

		[Header("開關")]
		[Tooltip("拿到這個 condition 之後派對磁鐵才會出現在冰箱頁、時間推進才會檢查派對。留空 = 一開始就開放")]
		public string UnlockConditionId = "party_mode_unlocked";

		[Header("開場演出")]
		[Tooltip("切到派對場地後先播的立繪角色（主角）")]
		public DialogueActorId IntroPortraitActor = new DialogueActorId("Protagonist");

		[Tooltip("開場立繪動畫（播一次，播完才顯示派對 UI、開放互動）。留空 = 不播")]
		public string IntroPortraitAnimation = "Intro_Necktie";

		[Tooltip("開場動畫最長等待秒數（動畫異常時的保險，超過就直接進派對）")]
		public float IntroPortraitTimeout = 10f;

		[Header("高潮量表（全域，屬於主角）")]
		[Tooltip("量表最大值")]
		public float GaugeMax = 100f;

		[Tooltip("速度 slider 在最小值時，量表每秒累積量")]
		public float FillRateAtMinSpeed = 4f;

		[Tooltip("速度 slider 在最大值時，量表每秒累積量")]
		public float FillRateAtMaxSpeed = 12f;

		[Header("速度 Slider 對應的 Animator 播放速度")]
		[Tooltip("slider 最小值時的動畫速度倍率")]
		public float AnimSpeedMin = 0.5f;

		[Tooltip("slider 最大值時的動畫速度倍率")]
		public float AnimSpeedMax = 2f;

		[Tooltip("切換互動角色時，slider 重置到對應此倍率的位置（預設 1 倍速）")]
		public float AnimSpeedDefault = 1f;

		[Header("場次定義")]
		public List<PPPartySetting> Parties = new List<PPPartySetting>();

		[Header("角色出場條件")]
		[Tooltip("列在這裡的角色要滿足 condition 才會出現在派對（所有場次共用，派對開始時判斷一次）。沒列的角色一律出場")]
		public List<PPPartyParticipantCondition> ParticipantConditions = new List<PPPartyParticipantCondition>();

		[Header("畫廊解鎖")]
		[Tooltip("派對中這位女角播完高潮時，解鎖對應的畫廊項目與額外項目（跟「解鎖畫廊」節點同一條路，有新解鎖會跳一則通知）")]
		public List<PPPartyGalleryUnlock> GalleryUnlocks = new List<PPPartyGalleryUnlock>();

		public List<string> GetGalleryUnlockIds(string actorId)
		{
			List<string> list = new List<string>();
			if (string.IsNullOrEmpty(actorId))
			{
				return list;
			}
			foreach (PPPartyGalleryUnlock galleryUnlock in GalleryUnlocks)
			{
				if (galleryUnlock == null || galleryUnlock.Actor == null || galleryUnlock.Actor.Id != actorId)
				{
					continue;
				}
				AddUnique(list, galleryUnlock.GalleryId);
				if (galleryUnlock.ExtraGalleryIds == null)
				{
					break;
				}
				foreach (string extraGalleryId in galleryUnlock.ExtraGalleryIds)
				{
					AddUnique(list, extraGalleryId);
				}
				break;
			}
			return list;
		}

		private static void AddUnique(List<string> list, string id)
		{
			if (!string.IsNullOrEmpty(id) && !list.Contains(id))
			{
				list.Add(id);
			}
		}

		public PPPartySetting GetPartySetting(string partyId)
		{
			if (string.IsNullOrEmpty(partyId))
			{
				return null;
			}
			foreach (PPPartySetting party in Parties)
			{
				if (party.PartyId == partyId)
				{
					return party;
				}
			}
			return null;
		}

		public PPPartySetting GetPartySettingByMagnetId(string magnetId)
		{
			if (string.IsNullOrEmpty(magnetId))
			{
				return null;
			}
			foreach (PPPartySetting party in Parties)
			{
				if (party.MagnetId == magnetId)
				{
					return party;
				}
			}
			return null;
		}

		public bool IsPartyMagnet(string magnetId)
		{
			return GetPartySettingByMagnetId(magnetId) != null;
		}

		public bool IsUnlocked(PPStoryManager storyManager)
		{
			if (string.IsNullOrEmpty(UnlockConditionId))
			{
				return true;
			}
			return storyManager?.HasCompletedConditionId(UnlockConditionId) ?? false;
		}

		public bool CanParticipate(string actorId, PPStoryManager storyManager)
		{
			foreach (PPPartyParticipantCondition participantCondition in ParticipantConditions)
			{
				if (participantCondition != null && !(participantCondition.Actor == null) && !(participantCondition.Actor.Id != actorId) && !string.IsNullOrEmpty(participantCondition.ConditionId) && (storyManager == null || !storyManager.HasCompletedConditionId(participantCondition.ConditionId)))
				{
					return false;
				}
			}
			return true;
		}

		public float GetDefaultSliderNormalizedValue()
		{
			return Mathf.InverseLerp(AnimSpeedMin, AnimSpeedMax, AnimSpeedDefault);
		}

		public float GetAnimSpeed(float sliderNormalizedValue)
		{
			return Mathf.Lerp(AnimSpeedMin, AnimSpeedMax, sliderNormalizedValue);
		}

		public float GetFillRate(float sliderNormalizedValue)
		{
			return Mathf.Lerp(FillRateAtMinSpeed, FillRateAtMaxSpeed, sliderNormalizedValue);
		}
	}
}
