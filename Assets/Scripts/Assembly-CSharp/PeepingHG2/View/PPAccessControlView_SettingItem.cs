using System;
using System.Text.RegularExpressions;
using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPAccessControlView_SettingItem : MonoBehaviour
	{
		[SerializeField]
		private Image m_AvatarImg;

		[SerializeField]
		private LocalizeStringEvent m_NameLocalizeStringEvent;

		[SerializeField]
		private PPAccessControlDropdown m_AccessDropdown;

		[SerializeField]
		private TextMeshProUGUI m_CardIDText;

		[SerializeField]
		private TextMeshProUGUI m_WorkNumberText;

		[SerializeField]
		private LButton m_CardIDBtn;

		[SerializeField]
		private Sprite m_UnknownAvatarSprite;

		private PPLocationAccessControlModel m_ItemModel;

		private string m_CardIDValue;

		private string m_WorkNumberValue;

		private Action<PPAccessControlView_SettingItem> m_OnDelete;

		private PPAccessControlTriggerIds m_DynamicTriggerIds;

		private const int k_DropdownIndex_Granted = 0;

		public PPLocationAccessControlModel ItemModel => m_ItemModel;

		private PPAccessControlTriggerIds CurrentTriggerIds
		{
			get
			{
				if (m_ItemModel == null)
				{
					return m_DynamicTriggerIds;
				}
				return m_ItemModel.TriggerIds;
			}
		}

		public void Init(Action<PPAccessControlView_SettingItem> onDelete, PPAccessControlTriggerIds dynamicTriggerIds)
		{
			m_OnDelete = onDelete;
			m_DynamicTriggerIds = dynamicTriggerIds;
			m_AccessDropdown.BeforeShow = HandleBeforeDropdownShow;
			m_AccessDropdown.onValueChanged.RemoveListener(HandleOnAccessValueChanged);
			m_AccessDropdown.onValueChanged.AddListener(HandleOnAccessValueChanged);
		}

		private bool HandleBeforeDropdownShow()
		{
			return TryTriggerStory(CurrentTriggerIds?.DropdownClick);
		}

		private void HandleOnAccessValueChanged(int value)
		{
			PPAccessControlTriggerIds currentTriggerIds = CurrentTriggerIds;
			if (currentTriggerIds != null)
			{
				TryTriggerStory((value == 0) ? currentTriggerIds.Granted : currentTriggerIds.Denied);
			}
		}

		public static bool TryTriggerStory(string triggerId, PPSimpleEvent onComplete = null)
		{
			if (string.IsNullOrEmpty(triggerId))
			{
				return false;
			}
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance.IsDialogueRunning)
			{
				return false;
			}
			PPStoryModel pPStoryModel = instance.StoryManager.TryGetStoryModelByTriggerId(triggerId);
			if (pPStoryModel == null)
			{
				return false;
			}
			if (string.IsNullOrWhiteSpace(pPStoryModel.GetStoryId(triggerTimesPlus: false)))
			{
				return false;
			}
			if (EventSystem.current != null)
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
			instance.TriggerStoryByModel(pPStoryModel, onComplete);
			return true;
		}

		public void UpdateView(PPLocationAccessControlModel itemModel)
		{
			m_ItemModel = itemModel;
			PPCharacterSettingManager characterSettingManager = Singleton<PPMainApplication>.Instance.CharacterSettingManager;
			if (itemModel != null)
			{
				m_NameLocalizeStringEvent.StringReference = characterSettingManager.GetCharacterRealName(itemModel.ActorId);
				bool flag = Singleton<PPMainApplication>.Instance.StoryManager.HasCompletedConditionId(itemModel.ConditionId);
				m_AccessDropdown.SetValueWithoutNotify((!flag) ? 1 : 0);
				m_AvatarImg.sprite = characterSettingManager.GetMessengerPortrait(itemModel.ActorId);
				m_CardIDValue = itemModel.CardId;
				m_WorkNumberValue = itemModel.EmployeeId;
				if (m_CardIDText != null)
				{
					m_CardIDText.text = (string.IsNullOrEmpty(m_CardIDValue) ? "--" : m_CardIDValue);
				}
				if (m_WorkNumberText != null)
				{
					m_WorkNumberText.text = (string.IsNullOrEmpty(m_WorkNumberValue) ? "--" : m_WorkNumberValue);
				}
				if (m_CardIDBtn != null)
				{
					m_CardIDBtn.interactable = false;
				}
			}
			else
			{
				m_NameLocalizeStringEvent.StringReference = null;
				m_AvatarImg.sprite = m_UnknownAvatarSprite;
				m_AccessDropdown.SetValueWithoutNotify(1);
				m_CardIDValue = "";
				m_WorkNumberValue = "";
				if (m_CardIDText != null)
				{
					m_CardIDText.text = "--";
				}
				if (m_WorkNumberText != null)
				{
					m_WorkNumberText.text = "--";
				}
				if (m_CardIDBtn != null)
				{
					m_CardIDBtn.interactable = true;
				}
			}
		}

		public void UpdateDynamicView(string cardId, string workNumber, bool isAccessible)
		{
			m_ItemModel = null;
			m_NameLocalizeStringEvent.StringReference = null;
			m_AvatarImg.sprite = m_UnknownAvatarSprite;
			m_AccessDropdown.SetValueWithoutNotify((!isAccessible) ? 1 : 0);
			m_CardIDValue = cardId;
			m_WorkNumberValue = workNumber;
			if (m_CardIDText != null)
			{
				m_CardIDText.text = cardId;
			}
			if (m_WorkNumberText != null)
			{
				m_WorkNumberText.text = workNumber;
			}
		}

		public void HandleOnDeleteClicked()
		{
			m_OnDelete?.Invoke(this);
		}

		public void HandleOnEditCardIDClicked()
		{
			if (Singleton<PPMainApplication>.Instance.IsDialogueRunning || TryTriggerStory(CurrentTriggerIds?.CardIdClick))
			{
				return;
			}
			PPMenu.Instance.ShowInvestigationMenu((string keywordId) =>
			{
				string keywordLocalizedText = PPExtension.GetKeywordLocalizedText(keywordId);
				m_CardIDValue = ExtractNumber(keywordLocalizedText);
				if (m_CardIDText != null)
				{
					m_CardIDText.text = m_CardIDValue;
				}
			});
		}

		private string ExtractNumber(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return "";
			}
			return Regex.Replace(input, "[^0-9\\-]", "");
		}

		public string GetConditionId()
		{
			if (m_ItemModel != null)
			{
				return m_ItemModel.ConditionId;
			}
			if (string.IsNullOrEmpty(m_CardIDValue))
			{
				return null;
			}
			return m_CardIDValue + "_access";
		}

		public int GetAccessDropdownValue()
		{
			return m_AccessDropdown.value;
		}
	}
}
