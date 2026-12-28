using System;
using Common.Utilities;
using LuXuan.UI;
using NodeCanvas.DialogueTrees;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPPlantButton : MonoBehaviour
	{
		[SerializeField]
		private string m_ItemId;

		[SerializeField]
		private Sprite m_CollectableSprite;

		[SerializeField]
		private Sprite m_CollectedSprite;

		[SerializeField]
		private GameObject m_HighlightOutlineCollectable;

		[SerializeField]
		private GameObject m_HighlightOutlineCollected;

		[SerializeField]
		private Image m_PlantImage;

		[SerializeField]
		private LButton m_Button;

		[SerializeField]
		private DialogueTree m_DialogueTree;

		[Tooltip("第一次採收成功時發的 condition（關頁後才發，見 PPPageView_Plants）。留空 = 不發。\ncondition 不會重複登錄，所以每週重新採收也只算第一次。\n不能用 item_/work_/Key_/Monitor_ 開頭（會被當成別的判定），也不能用 weekly_/scenario_ 開頭（會被自動清掉）")]
		[SerializeField]
		[PPConditionIdDropdown]
		private string m_FirstHarvestConditionId;

		private PPPageView_Plants m_Page;

		public void Init(PPPageView_Plants page)
		{
			m_Page = page;
		}

		private void OnEnable()
		{
			UpdateVisual();
			if (m_Button != null)
			{
				LButton button = m_Button;
				button.OnPointerEnterAction = (Action)Delegate.Combine(button.OnPointerEnterAction, new Action(HandlePointerEnter));
				LButton button2 = m_Button;
				button2.OnPointerExitAction = (Action)Delegate.Combine(button2.OnPointerExitAction, new Action(HandlePointerExit));
				m_Button.SetOnClickAction(HandleClick);
			}
			else
			{
				PPLog.Warning("[PPPlantButton] " + gameObject.name + " is missing m_Button reference!");
			}
		}

		private void OnDisable()
		{
			if (m_Button != null)
			{
				LButton button = m_Button;
				button.OnPointerEnterAction = (Action)Delegate.Remove(button.OnPointerEnterAction, new Action(HandlePointerEnter));
				LButton button2 = m_Button;
				button2.OnPointerExitAction = (Action)Delegate.Remove(button2.OnPointerExitAction, new Action(HandlePointerExit));
				m_Button.ResetOnClickAction();
			}
		}

		private void Start()
		{
			if (m_Button != null && m_Button.IsOnClickActionNull())
			{
				m_Button.SetOnClickAction(HandleClick);
			}
		}

		public void UpdateVisual()
		{
			bool flag = Singleton<PPMainApplication>.Instance.GameManager.IsPlantCollected(m_ItemId);
			m_PlantImage.sprite = (flag ? m_CollectedSprite : m_CollectableSprite);
			m_HighlightOutlineCollectable.SetActive(value: false);
			m_HighlightOutlineCollected.SetActive(value: false);
		}

		private void HandleClick()
		{
			PPGameManager gameManager = Singleton<PPMainApplication>.Instance.GameManager;
			if (gameManager.IsPlantCollected(m_ItemId))
			{
				if (m_DialogueTree != null)
				{
					m_Page?.StartDialogue(m_DialogueTree);
				}
				return;
			}
			if (gameManager.CollectPlant(m_ItemId))
			{
				m_Page?.PlayHarvestSfx();
				m_Page?.QueueHarvestCondition(m_FirstHarvestConditionId);
			}
			UpdateVisual();
			HandlePointerEnter();
		}

		private void HandlePointerEnter()
		{
			bool flag = Singleton<PPMainApplication>.Instance.GameManager.IsPlantCollected(m_ItemId);
			m_HighlightOutlineCollectable.SetActive(!flag);
			m_HighlightOutlineCollected.SetActive(flag);
		}

		private void HandlePointerExit()
		{
			m_HighlightOutlineCollectable.SetActive(value: false);
			m_HighlightOutlineCollected.SetActive(value: false);
		}
	}
}
