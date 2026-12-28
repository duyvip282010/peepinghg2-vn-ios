using System;
using System.Collections.Generic;
using LuXuan.Localization;
using LuXuan.UI;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.SaveSelection
{
	public class SaveSelectionMenu : CanvasOpenClose, IRecordLastSelectable
	{
		private IDisposable[] _menuOpenDisposables;

		[Tooltip("離開的按鈕。")]
		[SerializeField]
		private LButton _cancelButton;

		[Header("Save Selection")]
		[SerializeField]
		private LocalizedText_TextMeshProUGUI _titleText;

		[SerializeField]
		private LocalizedTextField _titleTextField;

		private ReadOnlyLocalizedTextReactiveProperty _titleText_Reactive;

		[SerializeField]
		private GameObject _saveSlotPrefab;

		[SerializeField]
		private RectTransform _saveSlotParent;

		[SerializeField]
		private ScrollRect _saveSlotScrollRect;

		[SerializeField]
		private LayoutGroup _saveSlotLayoutGroup;

		[SerializeField]
		private ContentSizeFitter _saveSlotContentSizeFitter;

		private readonly List<ISaveSelectionSlot> _saveSlots = new List<ISaveSelectionSlot>();

		private GameObject _lastSelectedGameObject;

		public override GameObject FirstFocusWhenInteractable
		{
			get
			{
				if (_lastSelectedGameObject != null && _lastSelectedGameObject.activeInHierarchy)
				{
					return _lastSelectedGameObject;
				}
				if (_saveSlots.Count > 0)
				{
					for (int i = 0; i < _saveSlots.Count; i++)
					{
						if (_saveSlots[i].IsInteractable)
						{
							return _saveSlots[i].ConfirmButton;
						}
					}
				}
				return _cancelButton.gameObject;
			}
		}

		public void SetLocalization(ILocalizationService localizationService)
		{
			_titleText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _titleTextField);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_titleText_Reactive.Dispose();
			DisposeOpenClose();
		}

		protected override void OnOpening()
		{
			base.OnOpening();
			RebuildSaveSlotLayout();
			ScrollToInteractableButton();
			_cancelButton.SetOnClickAction(OnCancel);
			_menuOpenDisposables = new IDisposable[1] { _titleText_Reactive.Subscribe(SetTitleText) };
		}

		protected override void OnAfterClosed()
		{
			base.OnAfterClosed();
			foreach (ISaveSelectionSlot saveSlot in _saveSlots)
			{
				saveSlot.ResetConfirmButton();
				saveSlot.ResetDeleteButton();
			}
			_cancelButton.ResetOnClickAction();
			DisposeOpenClose();
		}

		private void ScrollToInteractableButton()
		{
			for (int i = 0; i < _saveSlots.Count; i++)
			{
				if (_saveSlots[i].IsInteractable)
				{
					_saveSlotScrollRect.verticalNormalizedPosition = 1f - 1f / (float)(_saveSlots.Count - 1) * (float)i;
					return;
				}
			}
			_saveSlotScrollRect.verticalNormalizedPosition = 1f;
		}

		private void DisposeOpenClose()
		{
			if (_menuOpenDisposables != null)
			{
				IDisposable[] menuOpenDisposables = _menuOpenDisposables;
				for (int i = 0; i < menuOpenDisposables.Length; i++)
				{
					menuOpenDisposables[i].Dispose();
				}
			}
		}

		public override void OnCancel()
		{
			Close(instant: false);
		}

		public void SetTitleText(LocalizedTextProperty textProperty)
		{
			_titleText.SetTextProperties(textProperty);
		}

		public void InstantiateSaveSlots(int slotCount)
		{
			int num = slotCount - _saveSlots.Count;
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(_saveSlotPrefab, _saveSlotParent);
					gameObject.name = $"SaveSlot ({_saveSlots.Count})";
					ISaveSelectionSlot component = gameObject.GetComponent<ISaveSelectionSlot>();
					component.SetRecordLastSelectable(this);
					_saveSlots.Add(component);
				}
			}
		}

		private void RebuildSaveSlotLayout()
		{
			_saveSlotLayoutGroup.enabled = true;
			_saveSlotContentSizeFitter.enabled = true;
			LayoutRebuilder.ForceRebuildLayoutImmediate(_saveSlotParent);
			_saveSlotLayoutGroup.enabled = false;
			_saveSlotContentSizeFitter.enabled = false;
		}

		public ISaveSelectionSlot GetSaveSlot(int i)
		{
			return _saveSlots[i];
		}

		public void RecordLastSelectedGameObject(GameObject lastSelectedGameObject)
		{
			_lastSelectedGameObject = lastSelectedGameObject;
		}
	}
}
