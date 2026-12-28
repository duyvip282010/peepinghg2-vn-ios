using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using PeepingHG2.View.TouchGame;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPMenuView_Investigation : PPPageViewBase, IPPMenuView_InvestigationPortraitItemDelegate, IPPMenuView_InvestigationKeywordGroupItemDelegate, IPPMenuView_InvestigationKeywordDescItemDelegate, IPPMenuView_InvestigationShameItemDelegate
	{
		[Header("UI")]
		[Header("UI Settings")]
		[SerializeField]
		private GameObject m_PortraitItemPrefab;

		[Tooltip("身分合併後的角色專用頭像卡（investigation-portrait-item Variant，含特效）；沒設、或生效的頭像條目勾了「使用一般頭像卡」就用一般頭像卡")]
		[SerializeField]
		private GameObject m_MergedPortraitItemPrefab;

		[SerializeField]
		private RectTransform m_PortraitItemParent;

		[Tooltip("頭像列的 LToggleGroup（掛在 m_PortraitItemParent 上）；item 是動態生成的，要由這裡登記進去")]
		[SerializeField]
		private LToggleGroup m_PortraitToggleGroup;

		[Space]
		[SerializeField]
		private GameObject m_KeywordGroupItemPrefab;

		[SerializeField]
		private RectTransform m_KeywordGroupItemParent;

		[Tooltip("關鍵字群組分頁的 LToggleGroup（掛在 m_KeywordGroupItemParent 上）；item 是動態生成的，要由這裡登記進去")]
		[SerializeField]
		private LToggleGroup m_KeywordGroupToggleGroup;

		[Space]
		[SerializeField]
		private GameObject m_KeywordDescItemPrefab;

		[SerializeField]
		private RectTransform m_KeywordDescItemParent;

		[Tooltip("row_group 相同的短關鍵字共用一列時的列容器（HorizontalLayoutGroup），沒設就退回各占一列")]
		[SerializeField]
		private GameObject m_KeywordRowPrefab;

		[Tooltip("放在列容器內的短關鍵字條目（investigation-keyword-desc-item 的變體，寬度貼合文字）")]
		[SerializeField]
		private GameObject m_KeywordInlineItemPrefab;

		[Space]
		[SerializeField]
		private GameObject m_ShameItemPrefab;

		[Tooltip("淫亂值條目（investigation-shame-value-item Variant，種類設 Horny）；角色淫亂值 > 0 時顯示在 Information 群組最頂端")]
		[SerializeField]
		private GameObject m_HornyItemPrefab;

		[Tooltip("毛手毛腳關卡資料，用來查各角色的目標淫亂度（＝淫亂值條目 100% 的值）；查不到的角色以 100 計")]
		[SerializeField]
		private PPTouchGameLevelData[] m_TouchGameLevelDatas;

		[Space]
		[SerializeField]
		private GameObject m_HintItemPrefab;

		private const string HintTabKey = "tutorial-underwear";

		private static readonly string[] HintActorDisplayOrder = new string[3] { "IoriSato", "RinNakano", "HimariKimura" };

		private const string ProtagonistCharacterId = "Protagonist";

		private List<PPCharacterKeywordModel> m_CharacterKeywords;

		private List<PPMenuView_InvestigationPortraitItem> m_PortraitItems;

		private List<PPMenuView_InvestigationKeywordGroupItem> m_KeywordGroupItems;

		private List<PPMenuView_InvestigationKeywordDescItem> m_KeywordDescItems;

		private List<PPMenuView_InvestigationKeywordRow> m_KeywordRowItems;

		private List<PPMenuView_InvestigationHintItem> m_HintItems;

		private List<PPHintSetting> m_DisplayedHints = new List<PPHintSetting>();

		private PPMenuView_InvestigationShameItem m_ShameItem;

		private PPMenuView_InvestigationShameItem m_HornyItem;

		private const int DefaultHornyValueMax = 100;

		private string m_SelectedCharacterId;

		private PPMenuView_InvestigationPortraitItem m_SelectedPortraitItem;

		private string m_SelectedKeywordGroupType;

		private PPMenuView_InvestigationKeywordGroupItem m_SelectedKeywordGroupItem;

		private PPMenuView_InvestigationKeywordDescItem m_SelectedKeywordDescItem;

		private PPStringEvent m_OnKeywordSelected;

		private PPSimpleEvent m_OnCancel;

		public List<PPMenuView_InvestigationPortraitItem> PortraitItems => m_PortraitItems;

		public string SelectedCharacterId => m_SelectedCharacterId;

		public List<PPCharacterKeywordModel> CharacterKeywords => m_CharacterKeywords;

		public void UpdateView(List<PPCharacterKeywordModel> characterKeywords, PPStringEvent onKeywordSelected = null, PPSimpleEvent onCancel = null)
		{
			ClearGeneratedItems();
			m_CharacterKeywords = characterKeywords;
			m_OnKeywordSelected = onKeywordSelected;
			m_OnCancel = onCancel;
			m_PortraitItems = new List<PPMenuView_InvestigationPortraitItem>();
			m_KeywordGroupItems = new List<PPMenuView_InvestigationKeywordGroupItem>();
			m_KeywordDescItems = new List<PPMenuView_InvestigationKeywordDescItem>();
			m_KeywordRowItems = new List<PPMenuView_InvestigationKeywordRow>();
			m_HintItems = new List<PPMenuView_InvestigationHintItem>();
			CreatePortraitItems();
			PPMenuView_InvestigationPortraitItem pPMenuView_InvestigationPortraitItem = m_PortraitItems.FirstOrDefault();
			if (pPMenuView_InvestigationPortraitItem != null)
			{
				OnPortraitItemClicked(pPMenuView_InvestigationPortraitItem.CharacterId, pPMenuView_InvestigationPortraitItem);
			}
			CheckHasNewKeywords(checkAll: true);
			PPGameModel pPGameModel = Singleton<PPMainApplication>.Instance?.GameManager?.GameModel;
			if (pPGameModel != null)
			{
				pPGameModel.OnWorkStateChanged -= HandleWorkStateChanged;
				pPGameModel.OnWorkStateChanged += HandleWorkStateChanged;
			}
			PPStoryManager pPStoryManager = Singleton<PPMainApplication>.Instance?.StoryManager;
			if (pPStoryManager != null)
			{
				pPStoryManager.OnConditionIdChanged -= HandleHintStateChanged;
				pPStoryManager.OnConditionIdChanged += HandleHintStateChanged;
			}
			PPKeywordManager pPKeywordManager = Singleton<PPMainApplication>.Instance?.KeywordManager;
			if (pPKeywordManager != null)
			{
				pPKeywordManager.OnKeywordUpdated -= HandleHintStateChanged;
				pPKeywordManager.OnKeywordUpdated += HandleHintStateChanged;
			}
		}

		protected override void OnDestroy()
		{
			PPGameModel pPGameModel = Singleton<PPMainApplication>.Instance?.GameManager?.GameModel;
			if (pPGameModel != null)
			{
				pPGameModel.OnWorkStateChanged -= HandleWorkStateChanged;
			}
			PPStoryManager pPStoryManager = Singleton<PPMainApplication>.Instance?.StoryManager;
			if (pPStoryManager != null)
			{
				pPStoryManager.OnConditionIdChanged -= HandleHintStateChanged;
			}
			PPKeywordManager pPKeywordManager = Singleton<PPMainApplication>.Instance?.KeywordManager;
			if (pPKeywordManager != null)
			{
				pPKeywordManager.OnKeywordUpdated -= HandleHintStateChanged;
			}
			base.OnDestroy();
		}

		private void HandleHintStateChanged()
		{
			if (IsHintTab(m_SelectedKeywordGroupType) && !BuildOrderedHints().SequenceEqual(m_DisplayedHints))
			{
				CreateHintItems();
			}
		}

		private void HandleWorkStateChanged()
		{
			if (m_KeywordDescItems == null)
			{
				return;
			}
			foreach (PPMenuView_InvestigationKeywordDescItem keywordDescItem in m_KeywordDescItems)
			{
				if (!(keywordDescItem == null) && keywordDescItem.Model != null)
				{
					keywordDescItem.UpdateView(keywordDescItem.Model, this);
				}
			}
		}

		public void Rebuild(List<PPCharacterKeywordModel> characterKeywords)
		{
			UpdateView(characterKeywords, m_OnKeywordSelected, m_OnCancel);
		}

		public void SelectPortrait(string characterId)
		{
			PPMenuView_InvestigationPortraitItem pPMenuView_InvestigationPortraitItem = m_PortraitItems?.Find((PPMenuView_InvestigationPortraitItem x) => x.CharacterId == characterId);
			if (pPMenuView_InvestigationPortraitItem != null)
			{
				OnPortraitItemClicked(characterId, pPMenuView_InvestigationPortraitItem);
			}
		}

		private void ClearGeneratedItems()
		{
			if (m_PortraitItems != null)
			{
				foreach (PPMenuView_InvestigationPortraitItem portraitItem in m_PortraitItems)
				{
					if (portraitItem != null)
					{
						Object.Destroy(portraitItem.gameObject);
					}
				}
			}
			if (m_KeywordGroupItems != null)
			{
				foreach (PPMenuView_InvestigationKeywordGroupItem keywordGroupItem in m_KeywordGroupItems)
				{
					if (keywordGroupItem != null)
					{
						Object.Destroy(keywordGroupItem.gameObject);
					}
				}
			}
			if (m_KeywordDescItems != null)
			{
				foreach (PPMenuView_InvestigationKeywordDescItem keywordDescItem in m_KeywordDescItems)
				{
					if (keywordDescItem != null)
					{
						Object.Destroy(keywordDescItem.gameObject);
					}
				}
			}
			if (m_KeywordRowItems != null)
			{
				foreach (PPMenuView_InvestigationKeywordRow keywordRowItem in m_KeywordRowItems)
				{
					if (keywordRowItem != null)
					{
						Object.Destroy(keywordRowItem.gameObject);
					}
				}
			}
			if (m_HintItems != null)
			{
				foreach (PPMenuView_InvestigationHintItem hintItem in m_HintItems)
				{
					if (hintItem != null)
					{
						Object.Destroy(hintItem.gameObject);
					}
				}
			}
			if (m_ShameItem != null)
			{
				Object.Destroy(m_ShameItem.gameObject);
				m_ShameItem = null;
			}
			if (m_HornyItem != null)
			{
				Object.Destroy(m_HornyItem.gameObject);
				m_HornyItem = null;
			}
			if (m_PortraitToggleGroup != null)
			{
				m_PortraitToggleGroup.ClearToggles();
			}
			if (m_KeywordGroupToggleGroup != null)
			{
				m_KeywordGroupToggleGroup.ClearToggles();
			}
			ResetSelectPortrait();
			ResetSelectKeywordGroup();
			ResetSelectKeyword();
		}

		private void ResetSelectPortrait()
		{
			m_SelectedCharacterId = null;
			m_SelectedPortraitItem = null;
		}

		private void ResetSelectKeywordGroup()
		{
			m_SelectedKeywordGroupType = null;
			m_SelectedKeywordGroupItem = null;
		}

		private void ResetSelectKeyword()
		{
			m_SelectedKeywordDescItem = null;
		}

		private void CreatePortraitItems()
		{
			foreach (PPCharacterKeywordModel characterKeyword in m_CharacterKeywords)
			{
				if (characterKeyword.HasKeyword() || HasProtagonistHintTabs(characterKeyword.CharacterId))
				{
					PPMenuView_InvestigationPortraitItem component = Object.Instantiate((m_MergedPortraitItemPrefab != null && PPCharacterMergeRules.GetRuleByMergedId(characterKeyword.CharacterId) != null && !Singleton<PPMainApplication>.Instance.CharacterSettingManager.ShouldUseNormalInvestigationPortraitItem(characterKeyword.CharacterId)) ? m_MergedPortraitItemPrefab : m_PortraitItemPrefab, m_PortraitItemParent).GetComponent<PPMenuView_InvestigationPortraitItem>();
					component.UpdateView(characterKeyword.CharacterId, this);
					m_PortraitItems.Add(component);
					if (m_PortraitToggleGroup != null && component.Toggle != null)
					{
						m_PortraitToggleGroup.AddToggle(component.Toggle);
					}
				}
			}
		}

		public void OnPortraitItemClicked(string selectedCharacterId, PPMenuView_InvestigationPortraitItem selectedItem)
		{
			if (m_SelectedCharacterId == selectedCharacterId)
			{
				return;
			}
			m_SelectedCharacterId = selectedCharacterId;
			m_SelectedPortraitItem = selectedItem;
			ResetSelectKeywordGroup();
			ResetSelectKeyword();
			foreach (PPMenuView_InvestigationPortraitItem portraitItem in m_PortraitItems)
			{
				portraitItem.UpdateSelected(m_SelectedCharacterId);
			}
			CreateKeywordGroupItems(m_SelectedCharacterId);
			PPMenuView_InvestigationKeywordGroupItem pPMenuView_InvestigationKeywordGroupItem = m_KeywordGroupItems.FirstOrDefault();
			if (pPMenuView_InvestigationKeywordGroupItem != null)
			{
				OnKeywordGroupItemClicked(pPMenuView_InvestigationKeywordGroupItem.KeywordGroupType, pPMenuView_InvestigationKeywordGroupItem);
			}
		}

		private void CreateKeywordGroupItems(string characterId)
		{
			if (m_KeywordGroupItems.Count > 0)
			{
				foreach (PPMenuView_InvestigationKeywordGroupItem keywordGroupItem in m_KeywordGroupItems)
				{
					Object.Destroy(keywordGroupItem.gameObject);
				}
				m_KeywordGroupItems.Clear();
			}
			if (m_KeywordGroupToggleGroup != null)
			{
				m_KeywordGroupToggleGroup.ClearToggles();
			}
			m_SelectedKeywordGroupType = null;
			m_SelectedKeywordGroupItem = null;
			foreach (PPKeyGroupKeywordModel keyGroup in m_CharacterKeywords.FirstOrDefault((PPCharacterKeywordModel x) => x.CharacterId == characterId).KeyGroups)
			{
				PPMenuView_InvestigationKeywordGroupItem component = Object.Instantiate(m_KeywordGroupItemPrefab, m_KeywordGroupItemParent).GetComponent<PPMenuView_InvestigationKeywordGroupItem>();
				component.UpdateView(keyGroup.KeyGroupType, this);
				m_KeywordGroupItems.Add(component);
				if (m_KeywordGroupToggleGroup != null && component.Toggle != null)
				{
					m_KeywordGroupToggleGroup.AddToggle(component.Toggle);
				}
			}
			if (HasProtagonistHintTabs(characterId))
			{
				CreateHintGroupItem();
			}
		}

		private void CreateHintGroupItem()
		{
			PPMenuView_InvestigationKeywordGroupItem component = Object.Instantiate(m_KeywordGroupItemPrefab, m_KeywordGroupItemParent).GetComponent<PPMenuView_InvestigationKeywordGroupItem>();
			component.UpdateView("tutorial-underwear", this);
			m_KeywordGroupItems.Add(component);
			if (m_KeywordGroupToggleGroup != null && component.Toggle != null)
			{
				m_KeywordGroupToggleGroup.AddToggle(component.Toggle);
			}
		}

		private bool HasProtagonistHintTabs(string characterId)
		{
			if (characterId == "Protagonist")
			{
				return Singleton<PPMainApplication>.Instance.StoryManager.GetRevealedHintActorIds().Count > 0;
			}
			return false;
		}

		private bool IsHintTab(string keywordGroupType)
		{
			return keywordGroupType == "tutorial-underwear";
		}

		private List<string> GetOrderedHintActorIds()
		{
			List<string> revealedHintActorIds = Singleton<PPMainApplication>.Instance.StoryManager.GetRevealedHintActorIds();
			List<string> list = HintActorDisplayOrder.Where(revealedHintActorIds.Contains).ToList();
			list.AddRange(revealedHintActorIds.Where((string x) => !HintActorDisplayOrder.Contains(x)));
			return list;
		}

		private List<PPHintSetting> BuildOrderedHints()
		{
			PPStoryManager storyManager = Singleton<PPMainApplication>.Instance.StoryManager;
			List<List<PPHintSetting>> list = GetOrderedHintActorIds().Select(storyManager.GetRevealedHints).ToList();
			List<PPHintSetting> list2 = new List<PPHintSetting>();
			foreach (List<PPHintSetting> item in list)
			{
				list2.AddRange(item.Where((PPHintSetting h) => !storyManager.IsHintCompleted(h)));
			}
			foreach (List<PPHintSetting> item2 in list)
			{
				for (int num = item2.Count - 1; num >= 0; num--)
				{
					if (storyManager.IsHintCompleted(item2[num]))
					{
						list2.Add(item2[num]);
					}
				}
			}
			return list2;
		}

		public void OnKeywordGroupItemClicked(string selectedKeywordGroupType, PPMenuView_InvestigationKeywordGroupItem selectedItem)
		{
			if (m_SelectedKeywordGroupType == selectedKeywordGroupType)
			{
				return;
			}
			m_SelectedKeywordGroupType = selectedKeywordGroupType;
			m_SelectedKeywordGroupItem = selectedItem;
			ResetSelectKeyword();
			foreach (PPMenuView_InvestigationKeywordGroupItem keywordGroupItem in m_KeywordGroupItems)
			{
				keywordGroupItem.UpdateSelected(m_SelectedKeywordGroupType);
			}
			CreateContentItems(m_SelectedKeywordGroupType);
			CheckHasNewKeywords(checkAll: true);
		}

		private void CreateContentItems(string keywordGroupType)
		{
			if (IsHintTab(keywordGroupType))
			{
				CreateHintItems();
			}
			else
			{
				CreateKeywordDescItems(keywordGroupType);
			}
		}

		private void ClearContentArea()
		{
			if (m_KeywordDescItems.Count > 0)
			{
				foreach (PPMenuView_InvestigationKeywordDescItem keywordDescItem in m_KeywordDescItems)
				{
					Object.Destroy(keywordDescItem.gameObject);
				}
				m_KeywordDescItems.Clear();
			}
			if (m_KeywordRowItems.Count > 0)
			{
				foreach (PPMenuView_InvestigationKeywordRow keywordRowItem in m_KeywordRowItems)
				{
					if (keywordRowItem != null)
					{
						Object.Destroy(keywordRowItem.gameObject);
					}
				}
				m_KeywordRowItems.Clear();
			}
			if (m_HintItems.Count > 0)
			{
				foreach (PPMenuView_InvestigationHintItem hintItem in m_HintItems)
				{
					Object.Destroy(hintItem.gameObject);
				}
				m_HintItems.Clear();
			}
			if (m_ShameItem != null)
			{
				Object.Destroy(m_ShameItem.gameObject);
				m_ShameItem = null;
			}
			if (m_HornyItem != null)
			{
				Object.Destroy(m_HornyItem.gameObject);
				m_HornyItem = null;
			}
		}

		private void CreateHintItems()
		{
			ClearContentArea();
			ResetSelectKeyword();
			m_DisplayedHints = BuildOrderedHints();
			foreach (PPHintSetting displayedHint in m_DisplayedHints)
			{
				PPMenuView_InvestigationHintItem component = Object.Instantiate(m_HintItemPrefab, m_KeywordDescItemParent).GetComponent<PPMenuView_InvestigationHintItem>();
				component.UpdateView(displayedHint);
				m_HintItems.Add(component);
			}
		}

		private void CreateKeywordDescItems(string keywordGroupType)
		{
			ClearContentArea();
			ResetSelectKeyword();
			PPKeyGroupKeywordModel pPKeyGroupKeywordModel = m_CharacterKeywords.FirstOrDefault((PPCharacterKeywordModel x) => x.CharacterId == m_SelectedCharacterId).KeyGroups.FirstOrDefault((PPKeyGroupKeywordModel x) => x.KeyGroupType == keywordGroupType);
			PPKeywordManager keywordManager = Singleton<PPMainApplication>.Instance.KeywordManager;
			if (ShouldShowHornyValue(m_SelectedCharacterId, keywordGroupType))
			{
				m_HornyItem = Object.Instantiate(m_HornyItemPrefab, m_KeywordDescItemParent).GetComponent<PPMenuView_InvestigationShameItem>();
				m_HornyItem.Setup(this, m_SelectedCharacterId);
				m_HornyItem.UpdateView(Singleton<PPMainApplication>.Instance.GameManager.GetHornyValue(m_SelectedCharacterId), GetHornyValueMax(m_SelectedCharacterId));
				m_HornyItem.UpdateBadgeIcon(keywordManager.IsHornyValueNew(m_SelectedCharacterId));
			}
			if (keywordManager.ShouldShowShameValue(m_SelectedCharacterId, keywordGroupType))
			{
				m_ShameItem = Object.Instantiate(m_ShameItemPrefab, m_KeywordDescItemParent).GetComponent<PPMenuView_InvestigationShameItem>();
				m_ShameItem.Setup(this);
				m_ShameItem.UpdateView(keywordManager.ShameValue);
				m_ShameItem.UpdateBadgeIcon(keywordManager.IsShameValueNew);
			}
			Dictionary<string, PPMenuView_InvestigationKeywordRow> dictionary = new Dictionary<string, PPMenuView_InvestigationKeywordRow>();
			bool flag = m_KeywordRowPrefab != null && m_KeywordInlineItemPrefab != null;
			foreach (PPKeywordModel keyword in pPKeyGroupKeywordModel.Keywords)
			{
				if (!flag || string.IsNullOrEmpty(keyword.RowGroup))
				{
					PPMenuView_InvestigationKeywordDescItem component = Object.Instantiate(m_KeywordDescItemPrefab, m_KeywordDescItemParent).GetComponent<PPMenuView_InvestigationKeywordDescItem>();
					component.UpdateView(keyword, this);
					m_KeywordDescItems.Add(component);
					continue;
				}
				if (!dictionary.TryGetValue(keyword.RowGroup, out var value))
				{
					value = Object.Instantiate(m_KeywordRowPrefab, m_KeywordDescItemParent).GetComponent<PPMenuView_InvestigationKeywordRow>();
					value.Setup(keyword.RowGroup);
					dictionary.Add(keyword.RowGroup, value);
					m_KeywordRowItems.Add(value);
				}
				PPMenuView_InvestigationKeywordDescItem component2 = Object.Instantiate(m_KeywordInlineItemPrefab, value.transform).GetComponent<PPMenuView_InvestigationKeywordDescItem>();
				component2.UpdateView(keyword, this);
				value.AddItem(component2);
				m_KeywordDescItems.Add(component2);
			}
			foreach (PPMenuView_InvestigationKeywordRow value2 in dictionary.Values)
			{
				value2.RefreshBadge();
			}
			if (dictionary.Count <= 0)
			{
				return;
			}
			foreach (PPMenuView_InvestigationKeywordRow value3 in dictionary.Values)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)value3.transform);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_KeywordDescItemParent);
		}

		private void RefreshKeywordBadge(PPMenuView_InvestigationKeywordDescItem item)
		{
			if (!(item == null) && item.Model != null)
			{
				if (item.Row != null)
				{
					item.Row.RefreshBadge();
				}
				else
				{
					item.UpdateBadgeIcon(item.Model.IsNew);
				}
			}
		}

		public void OnShameItemHovered(PPMenuView_InvestigationShameItem hoveredItem)
		{
			PPKeywordManager keywordManager = Singleton<PPMainApplication>.Instance.KeywordManager;
			if (hoveredItem.ValueType == PPInvestigationValueItemType.Horny)
			{
				if (!keywordManager.IsHornyValueNew(hoveredItem.ActorId))
				{
					return;
				}
				keywordManager.SetHornyValueIsRead(hoveredItem.ActorId);
			}
			else
			{
				if (!keywordManager.IsShameValueNew)
				{
					return;
				}
				keywordManager.SetShameValueIsRead();
			}
			hoveredItem.UpdateBadgeIcon(isNew: false);
			CheckHasNewKeywords();
		}

		private bool ShouldShowHornyValue(string characterId, string keyGroupType)
		{
			if (m_HornyItemPrefab != null && !string.IsNullOrEmpty(characterId) && keyGroupType == "InvestigationNotes_InfoGroup_Information")
			{
				return Singleton<PPMainApplication>.Instance.GameManager.GetHornyValue(characterId) > 0;
			}
			return false;
		}

		private int GetHornyValueMax(string actorId)
		{
			if (m_TouchGameLevelDatas != null)
			{
				PPTouchGameLevelData[] touchGameLevelDatas = m_TouchGameLevelDatas;
				foreach (PPTouchGameLevelData pPTouchGameLevelData in touchGameLevelDatas)
				{
					if (!(pPTouchGameLevelData == null) && !(pPTouchGameLevelData.ActorId == null) && !(pPTouchGameLevelData.ActorId.Id != actorId) && pPTouchGameLevelData.TargetHornyValue > 0)
					{
						return pPTouchGameLevelData.TargetHornyValue;
					}
				}
			}
			return 100;
		}

		private bool HasNewKeywords(PPCharacterKeywordModel characterKeyword)
		{
			PPKeywordManager keywordManager = Singleton<PPMainApplication>.Instance.KeywordManager;
			if (!characterKeyword.HasNewKeywords() && !keywordManager.IsShameValueNewFor(characterKeyword.CharacterId))
			{
				return keywordManager.IsHornyValueNewFor(characterKeyword.CharacterId);
			}
			return true;
		}

		private bool HasNewKeywords(PPKeyGroupKeywordModel keyGroupKeyword)
		{
			PPKeywordManager keywordManager = Singleton<PPMainApplication>.Instance.KeywordManager;
			string characterId = keyGroupKeyword.CharacterKeyword.CharacterId;
			if (!keyGroupKeyword.HasNewKeywords() && !keywordManager.IsShameValueNewFor(characterId, keyGroupKeyword.KeyGroupType))
			{
				return keywordManager.IsHornyValueNewFor(characterId, keyGroupKeyword.KeyGroupType);
			}
			return true;
		}

		public void OnKeywordDescItemClicked(string keyword, PPMenuView_InvestigationKeywordDescItem selectedItem)
		{
			if (!(m_SelectedKeywordDescItem == selectedItem))
			{
				m_SelectedKeywordDescItem = selectedItem;
				if (selectedItem.Row != null)
				{
					selectedItem.Row.MarkAllRead(Singleton<PPMainApplication>.Instance.KeywordManager);
				}
				else
				{
					Singleton<PPMainApplication>.Instance.KeywordManager.SetKeywordIsRead(selectedItem.Model);
				}
				CheckHasNewKeywords();
				if (m_OnKeywordSelected != null)
				{
					m_OnKeywordSelected(keyword);
					OnCancel();
				}
			}
		}

		public void OnKeywordDescItemHovered(PPMenuView_InvestigationKeywordDescItem hoveredItem)
		{
			if (hoveredItem == null || hoveredItem.Model == null)
			{
				return;
			}
			if (hoveredItem.Row != null)
			{
				if (!hoveredItem.Row.HasNewKeywords())
				{
					return;
				}
				hoveredItem.Row.MarkAllRead(Singleton<PPMainApplication>.Instance.KeywordManager);
			}
			else
			{
				if (!hoveredItem.Model.IsNew)
				{
					return;
				}
				Singleton<PPMainApplication>.Instance.KeywordManager.SetKeywordIsRead(hoveredItem.Model);
				hoveredItem.UpdateBadgeIcon(isNew: false);
			}
			CheckHasNewKeywords();
		}

		private void CheckHasNewKeywords(bool checkAll = false)
		{
			if (checkAll)
			{
				CheckAllCharacterHasNewKeywords();
			}
			else
			{
				CheckSelectedCharacterHasNewKeywords();
			}
		}

		private void CheckAllCharacterHasNewKeywords()
		{
			for (int i = 0; i < m_CharacterKeywords.Count; i++)
			{
				PPCharacterKeywordModel characterKeyword = m_CharacterKeywords[i];
				PPMenuView_InvestigationPortraitItem pPMenuView_InvestigationPortraitItem = m_PortraitItems.Find((PPMenuView_InvestigationPortraitItem x) => x.CharacterId == characterKeyword.CharacterId);
				if (pPMenuView_InvestigationPortraitItem == null)
				{
					continue;
				}
				pPMenuView_InvestigationPortraitItem.UpdateBadgeIcon(HasNewKeywords(characterKeyword));
				if (pPMenuView_InvestigationPortraitItem.CharacterId != m_SelectedCharacterId)
				{
					continue;
				}
				for (int num = 0; num < characterKeyword.KeyGroups.Count; num++)
				{
					PPKeyGroupKeywordModel keyGroupKeyword = characterKeyword.KeyGroups[num];
					PPMenuView_InvestigationKeywordGroupItem pPMenuView_InvestigationKeywordGroupItem = m_KeywordGroupItems.Find((PPMenuView_InvestigationKeywordGroupItem x) => x.KeywordGroupType == keyGroupKeyword.KeyGroupType);
					if (pPMenuView_InvestigationKeywordGroupItem == null)
					{
						continue;
					}
					pPMenuView_InvestigationKeywordGroupItem.UpdateBadgeIcon(HasNewKeywords(keyGroupKeyword));
					for (int num2 = 0; num2 < keyGroupKeyword.Keywords.Count; num2++)
					{
						PPKeywordModel keyword = keyGroupKeyword.Keywords[num2];
						PPMenuView_InvestigationKeywordDescItem pPMenuView_InvestigationKeywordDescItem = m_KeywordDescItems.Find((PPMenuView_InvestigationKeywordDescItem x) => x.Model == keyword);
						if (!(pPMenuView_InvestigationKeywordDescItem == null))
						{
							RefreshKeywordBadge(pPMenuView_InvestigationKeywordDescItem);
						}
					}
				}
			}
			if (m_ShameItem != null)
			{
				m_ShameItem.UpdateBadgeIcon(Singleton<PPMainApplication>.Instance.KeywordManager.IsShameValueNew);
			}
			if (m_HornyItem != null)
			{
				m_HornyItem.UpdateBadgeIcon(Singleton<PPMainApplication>.Instance.KeywordManager.IsHornyValueNew(m_HornyItem.ActorId));
			}
		}

		private void CheckSelectedCharacterHasNewKeywords()
		{
			if (string.IsNullOrEmpty(m_SelectedCharacterId))
			{
				return;
			}
			PPCharacterKeywordModel pPCharacterKeywordModel = m_CharacterKeywords.FirstOrDefault((PPCharacterKeywordModel x) => x.CharacterId == m_SelectedCharacterId);
			m_SelectedPortraitItem.UpdateBadgeIcon(HasNewKeywords(pPCharacterKeywordModel));
			if (string.IsNullOrEmpty(m_SelectedKeywordGroupType))
			{
				return;
			}
			PPKeyGroupKeywordModel pPKeyGroupKeywordModel = pPCharacterKeywordModel.KeyGroups.FirstOrDefault((PPKeyGroupKeywordModel x) => x.KeyGroupType == m_SelectedKeywordGroupType);
			if (pPKeyGroupKeywordModel != null)
			{
				m_SelectedKeywordGroupItem.UpdateBadgeIcon(HasNewKeywords(pPKeyGroupKeywordModel));
				if (!(m_SelectedKeywordDescItem == null))
				{
					RefreshKeywordBadge(m_SelectedKeywordDescItem);
				}
			}
		}

		public void HandleCloseClick()
		{
			OnCancel();
		}

		public override void OnCancel()
		{
			m_OnCancel?.Invoke();
			base.OnCancel();
		}
	}
}
