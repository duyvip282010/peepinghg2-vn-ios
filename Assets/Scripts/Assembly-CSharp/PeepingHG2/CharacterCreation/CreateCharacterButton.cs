using LuXuan.Audio;
using LuXuan.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.CharacterCreation
{
	public class CreateCharacterButton : LButton
	{
		[Tooltip("覆蓋存檔時的警告標題。")]
		[SerializeField]
		private LocalizedString overrideSave_Title;

		[Tooltip("覆蓋存檔時的警告訊息。")]
		[SerializeField]
		private LocalizedString overrideSave_Message;

		[Tooltip("覆蓋存檔時的警告訊息的選項：是。")]
		[SerializeField]
		private LocalizedString overrideSave_Option_Yes;

		[Tooltip("覆蓋存檔時的警告訊息的選項：否。")]
		[SerializeField]
		private LocalizedString overrideSave_Option_No;

		[Tooltip("覆蓋存檔時的警告訊息的音效：是。")]
		[SerializeField]
		private LAudioPool overrideSave_Audio_Yes;

		[Tooltip("覆蓋存檔時的警告訊息的音效：否。")]
		[SerializeField]
		private LAudioPool overrideSave_Audio_No;

		private TMP_InputField _characterNameInputField;

		public void Set(TMP_InputField characterNameInputField)
		{
			_characterNameInputField = characterNameInputField;
		}

		protected override void AwakeIfApplicationPlaying()
		{
			overrideSave_Audio_Yes.Initialize();
			overrideSave_Audio_No.Initialize();
			_characterNameInputField.onEndEdit.AddListener(OnInputFieldEndEdit);
		}

		protected override void OnDestroyIfApplicationPlaying()
		{
			base.OnDestroyIfApplicationPlaying();
			_characterNameInputField.onEndEdit.RemoveListener(OnInputFieldEndEdit);
			overrideSave_Audio_Yes.Dispose();
			overrideSave_Audio_No.Dispose();
		}

		public virtual void ResetContent()
		{
			interactable = false;
		}

		public virtual void SetContent()
		{
			OnInputFieldEndEdit(_characterNameInputField.text);
		}

		private void OnInputFieldEndEdit(string text)
		{
			interactable = !string.IsNullOrEmpty(text);
		}
	}
}
