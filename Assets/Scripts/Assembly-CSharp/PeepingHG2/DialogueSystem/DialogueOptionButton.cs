using System;
using Febucci.UI.Core;
using LuXuan.DialogueSystem;
using LuXuan.UI;
using UnityEngine;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueOptionButton : LocalizedTextButton_TextMeshProUGUI
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private string _showAniName = "IsShowed";

		[SerializeField]
		private TypewriterCore _typewriter;

		private int _index;

		private Action<int> _onOptionSelected;

		public void Show(DialogueString option, int index, Action<int> onOptionSelected)
		{
			_index = index;
			_onOptionSelected = onOptionSelected;
			SetTextProperties(option.LocalizedText);
			_animator.SetBool(_showAniName, value: true);
			_typewriter.ShowText(option.LocalizedText.Text);
			_typewriter.StartShowingText();
		}

		public void Hide()
		{
			if (_animator.GetBool(_showAniName))
			{
				_animator.SetBool(_showAniName, value: false);
			}
			if (_typewriter.isShowingText)
			{
				_typewriter.StopShowingText();
			}
		}

		public override void Press(bool notifyEvent, bool playAudio = true)
		{
			base.Press(notifyEvent, playAudio);
			_onOptionSelected?.Invoke(_index);
		}
	}
}
