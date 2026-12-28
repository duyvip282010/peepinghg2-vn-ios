using System;
using System.Collections.Generic;
using LuXuan.Localization;
using LuXuan.UI;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.InvestigationNotes
{
	public class InvestigationNoteInfoGroupUI : MonoBehaviour
	{
		[SerializeField]
		private List<InvestigationNoteInfoGroupToggle> _infoGroupToggles;

		[SerializeField]
		private LToggleGroup _infoGroupToggleGroup;

		[SerializeField]
		private RectTransform _infoGroupRectTransform;

		[SerializeField]
		private LayoutGroup _infoGroupLayoutGroup;

		[SerializeField]
		private string _infoGroupToggleTextSettingKey = "Generic_Bold";

		[SerializeField]
		private InvestigationNoteKeywordUI _keywordUI;

		private readonly List<InvestigationNoteInfoGroupToggle> _activedInfoGroupToggles = new List<InvestigationNoteInfoGroupToggle>();

		private ILocalizationService _localizationService;

		public InvestigationNoteInfoGroupToggle LastInfoGroupToggle { get; private set; }

		public event Action OnKeywordNotNewOne;

		public void SetLocalizationService(ILocalizationService localizationService)
		{
			_localizationService = localizationService;
			_keywordUI.SetLocalizationService(localizationService);
		}

		public void ResetContent()
		{
			foreach (InvestigationNoteInfoGroupToggle infoGroupToggle in _infoGroupToggles)
			{
				infoGroupToggle.SetInteractable(interactable: true);
			}
			_infoGroupToggleGroup.ClearCurrentToggle();
		}

		public void RestoreToLastState()
		{
			InvestigationNoteInfoGroupToggle investigationNoteInfoGroupToggle = SwitchToLastInfoGroupToggle(fallback: true, notifyEvent: false, playAudio: false, instantTransition: true);
			if (investigationNoteInfoGroupToggle != null)
			{
				CreateNoteKeywords(investigationNoteInfoGroupToggle);
			}
		}

		public void SetOnKeywordNotNewOneAction(Action action)
		{
			OnKeywordNotNewOne = action;
		}

		public void ActivateInfoGroupToggle(InvestigationNoteInfoGroupType groupType, bool activate)
		{
			InvestigationNoteInfoGroupToggle infoGroupToggle = _infoGroupToggles.Find((InvestigationNoteInfoGroupToggle toggle) => toggle.GroupType == groupType);
			ActivateInfoGroupToggleInternal(infoGroupToggle, activate);
		}

		public void ActivateAllInfoGroupToggles(bool activate)
		{
			foreach (InvestigationNoteInfoGroupToggle infoGroupToggle in _infoGroupToggles)
			{
				ActivateInfoGroupToggleInternal(infoGroupToggle, activate);
			}
		}

		private void ActivateInfoGroupToggleInternal(InvestigationNoteInfoGroupToggle infoGroupToggle, bool activate)
		{
			if (infoGroupToggle == null)
			{
				return;
			}
			infoGroupToggle.Activate(activate);
			if (activate)
			{
				if (!_activedInfoGroupToggles.Contains(infoGroupToggle))
				{
					_activedInfoGroupToggles.Add(infoGroupToggle);
				}
			}
			else
			{
				_activedInfoGroupToggles.Remove(infoGroupToggle);
			}
		}

		public void SetInfoGroupToggle(InvestigationNoteInfoGroup infoGroupData)
		{
			InvestigationNoteInfoGroupToggle infoGroupToggle = _infoGroupToggles.Find((InvestigationNoteInfoGroupToggle toggle) => toggle.GroupType == infoGroupData.GroupType);
			if (!(infoGroupToggle != null))
			{
				return;
			}
			LocalizedTextProperty text = new LocalizedTextProperty
			{
				TextSetting = _localizationService.GetLocalizedTextSetting(_infoGroupToggleTextSettingKey)
			};
			infoGroupToggle.SetData(infoGroupData);
			infoGroupToggle.SetText(text);
			infoGroupToggle.ShowGotNewOneTip(infoGroupData.HaveAnyNewKeyword());
			infoGroupToggle.SetOnSwitchAction((bool isOn) =>
			{
				if (isOn)
				{
					CreateNoteKeywords(infoGroupToggle);
					LastInfoGroupToggle = infoGroupToggle;
				}
			});
		}

		private void CreateNoteKeywords(InvestigationNoteInfoGroupToggle infoGroupToggle)
		{
			_keywordUI.RecycleAllActiveKeywordButtons();
			InvestigationNoteInfoGroup data = infoGroupToggle.GetData();
			if (data.HaveAnyKeyword())
			{
				for (int i = 0; i < data.KeywordCount; i++)
				{
					if (data.TryGetKeywordByOrder(i, out var kData))
					{
						if (data.HaveKeyword(kData))
						{
							string contentString = kData.GetContentString();
							_keywordUI.CreateKeywordButton(contentString, kData.IsNew(), interactable: true, OnNotNewOne, null);
						}
						continue;
					}
					throw new Exception($"InvestigationNotes.SwitchNoteKeyword: 找不到 Order 為 {i} 的 Keyword 資料。");
					void OnNotNewOne()
					{
						kData.SetNew(isNew: false);
						CheckIfCurrentInfoGroupToggleHaveNewKeyword();
						OnKeywordNotNewOne?.Invoke();
					}
				}
				_keywordUI.WiredKeywordButtonNavigation(infoGroupToggle);
			}
			else
			{
				_keywordUI.CreateNoKeywordButton();
			}
			_keywordUI.RebuildLayout();
		}

		public InvestigationNoteInfoGroupToggle SwitchToActivedInfoGroupToggle(int index, bool notifyEvent = true, bool playAudio = true, bool instantTransition = false)
		{
			if (index < 0 || index >= _activedInfoGroupToggles.Count)
			{
				return null;
			}
			InvestigationNoteInfoGroupToggle investigationNoteInfoGroupToggle = _activedInfoGroupToggles[index];
			_infoGroupToggleGroup.SwitchToToggle(investigationNoteInfoGroupToggle, ignoreSameToggle: true, notifyEvent, playAudio, instantTransition);
			return investigationNoteInfoGroupToggle;
		}

		public InvestigationNoteInfoGroupToggle SwitchToLastInfoGroupToggle(bool fallback, bool notifyEvent = true, bool playAudio = true, bool instantTransition = false)
		{
			if (LastInfoGroupToggle == null || !LastInfoGroupToggle.IsActived)
			{
				if (fallback)
				{
					LastInfoGroupToggle = SwitchToActivedInfoGroupToggle(0, notifyEvent, playAudio, instantTransition);
					return LastInfoGroupToggle;
				}
				return null;
			}
			_infoGroupToggleGroup.SwitchToToggle(LastInfoGroupToggle, ignoreSameToggle: true, notifyEvent, playAudio, instantTransition);
			return LastInfoGroupToggle;
		}

		public void CheckIfCurrentInfoGroupToggleHaveNewKeyword()
		{
			if (LastInfoGroupToggle != null)
			{
				LastInfoGroupToggle.CheckIfHaveAnyNewKeyword();
			}
		}

		public void RebuildLayout()
		{
			_infoGroupLayoutGroup.enabled = true;
			LayoutRebuilder.ForceRebuildLayoutImmediate(_infoGroupRectTransform);
			_infoGroupLayoutGroup.enabled = false;
		}
	}
}
