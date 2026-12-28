using System;
using LuXuan.Localization;
using UnityEngine;

namespace LuXuan.DialogueSystem.Unity
{
	public abstract class DialogueSubtitleUI_Mono : MonoBehaviour, IDialogueSubtitleUI, IDisposable
	{
		public abstract bool IsShowing { get; }

		public abstract bool IsShowed { get; protected set; }

		public abstract bool IsSkippable { get; }

		public bool IsAdvanceLocked { get; private set; }

		public void SetAdvanceLocked(bool isLocked)
		{
			if (IsAdvanceLocked != isLocked)
			{
				IsAdvanceLocked = isLocked;
				OnAdvanceLockChanged(isLocked);
			}
		}

		protected void ClearAdvanceLock()
		{
			IsAdvanceLocked = false;
		}

		protected virtual void OnAdvanceLockChanged(bool isLocked)
		{
		}

		public abstract void Dispose();

		public abstract void ResetSubtitle();

		public abstract void Show(DialogueString actorName, ILocalizationService localizationService, DialogueString subtitle, Action onFinish);

		public abstract void Hide();

		public abstract void SkipShowing();

		public abstract void AdvanceDialogue();

		public abstract void SetAdvanceTip(bool isShow);
	}
}
