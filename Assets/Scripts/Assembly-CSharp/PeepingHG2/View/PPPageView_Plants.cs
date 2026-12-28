using System.Collections.Generic;
using Common.Utilities;
using FMODUnity;
using LuXuan.UI;
using NodeCanvas.DialogueTrees;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPPageView_Plants : PPPageViewBase
	{
		[SerializeField]
		private List<PPPlantButton> m_PlantButtons;

		[Header("音效")]
		[Tooltip("成功收成時播放的音效。只有真的拿到物品才會播，點擊已採收的植物或收成失敗都不會。")]
		[SerializeField]
		private EventReference m_SfxRef_Harvest;

		private PPSimpleEvent m_OnComplete;

		private readonly List<string> m_PendingConditionIds = new List<string>();

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
			if (m_PlantButtons == null)
			{
				return;
			}
			foreach (PPPlantButton plantButton in m_PlantButtons)
			{
				plantButton.Init(this);
			}
		}

		public void UpdateView(PPSimpleEvent onComplete = null)
		{
			m_OnComplete = onComplete;
			if (m_PlantButtons == null)
			{
				return;
			}
			foreach (PPPlantButton plantButton in m_PlantButtons)
			{
				plantButton.UpdateVisual();
			}
		}

		public void PlayHarvestSfx()
		{
			if (!m_SfxRef_Harvest.IsNull)
			{
				PPMainApplication instance = Singleton<PPMainApplication>.Instance;
				if (!(instance == null) && instance.AudioManager != null)
				{
					instance.AudioManager.PlayOneShot(m_SfxRef_Harvest);
				}
			}
		}

		public void QueueHarvestCondition(string conditionId)
		{
			if (!string.IsNullOrWhiteSpace(conditionId))
			{
				conditionId = conditionId.Trim();
				if (!m_PendingConditionIds.Contains(conditionId))
				{
					m_PendingConditionIds.Add(conditionId);
				}
			}
		}

		public void StartDialogue(DialogueTree dialogueTree)
		{
			if (!(dialogueTree == null))
			{
				Singleton<PPMainApplication>.Instance.StartDialogue(dialogueTree.name);
			}
		}

		public override void OnCancel()
		{
			base.OnCancel();
			FlushPendingConditions();
			m_OnComplete?.Invoke();
		}

		private void FlushPendingConditions()
		{
			if (m_PendingConditionIds.Count == 0)
			{
				return;
			}
			PPStoryManager pPStoryManager = Singleton<PPMainApplication>.Instance?.StoryManager;
			if (pPStoryManager != null)
			{
				string[] array = m_PendingConditionIds.ToArray();
				m_PendingConditionIds.Clear();
				string[] array2 = array;
				foreach (string conditionId in array2)
				{
					pPStoryManager.AddCompletedConditionId(conditionId);
				}
			}
		}

		protected override void OnDestroy()
		{
			if (m_PendingConditionIds.Count > 0)
			{
				Singleton<PPMainApplication>.Instance?.StoryManager?.SeedCompletedConditionIds(m_PendingConditionIds);
				m_PendingConditionIds.Clear();
			}
			base.OnDestroy();
		}

		public void HandleBackButtonClick()
		{
			OnCancel();
		}
	}
}
