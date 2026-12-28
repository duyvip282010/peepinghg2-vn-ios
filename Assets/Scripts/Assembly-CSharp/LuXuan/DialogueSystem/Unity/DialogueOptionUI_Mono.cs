using System;
using LuXuan.Localization;
using UnityEngine;

namespace LuXuan.DialogueSystem.Unity
{
	public abstract class DialogueOptionUI_Mono : MonoBehaviour, IDialogueOptionUI, IDisposable
	{
		public abstract bool IsShowing { get; }

		public abstract bool IsShowed { get; protected set; }

		public abstract void Dispose();

		public abstract void ResetOptions();

		public abstract void Show(ILocalizationService localizationService, DialogueOptions dialogueOptions, Action<int> onOptionSelected);

		public abstract void Hide();

		public abstract void FocusOption(int index);
	}
}
