using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Common.Utilities;
using FMODUnity;
using NodeCanvas.DialogueTrees;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPAccessControlView_Setting : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_SettingItemPrefab;

		[SerializeField]
		private Transform m_SettingItemContainer;

		[SerializeField]
		private ScrollRect m_ScrollRect;

		[Tooltip("已有玩家新增的卡片（含讀檔還原的）時按「新增」播這段對話，不查劇情表")]
		[SerializeField]
		private DialogueTree m_DynamicLimitDialogue;

		[Tooltip("玩家按「新增」建立的卡片共用的劇情 trigger_id，留空不觸發（meta 裡的卡片各自在 access_control_meta 設定）")]
		[SerializeField]
		private PPAccessControlTriggerIds m_DynamicCardTriggerIds = new PPAccessControlTriggerIds();

		[Tooltip("按「新增」時查這個 trigger_id：有對到列就演劇情，劇情裡有「門禁：新增卡片」節點才新增；沒對到（或 story_id 空白）直接新增；留空＝一律直接新增")]
		[SerializeField]
		private string m_NewButtonTriggerId = "SG_user_on_new";

		[Header("SFX")]
		[Tooltip("真的新增出一張卡片時播放（直接新增或劇情節點新增都算；「已經新增過了」、只演劇情沒新增不響）。留空不播。")]
		[SerializeField]
		private EventReference m_SfxRef_AddUser;

		[Tooltip("按「儲存」時播放。留空不播。")]
		[SerializeField]
		private EventReference m_SfxRef_SaveUser;

		private List<PPAccessControlView_SettingItem> m_SettingItemList = new List<PPAccessControlView_SettingItem>();

		public static PPAccessControlView_Setting Active { get; private set; }

		private void OnEnable()
		{
			Active = this;
		}

		private void OnDisable()
		{
			if (Active == this)
			{
				Active = null;
			}
		}

		public void Initialize()
		{
		}

		public void Close()
		{
			gameObject.SetActive(value: false);
		}

		public void UpdateView()
		{
			if (m_SettingItemList == null)
			{
				m_SettingItemList = new List<PPAccessControlView_SettingItem>();
			}
			foreach (PPAccessControlView_SettingItem settingItem in m_SettingItemList)
			{
				if (settingItem != null && settingItem.gameObject != null)
				{
					Object.Destroy(settingItem.gameObject);
				}
			}
			m_SettingItemList.Clear();
			PPAccessControlModel accessControlModel = Singleton<PPMainApplication>.Instance.InteractableManager.AccessControlModel;
			PPStoryManager storyManager = Singleton<PPMainApplication>.Instance.StoryManager;
			if (accessControlModel == null)
			{
				return;
			}
			foreach (PPLocationAccessControlModel locationAccessControl in accessControlModel.LocationAccessControls)
			{
				if (m_SettingItemPrefab == null)
				{
					break;
				}
				PPAccessControlView_SettingItem component = Object.Instantiate(m_SettingItemPrefab, m_SettingItemContainer).GetComponent<PPAccessControlView_SettingItem>();
				if (component != null)
				{
					component.Init(HandleOnItemDeleted, m_DynamicCardTriggerIds);
					component.UpdateView(locationAccessControl);
					m_SettingItemList.Add(component);
				}
			}
			Regex regex = new Regex("^(.*)_access$");
			foreach (string conditionId in storyManager.CompleteConditionIdDic.Keys)
			{
				Match match = regex.Match(conditionId);
				if (!match.Success)
				{
					continue;
				}
				string value = match.Groups[1].Value;
				if (!m_SettingItemList.Any((PPAccessControlView_SettingItem i) => i.GetConditionId() == conditionId))
				{
					PPAccessControlView_SettingItem component2 = Object.Instantiate(m_SettingItemPrefab, m_SettingItemContainer).GetComponent<PPAccessControlView_SettingItem>();
					if (component2 != null)
					{
						component2.Init(HandleOnItemDeleted, m_DynamicCardTriggerIds);
						component2.UpdateDynamicView(value, "", isAccessible: true);
						m_SettingItemList.Add(component2);
					}
				}
			}
		}

		private bool HasDynamicItem()
		{
			return m_SettingItemList.Any((PPAccessControlView_SettingItem i) => i != null && i.ItemModel == null);
		}

		public void HandleOnNewButtonClicked()
		{
			if (Singleton<PPMainApplication>.Instance.IsDialogueRunning)
			{
				return;
			}
			if (HasDynamicItem())
			{
				if (m_DynamicLimitDialogue != null)
				{
					if (EventSystem.current != null)
					{
						EventSystem.current.SetSelectedGameObject(null);
					}
					Singleton<PPMainApplication>.Instance.StartDialogue(m_DynamicLimitDialogue.name);
				}
			}
			else if (!PPAccessControlView_SettingItem.TryTriggerStory(m_NewButtonTriggerId))
			{
				AddNewCard();
			}
		}

		public bool TryAddCardFromStory()
		{
			if (HasDynamicItem())
			{
				PPLog.Warning("[PPAccessControlView_Setting] TryAddCardFromStory: a player-added card already exists, card not added.", this);
				return false;
			}
			AddNewCard();
			return true;
		}

		private void AddNewCard()
		{
			PPAccessControlView_SettingItem component = Object.Instantiate(m_SettingItemPrefab, m_SettingItemContainer).GetComponent<PPAccessControlView_SettingItem>();
			component.Init(HandleOnItemDeleted, m_DynamicCardTriggerIds);
			component.UpdateView(null);
			m_SettingItemList.Add(component);
			ScrollToBottom();
			Singleton<PPMainApplication>.Instance.AudioManager?.PlayOneShot(m_SfxRef_AddUser);
		}

		private void HandleOnItemDeleted(PPAccessControlView_SettingItem item)
		{
			string conditionId = item.GetConditionId();
			if (!string.IsNullOrEmpty(conditionId))
			{
				Singleton<PPMainApplication>.Instance.StoryManager.RemoveCompletedConditionId(conditionId);
			}
			m_SettingItemList.Remove(item);
			Object.Destroy(item.gameObject);
			SaveAll();
		}

		private void ScrollToBottom()
		{
			if (!(m_ScrollRect == null))
			{
				Canvas.ForceUpdateCanvases();
				m_ScrollRect.verticalNormalizedPosition = 0f;
			}
		}

		public void HandleOnCancelButtonClicked()
		{
			Close();
		}

		public void HandleOnSaveButtonClicked()
		{
			SaveAll();
			Singleton<PPMainApplication>.Instance.AudioManager?.PlayOneShot(m_SfxRef_SaveUser);
		}

		private void SaveAll()
		{
			PPStoryManager storyManager = Singleton<PPMainApplication>.Instance.StoryManager;
			foreach (PPAccessControlView_SettingItem settingItem in m_SettingItemList)
			{
				string conditionId = settingItem.GetConditionId();
				if (!string.IsNullOrEmpty(conditionId))
				{
					if (settingItem.GetAccessDropdownValue() == 0)
					{
						storyManager.AddCompletedConditionId(conditionId);
					}
					else
					{
						storyManager.RemoveCompletedConditionId(conditionId);
					}
				}
			}
		}

		public void OnCancel()
		{
			Close();
		}
	}
}
