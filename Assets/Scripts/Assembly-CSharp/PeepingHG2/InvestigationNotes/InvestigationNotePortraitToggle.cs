using System;
using LuXuan.Localization;
using LuXuan.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PeepingHG2.InvestigationNotes
{
	public class InvestigationNotePortraitToggle : LToggle
	{
		[SerializeField]
		private LScrollSnapPanel _scrollSnapPanel;

		[SerializeField]
		private Image _portraitImage;

		[SerializeField]
		private LocalizedText_TextMeshProUGUI _nameText;

		[SerializeField]
		private GameObject _gotNewOneTip;

		private IInvestigationNoteData _data;

		private Sprite _oriPortrait;

		public bool IsActived => gameObject.activeSelf;

		public bool IsNewOne => _data.IsPortraitKeywordNew();

		public ILScrollSnapPanel ScrollSnapPanel => _scrollSnapPanel;

		public event Action OnNotNewOne;

		public event Action<InvestigationNotePortraitToggle> OnMoveToOtherPortraitToggle;

		protected override void AwakeIfApplicationPlaying()
		{
			base.AwakeIfApplicationPlaying();
			_oriPortrait = _portraitImage.sprite;
			ShowGotNewOneTip(show: false);
		}

		public void Activate(bool activate)
		{
			if (gameObject.activeSelf != activate)
			{
				gameObject.SetActive(activate);
			}
		}

		public void SetOnNotNewOneAction(Action action)
		{
			OnNotNewOne = action;
		}

		public void SetOnMoveToOtherPortraitToggleAction(Action<InvestigationNotePortraitToggle> action)
		{
			OnMoveToOtherPortraitToggle = action;
		}

		public void SetInteractable(bool interactable)
		{
			if (interactable != base.interactable)
			{
				base.interactable = interactable;
			}
		}

		public void SetData(IInvestigationNoteData data)
		{
			_data = data;
		}

		public IInvestigationNoteData GetData()
		{
			return _data;
		}

		public void SetPortrait(Sprite portrait)
		{
			_portraitImage.sprite = portrait;
		}

		public void ResetPortrait()
		{
			_portraitImage.sprite = _oriPortrait;
		}

		public void SetName(LocalizedTextProperty name)
		{
			_nameText.SetTextProperties(name);
		}

		public bool IsShowingGotNewOneTip()
		{
			return _gotNewOneTip.activeSelf;
		}

		public void ShowGotNewOneTip(bool show)
		{
			if (_gotNewOneTip.activeSelf != show)
			{
				_gotNewOneTip.SetActive(show);
			}
		}

		public void CheckIfHaveAnyNewKeyword()
		{
			if (_data != null)
			{
				ShowGotNewOneTip(_data.HaveAnyNewKeyword());
			}
		}

		public override void OnMove(AxisEventData eventData)
		{
			base.OnMove(eventData);
			if (IsActive() && IsInteractable() && eventData.selectedObject.TryGetComponent<InvestigationNotePortraitToggle>(out var component))
			{
				OnMoveToOtherPortraitToggle?.Invoke(component);
			}
		}

		public override void OnPointerEnter(PointerEventData eventData)
		{
			base.OnPointerEnter(eventData);
			if (IsActive() && IsInteractable())
			{
				SetAsNotNewOne();
			}
		}

		public override void OnSelect(BaseEventData eventData)
		{
			base.OnSelect(eventData);
			if (IsActive() && IsInteractable())
			{
				SetAsNotNewOne();
			}
		}

		public void SetAsNotNewOne()
		{
			if (_data.IsPortraitKeywordNew())
			{
				_data.SetPortraitKeyword(isNew: false);
				ShowGotNewOneTip(_data.HaveAnyNewKeyword());
				OnNotNewOne?.Invoke();
			}
		}
	}
}
