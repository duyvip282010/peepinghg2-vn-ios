using System;
using System.Collections.Generic;
using LuXuan.Localization;
using LuXuan.UI;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.InvestigationNotes
{
	public class InvestigationNotePortraitUI : MonoBehaviour
	{
		[SerializeField]
		private InvestigationNotePortraitToggle _portraitTogglePrefab;

		[SerializeField]
		private LScrollRect _portraitToggleScrollRect;

		[SerializeField]
		private LScrollSnap _portraitToggleScrollSnap;

		[SerializeField]
		private ScrollRectScrollingNeededDetector _portraitToggleScrollableDetector;

		[SerializeField]
		private RectTransform _portraitToggleParent;

		[SerializeField]
		private LToggleGroup _portraitToggleGroup;

		[SerializeField]
		private LayoutGroup _portraitToggleLayoutGroup;

		[SerializeField]
		private ContentSizeFitter _portraitToggleContentSizeFitter;

		[SerializeField]
		private string _portraitToggleNameTextSettingKey = "Generic_Bold";

		[SerializeField]
		private InvestigationNoteInfoGroupUI _infoGroupUI;

		private readonly List<InvestigationNotePortraitToggle> _portraitToggles = new List<InvestigationNotePortraitToggle>();

		private readonly List<InvestigationNotePortraitToggle> _activedPortraitToggles = new List<InvestigationNotePortraitToggle>();

		private ILocalizationService _localizationService;

		public InvestigationNotePortraitToggle LastPortraitToggle { get; private set; }

		public event Action OnPortraitToggleNotNewOne;

		public void SetLocalizationService(ILocalizationService localizationService)
		{
			_localizationService = localizationService;
			_infoGroupUI.SetLocalizationService(localizationService);
		}

		public void ResetContent()
		{
			foreach (InvestigationNotePortraitToggle portraitToggle in _portraitToggles)
			{
				portraitToggle.SetInteractable(interactable: true);
				portraitToggle.ResetPortrait();
			}
			_portraitToggleGroup.ClearCurrentToggle();
			_infoGroupUI.ResetContent();
			_portraitToggleScrollSnap.SnapPanelToCurrentTarget(instant: true, notifyEvent: false);
			_portraitToggleScrollSnap.ClearPanels();
		}

		public void RestoreToLastState()
		{
			InvestigationNotePortraitToggle investigationNotePortraitToggle = SwitchToLastPortraitToggle(fallback: true, notifyEvent: false, playAudio: false, instantTransition: true);
			if (investigationNotePortraitToggle != null)
			{
				SetNoteInfoGroups(investigationNotePortraitToggle.GetData());
				_infoGroupUI.RestoreToLastState();
				_portraitToggleScrollSnap.SnapPanel(investigationNotePortraitToggle.ScrollSnapPanel, instant: true, notifyEvent: false);
			}
		}

		public void InstantiatePortraitToggles(int quantity)
		{
			for (int i = 0; i < quantity; i++)
			{
				InvestigationNotePortraitToggle investigationNotePortraitToggle = UnityEngine.Object.Instantiate(_portraitTogglePrefab, _portraitToggleParent);
				investigationNotePortraitToggle.name = $"PortraitToggle_{i + 1}";
				_portraitToggles.Add(investigationNotePortraitToggle);
				_portraitToggleGroup.AddToggle(investigationNotePortraitToggle);
				investigationNotePortraitToggle.SetOnNotNewOneAction(() =>
				{
					OnPortraitToggleNotNewOne?.Invoke();
				});
			}
		}

		public void ActivatePortraitToggle(int index, bool activate)
		{
			if (index < 0 || index >= _portraitToggles.Count)
			{
				return;
			}
			InvestigationNotePortraitToggle investigationNotePortraitToggle = _portraitToggles[index];
			investigationNotePortraitToggle.Activate(activate);
			if (activate)
			{
				if (!_activedPortraitToggles.Contains(investigationNotePortraitToggle))
				{
					_activedPortraitToggles.Add(investigationNotePortraitToggle);
				}
			}
			else
			{
				_activedPortraitToggles.Remove(investigationNotePortraitToggle);
			}
			if (!investigationNotePortraitToggle.TryGetComponent<ILScrollSnapPanel>(out var component))
			{
				return;
			}
			if (activate)
			{
				if (!_portraitToggleScrollSnap.Contains(component))
				{
					_portraitToggleScrollSnap.AddPanel(component);
				}
			}
			else
			{
				_portraitToggleScrollSnap.RemovePanel(component);
			}
		}

		public void SetPortraitToggle(int index, IInvestigationNoteData noteData)
		{
			if (index < 0 || index >= _portraitToggles.Count)
			{
				return;
			}
			InvestigationNotePortraitToggle portraitToggle = _portraitToggles[index];
			LocalizedTextProperty localizedTextProperty = new LocalizedTextProperty
			{
				Text = noteData.GetCharacterName(),
				TextSetting = _localizationService.GetLocalizedTextSetting(_portraitToggleNameTextSettingKey)
			};
			portraitToggle.SetData(noteData);
			if (noteData.TryGetCharacterPortrait(out var sprite))
			{
				portraitToggle.SetPortrait(sprite);
			}
			else
			{
				portraitToggle.ResetPortrait();
			}
			portraitToggle.SetName(localizedTextProperty);
			portraitToggle.ShowGotNewOneTip(noteData.HaveAnyNewKeyword());
			portraitToggle.SetOnMoveToOtherPortraitToggleAction((InvestigationNotePortraitToggle otherToggle) =>
			{
				_portraitToggleScrollSnap.SnapPanel(otherToggle.ScrollSnapPanel);
			});
			portraitToggle.SetOnSwitchAction((bool isOn) =>
			{
				if (isOn && LastPortraitToggle != portraitToggle)
				{
					SetNoteInfoGroups(noteData);
					_infoGroupUI.SwitchToActivedInfoGroupToggle(0);
					_portraitToggleScrollSnap.SnapPanel(portraitToggle.ScrollSnapPanel);
					LastPortraitToggle = portraitToggle;
				}
			});
		}

		private void SetNoteInfoGroups(IInvestigationNoteData noteData)
		{
			_infoGroupUI.ResetContent();
			_infoGroupUI.ActivateAllInfoGroupToggles(activate: false);
			InvestigationNoteInfoGroup[] infoGroups = noteData.GetInfoGroups();
			foreach (InvestigationNoteInfoGroup investigationNoteInfoGroup in infoGroups)
			{
				_infoGroupUI.ActivateInfoGroupToggle(investigationNoteInfoGroup.GroupType, activate: true);
				_infoGroupUI.SetInfoGroupToggle(investigationNoteInfoGroup);
			}
			_infoGroupUI.SetOnKeywordNotNewOneAction(() =>
			{
				CheckIfCurrentPortraitToggleHaveNewKeyword();
			});
			_infoGroupUI.RebuildLayout();
		}

		public InvestigationNotePortraitToggle SwitchToActivedPortraitToggle(int index, bool notifyEvent = true, bool playAudio = true, bool instantTransition = false)
		{
			if (index < 0 || index >= _activedPortraitToggles.Count)
			{
				return null;
			}
			InvestigationNotePortraitToggle investigationNotePortraitToggle = _activedPortraitToggles[index];
			if (investigationNotePortraitToggle.IsNewOne)
			{
				investigationNotePortraitToggle.SetAsNotNewOne();
			}
			_portraitToggleGroup.SwitchToToggle(investigationNotePortraitToggle, ignoreSameToggle: true, notifyEvent, playAudio, instantTransition);
			return investigationNotePortraitToggle;
		}

		public InvestigationNotePortraitToggle SwitchToLastPortraitToggle(bool fallback, bool notifyEvent = true, bool playAudio = true, bool instantTransition = false)
		{
			if (LastPortraitToggle == null || !LastPortraitToggle.IsActived)
			{
				if (fallback)
				{
					LastPortraitToggle = SwitchToActivedPortraitToggle(0, notifyEvent, playAudio, instantTransition);
					return LastPortraitToggle;
				}
				return null;
			}
			if (LastPortraitToggle.IsNewOne)
			{
				LastPortraitToggle.SetAsNotNewOne();
			}
			_portraitToggleGroup.SwitchToToggle(LastPortraitToggle, ignoreSameToggle: true, notifyEvent, playAudio, instantTransition);
			return LastPortraitToggle;
		}

		public void CheckIfCurrentPortraitToggleHaveNewKeyword()
		{
			if (LastPortraitToggle != null)
			{
				LastPortraitToggle.CheckIfHaveAnyNewKeyword();
			}
		}

		public bool IsAnyActivedPortraitToggleShowingNewKeyword()
		{
			return _activedPortraitToggles.Exists((InvestigationNotePortraitToggle toggle) => toggle.IsShowingGotNewOneTip());
		}

		public void ActivateScrollSnap(bool active)
		{
			if (_portraitToggleScrollSnap.enabled != active)
			{
				_portraitToggleScrollSnap.enabled = active;
			}
		}

		public void StopScrollableDetector()
		{
			_portraitToggleScrollableDetector.StopDetect();
		}

		public void RebuildLayout()
		{
			_portraitToggleLayoutGroup.enabled = true;
			_portraitToggleContentSizeFitter.enabled = true;
			LayoutRebuilder.ForceRebuildLayoutImmediate(_portraitToggleParent);
			_portraitToggleLayoutGroup.enabled = false;
			_portraitToggleContentSizeFitter.enabled = false;
			_portraitToggleScrollRect.Rebuild(CanvasUpdate.PostLayout);
			bool isHorizontalScrollingNeeded = _portraitToggleScrollRect.IsHorizontalScrollingNeeded;
			_portraitToggleScrollSnap.UseInfiniteScrolling = isHorizontalScrollingNeeded;
			_portraitToggleScrollRect.ContentMovementType = ((!isHorizontalScrollingNeeded) ? LScrollRect.MovementType.Clamped : LScrollRect.MovementType.Unrestricted);
			_portraitToggleScrollableDetector.UpdateReactors();
			_portraitToggleScrollSnap.RebuildLayout();
		}
	}
}
