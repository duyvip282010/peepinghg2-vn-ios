using System;
using LuXuan.Localization;
using LuXuan.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.InvestigationNotes
{
	[RequireComponent(typeof(RectTransform))]
	public class InvestigationNoteKeywordButton : LButton
	{
		[SerializeField]
		private LocalizedText_TextMeshProUGUI _text;

		[SerializeField]
		private GameObject _isNewTip;

		private RectTransform _rectTransform;

		public bool IsNewOne => _isNewTip.activeSelf;

		public RectTransform RectTransform
		{
			get
			{
				if (_rectTransform == null)
				{
					_rectTransform = GetComponent<RectTransform>();
				}
				return _rectTransform;
			}
		}

		public event Action OnNotNewOne;

		public event Action<InvestigationNoteKeywordButton> OnMoveToOtherKeywordButton;

		protected override void AwakeIfApplicationPlaying()
		{
			base.AwakeIfApplicationPlaying();
			ShowNewTip(show: false);
		}

		public void SetOnNotNewOneAction(Action action)
		{
			OnNotNewOne = action;
		}

		public void SetOnMoveToOtherKeywordButtonAction(Action<InvestigationNoteKeywordButton> action)
		{
			OnMoveToOtherKeywordButton = action;
		}

		public void SetInteractable(bool interactable)
		{
			if (interactable != base.interactable)
			{
				base.interactable = interactable;
			}
		}

		public void SetText(LocalizedTextProperty text)
		{
			_text.SetTextProperties(text);
		}

		public void ShowNewTip(bool show)
		{
			if (_isNewTip.activeSelf != show)
			{
				_isNewTip.SetActive(show);
			}
		}

		public override void OnMove(AxisEventData eventData)
		{
			base.OnMove(eventData);
			if (IsActive() && IsInteractable() && eventData.selectedObject.TryGetComponent<InvestigationNoteKeywordButton>(out var component))
			{
				OnMoveToOtherKeywordButton?.Invoke(component);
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
			if (IsNewOne)
			{
				ShowNewTip(show: false);
				OnNotNewOne?.Invoke();
			}
		}

		private bool IsClickable()
		{
			if (IsInteractable())
			{
				return !IsOnClickActionNull();
			}
			return false;
		}

		public override void OnPointerClick(PointerEventData eventData)
		{
			if (IsClickable())
			{
				base.OnPointerClick(eventData);
			}
		}

		public override void OnSubmit(BaseEventData eventData)
		{
			if (IsClickable())
			{
				base.OnSubmit(eventData);
			}
		}

		public override void OnPointerDown(PointerEventData eventData)
		{
			if (IsClickable())
			{
				base.OnPointerDown(eventData);
			}
		}

		public override void OnPointerUp(PointerEventData eventData)
		{
			if (IsClickable())
			{
				base.OnPointerUp(eventData);
			}
		}
	}
}
