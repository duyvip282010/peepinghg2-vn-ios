using System;
using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPLaundryUnderwearPreviewView : MonoBehaviour
	{
		[Serializable]
		public class StoryActor
		{
			[Tooltip("洗衣桶 trigger 會選到的劇情 id")]
			public string StoryId;

			[Tooltip("這段劇情給的是誰的內衣（IoriSato / RinNakano / HimariKimura）")]
			public string ActorId;
		}

		[Serializable]
		public class Entry
		{
			[Tooltip("內衣物品 id。下拉只列出 items_meta 裡 isHint 的物品")]
			public PPHintItemId ItemId = new PPHintItemId();

			[Tooltip("掛在污衣桶上的圖")]
			public Sprite Sprite;
		}

		[Header("洗衣桶的 trigger id")]
		[SerializeField]
		private PPTriggerId m_TriggerId = new PPTriggerId("B1_LaundryBox");

		[Header("劇情 id → 角色")]
		[SerializeField]
		private List<StoryActor> m_StoryActors = new List<StoryActor>
		{
			new StoryActor
			{
				StoryId = "get_Iori_Underwear",
				ActorId = "IoriSato"
			},
			new StoryActor
			{
				StoryId = "get_Rin_Underwear",
				ActorId = "RinNakano"
			},
			new StoryActor
			{
				StoryId = "get_Himari_Underwear",
				ActorId = "HimariKimura"
			}
		};

		[Header("內衣 id → 掛在桶上的圖")]
		[SerializeField]
		private List<Entry> m_Entries = new List<Entry>();

		[Header("顯示用的 SpriteRenderer")]
		[SerializeField]
		private SpriteRenderer m_Target;

		private bool m_HasSubscribed;

		private void OnEnable()
		{
			TrySubscribe();
		}

		private void OnDisable()
		{
			Unsubscribe();
		}

		private void Update()
		{
			if (!m_HasSubscribed)
			{
				TrySubscribe();
			}
		}

		private void TrySubscribe()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (!(instance == null) && instance.GameManager != null && instance.StoryManager != null && instance.GameTimeManager != null)
			{
				Unsubscribe();
				PPUnderwearModel underwearModel = instance.GameManager.UnderwearModel;
				underwearModel.OnPendingChanged += Refresh;
				underwearModel.OnCollectionReloaded += Refresh;
				instance.StoryManager.OnStoryEventChanged += Refresh;
				instance.StoryManager.OnConditionIdChanged += Refresh;
				instance.GameTimeManager.OnWeekdayChanged += Refresh;
				instance.GameManager.GameModel.OnLocationChanged += Refresh;
				m_HasSubscribed = true;
				Refresh();
			}
		}

		private void Unsubscribe()
		{
			m_HasSubscribed = false;
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (!(instance == null))
			{
				if (instance.GameManager != null)
				{
					instance.GameManager.UnderwearModel.OnPendingChanged -= Refresh;
					instance.GameManager.UnderwearModel.OnCollectionReloaded -= Refresh;
					instance.GameManager.GameModel.OnLocationChanged -= Refresh;
				}
				if (instance.StoryManager != null)
				{
					instance.StoryManager.OnStoryEventChanged -= Refresh;
					instance.StoryManager.OnConditionIdChanged -= Refresh;
				}
				if (instance.GameTimeManager != null)
				{
					instance.GameTimeManager.OnWeekdayChanged -= Refresh;
				}
			}
		}

		public void Refresh()
		{
			if (!(m_Target == null))
			{
				Sprite sprite = ResolveSprite();
				m_Target.sprite = sprite;
				m_Target.enabled = sprite != null;
			}
		}

		private Sprite ResolveSprite()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance == null || instance.GameManager == null || instance.StoryManager == null)
			{
				return null;
			}
			string text = ResolveTodayActorId(instance.StoryManager);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			string text2 = instance.GameManager.UnderwearModel.PeekNextUnderwearId(text);
			if (string.IsNullOrEmpty(text2))
			{
				return null;
			}
			foreach (Entry entry in m_Entries)
			{
				if (entry != null && !PPHintItemId.IsNullOrEmpty(entry.ItemId) && entry.ItemId.Id == text2)
				{
					return entry.Sprite;
				}
			}
			PPLog.Warning("[PPLaundryUnderwearPreviewView] " + text2 + " 沒有設定掛在桶上的圖，請在 B1_洗衣間 prefab 補上對照");
			return null;
		}

		private string ResolveTodayActorId(PPStoryManager storyManager)
		{
			if (PPTriggerId.IsNullOrEmpty(m_TriggerId))
			{
				return null;
			}
			PPStoryModel pPStoryModel = storyManager.TryGetStoryModelByTriggerId(m_TriggerId, verbose: false);
			if (pPStoryModel == null)
			{
				return null;
			}
			string storyId = pPStoryModel.GetStoryId(triggerTimesPlus: false);
			foreach (StoryActor storyActor in m_StoryActors)
			{
				if (storyActor != null && storyActor.StoryId == storyId)
				{
					return storyActor.ActorId;
				}
			}
			return null;
		}
	}
}
