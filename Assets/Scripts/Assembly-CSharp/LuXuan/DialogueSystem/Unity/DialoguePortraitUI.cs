using UnityEngine;

namespace LuXuan.DialogueSystem.Unity
{
	public class DialoguePortraitUI : MonoBehaviour
	{
		[Tooltip("選填")]
		[SerializeField]
		private DialoguePortraitAppender[] _appenders;

		public void ResetPortrait()
		{
			DialoguePortraitAppender[] appenders = _appenders;
			foreach (DialoguePortraitAppender dialoguePortraitAppender in appenders)
			{
				if (!(dialoguePortraitAppender == null))
				{
					dialoguePortraitAppender.ResetHandler();
				}
			}
		}

		public void ActivatePortrait(DialogueActorId actor, DialoguePortraitParams pParams, IDialoguePortraitLoader loader)
		{
			DialoguePortraitAppender activedAppender;
			if (DialoguePortraitDisplayType.IsNullOrEmpty(pParams.DisplayType))
			{
				DeactivateAllAppender();
			}
			else if (TryActivateAppender(pParams.DisplayType, out activedAppender))
			{
				activedAppender.Attach(actor, loader, pParams.PortraitType, pParams.PortraitId, pParams.PortraitAssetPath, pParams.SkinId, pParams.EmotionIds);
			}
		}

		private bool TryActivateAppender(DialoguePortraitDisplayType displayType, out DialoguePortraitAppender activedAppender)
		{
			activedAppender = null;
			DialoguePortraitAppender[] appenders = _appenders;
			foreach (DialoguePortraitAppender dialoguePortraitAppender in appenders)
			{
				if (!(dialoguePortraitAppender == null))
				{
					if (dialoguePortraitAppender.DisplayType == displayType)
					{
						activedAppender = dialoguePortraitAppender;
						dialoguePortraitAppender.Activate(active: true);
					}
					else
					{
						dialoguePortraitAppender.Activate(active: false);
					}
				}
			}
			return activedAppender != null;
		}

		private void DeactivateAllAppender()
		{
			DialoguePortraitAppender[] appenders = _appenders;
			foreach (DialoguePortraitAppender dialoguePortraitAppender in appenders)
			{
				if (!(dialoguePortraitAppender == null))
				{
					dialoguePortraitAppender.Activate(active: false);
				}
			}
		}
	}
}
