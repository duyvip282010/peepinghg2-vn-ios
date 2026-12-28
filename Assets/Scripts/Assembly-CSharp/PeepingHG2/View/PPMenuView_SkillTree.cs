using System;
using System.Collections.Generic;
using Common.Utilities;
using FMODUnity;
using LuXuan.PopupWindow;
using LuXuan.UI;
using NodeCanvas.DialogueTrees;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.View
{
	public class PPMenuView_SkillTree : PPPageViewBase, IPPMenuView_SkillNodeDelegate
	{
		[Serializable]
		private class SkillStory
		{
			[ParamLabel("技能 ID")]
			public PPSkillId SkillId;

			[ParamLabel("Story")]
			public DialogueTree Story;
		}

		[Header("UI")]
		[SerializeField]
		[ParamLabel("技能節點的群組（同時只會有一顆是選中的）")]
		private LToggleGroup m_ToggleGroup;

		[SerializeField]
		[ParamLabel("右側選定技能面板")]
		private PPMenuView_SkillTreeSelected m_SelectedView;

		[SerializeField]
		[ParamLabel("關閉鈕")]
		private LButton m_CloseButton;

		[SerializeField]
		[ParamLabel("（選填）持有金幣文字")]
		private TextMeshProUGUI m_GoldText;

		[Header("學會後的商店劇情")]
		[SerializeField]
		[Tooltip("填三個技能 ID，將對應的 DialogueTree 資產拖到 Story。學會指定技能時關頁，最後學會的那個只關頁。")]
		private SkillStory[] m_LearnStories = Array.Empty<SkillStory>();

		[Header("SFX")]
		[SerializeField]
		[ParamLabel("學會技能")]
		[Tooltip("確認彈窗按確認、技能真的學成功時播放（金錢不足、條件不符而失敗不會響）。留空不播。")]
		private EventReference m_SfxRef_Learned;

		[SerializeField]
		[ParamLabel("金錢不足")]
		[Tooltip("按學習鈕但錢不夠、跳 toast 時播放。留空不播。")]
		private EventReference m_SfxRef_NotEnoughGold;

		[SerializeField]
		[ParamLabel("選取技能")]
		[Tooltip("玩家點選技能節點、右側資訊更新時播放（開頁自動選第一顆不響）。留空不播。")]
		private EventReference m_SfxRef_Select;

		private readonly List<PPMenuView_SkillNode> m_Nodes = new List<PPMenuView_SkillNode>();

		private PPMenuView_SkillNode m_SelectedNode;

		private bool m_IsSubscribed;

		private bool m_IsSelectingSilently;

		private PPSkillManager SkillManager => Singleton<PPMainApplication>.Instance.SkillManager;

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
			PPSkillManager skillManager = SkillManager;
			m_Nodes.Clear();
			m_Nodes.AddRange(GetComponentsInChildren<PPMenuView_SkillNode>(includeInactive: true));
			foreach (PPMenuView_SkillNode node in m_Nodes)
			{
				node.Init(this, skillManager.GetSkill(node.SkillId));
				if (node.IsBound && node.Toggle != null && m_ToggleGroup != null)
				{
					m_ToggleGroup.AddToggle(node.Toggle);
				}
			}
			if (m_SelectedView != null)
			{
				m_SelectedView.Init(HandleLearnClick);
			}
			if (m_CloseButton != null)
			{
				m_CloseButton.OnClick += OnCancel;
			}
			Subscribe();
			Refresh();
			m_IsSelectingSilently = true;
			try
			{
				SelectNode(FirstSelectableNode());
			}
			finally
			{
				m_IsSelectingSilently = false;
			}
		}

		protected override void OnDestroy()
		{
			Unsubscribe();
			if (m_CloseButton != null)
			{
				m_CloseButton.OnClick -= OnCancel;
			}
			base.OnDestroy();
		}

		private void Subscribe()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (!(instance == null) && !m_IsSubscribed)
			{
				m_IsSubscribed = true;
				instance.SkillManager.OnLearnedSkillsUpdated += Refresh;
				PPGameModel gameModel = instance.GameManager.GameModel;
				gameModel.OnGoldChanged = (PPSimpleEvent)Delegate.Combine(gameModel.OnGoldChanged, new PPSimpleEvent(Refresh));
				instance.StoryManager.OnConditionIdChanged += Refresh;
				instance.OnDialogueStarted += HandleDialogueStarted;
			}
		}

		private void Unsubscribe()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (!(instance == null) && m_IsSubscribed)
			{
				m_IsSubscribed = false;
				instance.SkillManager.OnLearnedSkillsUpdated -= Refresh;
				PPGameModel gameModel = instance.GameManager.GameModel;
				gameModel.OnGoldChanged = (PPSimpleEvent)Delegate.Remove(gameModel.OnGoldChanged, new PPSimpleEvent(Refresh));
				instance.StoryManager.OnConditionIdChanged -= Refresh;
				instance.OnDialogueStarted -= HandleDialogueStarted;
			}
		}

		private void HandleDialogueStarted(string dialogueId)
		{
			OnCancel();
		}

		public override void OnCancel()
		{
			if (m_IsSubscribed)
			{
				Unsubscribe();
				IGlobalPopupWindowManager globalPopupWindowManager = Singleton<PPMainApplication>.Instance.GlobalPopupWindowManager;
				PopupWindow popupWindow = globalPopupWindowManager?.CurrentPopupWindow;
				if (popupWindow != null && popupWindow.IsOpened && !popupWindow.IsClosing)
				{
					globalPopupWindowManager.Close();
				}
				base.OnCancel();
			}
		}

		private PPMenuView_SkillNode FirstSelectableNode()
		{
			foreach (PPMenuView_SkillNode node in m_Nodes)
			{
				if (node.IsSelectable)
				{
					return node;
				}
			}
			return null;
		}

		private void SelectNode(PPMenuView_SkillNode node)
		{
			if (node == null)
			{
				m_SelectedNode = null;
				if (m_SelectedView != null)
				{
					m_SelectedView.UpdateView(null, SkillManager);
				}
				return;
			}
			m_FirstFocusWhenInteractable = node.gameObject;
			if (m_ToggleGroup != null && node.Toggle != null)
			{
				m_ToggleGroup.SwitchToToggle(node.Toggle, ignoreSameToggle: false, notifyEvent: true, playAudio: false, instantTransition: true);
			}
			else if (node.Toggle != null)
			{
				node.Toggle.Switch(isOn: true, notifyEvent: true, playAudio: false, instantTransition: true);
			}
			else
			{
				OnSkillNodeSelected(node);
			}
		}

		public void OnSkillNodeSelected(PPMenuView_SkillNode node)
		{
			m_SelectedNode = node;
			if (m_SelectedView != null)
			{
				m_SelectedView.UpdateView((node != null) ? node.Skill : null, SkillManager);
			}
			if (!m_IsSelectingSilently && node != null)
			{
				Singleton<PPMainApplication>.Instance.AudioManager?.PlayOneShot(m_SfxRef_Select);
			}
		}

		private void Refresh()
		{
			if (this == null)
			{
				return;
			}
			PPSkillManager skillManager = SkillManager;
			foreach (PPMenuView_SkillNode node in m_Nodes)
			{
				node.Refresh(skillManager);
			}
			if (m_SelectedView != null)
			{
				m_SelectedView.Refresh(skillManager);
			}
			if (m_GoldText != null)
			{
				m_GoldText.text = $"${Singleton<PPMainApplication>.Instance.GameManager.CurrentGold}";
			}
		}

		private void HandleLearnClick()
		{
			if (!(m_SelectedNode == null) && m_SelectedNode.IsBound)
			{
				string skillId = m_SelectedNode.Skill.SkillId;
				switch (SkillManager.GetLearnBlockReason(skillId))
				{
				case PPSkillLearnBlockReason.NotEnoughGold:
					Singleton<PPMainApplication>.Instance.NotificationManager.AddSkillNotEnoughGoldToast();
					Singleton<PPMainApplication>.Instance.AudioManager?.PlayOneShot(m_SfxRef_NotEnoughGold);
					break;
				case PPSkillLearnBlockReason.None:
					ShowConfirmPopup(skillId);
					break;
				}
			}
		}

		private void ShowConfirmPopup(string skillId)
		{
			LocalizedString skillLocalizedString = PPExtension.GetSkillLocalizedString("skill_confirm_title");
			LocalizedString skillLocalizedString2 = PPExtension.GetSkillLocalizedString("skill_confirm_message");
			PopupWindowButtonSetting popupWindowButtonSetting = new PopupWindowButtonSetting(PPExtension.GetUILocalizedString("Confirm"), () =>
			{
				Learn(skillId);
			});
			PopupWindowButtonSetting popupWindowButtonSetting2 = new PopupWindowButtonSetting(PPExtension.GetUILocalizedString("Cancel"), null);
			PopupWindowSetting_MutiOptions setting = new PopupWindowSetting_MutiOptions(skillLocalizedString, skillLocalizedString2, null, new PopupWindowButtonSetting[2] { popupWindowButtonSetting, popupWindowButtonSetting2 }, 1);
			Singleton<PPMainApplication>.Instance.GlobalPopupWindowManager.Open(PopupWindowType.MutiOptions, setting);
		}

		private void Learn(string skillId)
		{
			if (this == null || !m_IsSubscribed)
			{
				return;
			}
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			PPSkillManager skillManager = instance.SkillManager;
			DialogueTree dialogueTree = null;
			bool flag = false;
			bool flag2 = true;
			SkillStory[] learnStories = m_LearnStories;
			foreach (SkillStory skillStory in learnStories)
			{
				string text = skillStory?.SkillId;
				if (!skillManager.HasSkill(text))
				{
					continue;
				}
				if (text == skillId)
				{
					flag = true;
					if (dialogueTree == null)
					{
						dialogueTree = skillStory.Story;
					}
				}
				else if (!skillManager.IsLearned(text))
				{
					flag2 = false;
				}
			}
			if (!skillManager.Learn(skillId))
			{
				Refresh();
				return;
			}
			instance.AudioManager?.PlayOneShot(m_SfxRef_Learned);
			if (flag)
			{
				OnCancel();
				if (!flag2 && dialogueTree != null)
				{
					instance.PlaySkillShopStory(dialogueTree);
				}
			}
		}

		public void HandleCloseClick()
		{
			OnCancel();
		}
	}
}
