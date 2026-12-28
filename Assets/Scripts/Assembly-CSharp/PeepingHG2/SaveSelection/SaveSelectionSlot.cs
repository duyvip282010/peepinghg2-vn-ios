using System;
using LuXuan.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace PeepingHG2.SaveSelection
{
	public class SaveSelectionSlot : MonoBehaviour, ISaveSelectionSlot
	{
		[SerializeField]
		private GameObject _emptyRoot;

		[SerializeField]
		private GameObject _notEmptyRoot;

		[SerializeField]
		private TextMeshProUGUI _slotIndexText;

		[SerializeField]
		private LocalizeStringEvent _emptyTextEvent;

		[SerializeField]
		private TextMeshProUGUI _playerNameText;

		[SerializeField]
		private TextMeshProUGUI _saveTimeText;

		[SerializeField]
		private TextMeshProUGUI _ownMoneyText;

		[SerializeField]
		private LocalizeStringEvent _jobTitleTextEvent;

		[SerializeField]
		private RecordLastSelectableButton _confirmButton;

		[SerializeField]
		private RecordLastSelectableButton _deleteButton;

		private SaveSelectionInfo _saveInfo;

		public bool IsInteractable => _confirmButton.interactable;

		public GameObject ConfirmButton => _confirmButton.gameObject;

		private void OnDisable()
		{
			ResetConfirmButton();
			ResetDeleteButton();
		}

		public void SetSlotInfo(SaveSelectionInfo slotInfo)
		{
			_saveInfo = slotInfo;
			if (_slotIndexText != null)
			{
				_slotIndexText.text = slotInfo.SlotIndexText;
			}
			if (slotInfo.GameInfo.IsEmpty)
			{
				if (_emptyTextEvent != null)
				{
					_emptyTextEvent.StringReference = slotInfo.EmptyText;
				}
				if (!_emptyRoot.activeSelf)
				{
					_emptyRoot.SetActive(value: true);
				}
				if (_notEmptyRoot.activeSelf)
				{
					_notEmptyRoot.SetActive(value: false);
				}
				return;
			}
			if (_emptyRoot.activeSelf)
			{
				_emptyRoot.SetActive(value: false);
			}
			if (!_notEmptyRoot.activeSelf)
			{
				_notEmptyRoot.SetActive(value: true);
			}
			if (_playerNameText != null)
			{
				_playerNameText.text = slotInfo.GameInfo.PlayerNameText;
			}
			if (_saveTimeText != null)
			{
				_saveTimeText.text = slotInfo.GameInfo.SaveTimeText;
			}
			if (_ownMoneyText != null)
			{
				_ownMoneyText.text = slotInfo.GameInfo.OwnMoneyText;
			}
			if (_jobTitleTextEvent != null)
			{
				_jobTitleTextEvent.StringReference = slotInfo.GameInfo.JobTitleText;
			}
		}

		public void SetConfirmButton(bool interactable, Action<SaveSelectionInfo> clickAction)
		{
			_confirmButton.interactable = interactable;
			if (interactable)
			{
				_confirmButton.SetOnClickAction(() =>
				{
					clickAction(_saveInfo);
				});
			}
		}

		public void ResetConfirmButton()
		{
			if (_confirmButton.interactable)
			{
				_confirmButton.interactable = false;
			}
			_confirmButton.ResetOnClickAction();
		}

		public void SetDeleteButton(bool active, Action<SaveSelectionInfo> clickAction)
		{
			if (_deleteButton.gameObject.activeSelf != active)
			{
				_deleteButton.gameObject.SetActive(active);
			}
			if (active)
			{
				_deleteButton.SetOnClickAction(() =>
				{
					clickAction(_saveInfo);
				});
			}
		}

		public void ResetDeleteButton()
		{
			if (_deleteButton.gameObject.activeSelf)
			{
				_deleteButton.gameObject.SetActive(value: false);
			}
			_deleteButton.ResetOnClickAction();
		}

		public void SetRecordLastSelectable(IRecordLastSelectable lastSelectable)
		{
			_confirmButton.SetRecordLastSelectable(lastSelectable);
			_deleteButton.SetRecordLastSelectable(lastSelectable);
		}
	}
}
