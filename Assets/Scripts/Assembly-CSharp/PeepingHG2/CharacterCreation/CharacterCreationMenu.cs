using System;
using LuXuan.UI;
using TMPro;
using UnityEngine;

namespace PeepingHG2.CharacterCreation
{
	public class CharacterCreationMenu : CanvasOpenClose
	{
		[Header("Character Creation Menu")]
		[Tooltip("輸入角色名稱的欄位。")]
		[SerializeField]
		private TMP_InputField _characterNameInputField;

		[Tooltip("創建角色的按鈕。")]
		[SerializeField]
		private CreateCharacterButton _createCharacterButton;

		public Action OnButtonPressed_CreateCharacter;

		[Tooltip("離開的按鈕。")]
		[SerializeField]
		private LButton _cancelButton;

		public override GameObject FirstFocusWhenInteractable => _createCharacterButton.gameObject;

		private void Awake()
		{
			_createCharacterButton.Set(_characterNameInputField);
		}

		private void OnEnable()
		{
			_cancelButton.SetOnClickAction(OnCancel);
			_createCharacterButton.SetOnClickAction(() =>
			{
				OnButtonPressed_CreateCharacter?.Invoke();
			});
		}

		private void OnDisable()
		{
			_cancelButton.ResetOnClickAction();
			_createCharacterButton.ResetOnClickAction();
		}

		protected override void OnBeforeOpened()
		{
			base.OnBeforeOpened();
			_createCharacterButton.SetContent();
		}

		protected override void OnAfterClosed()
		{
			base.OnAfterClosed();
			_characterNameInputField.text = "";
			_createCharacterButton.ResetContent();
		}

		public override void OnCancel()
		{
			Close(instant: false);
		}
	}
}
