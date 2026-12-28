using UnityEngine;

namespace LuXuan.DialogueSystem.Unity
{
	public class DialoguePortraitAppender : MonoBehaviour
	{
		[SerializeField]
		private DialoguePortraitDisplayType _displayType;

		[SerializeReference]
		[SubclassSelector]
		private IDialoguePortraitHandler[] _handlers;

		public DialoguePortraitDisplayType DisplayType => _displayType;

		private void Awake()
		{
			IDialoguePortraitHandler[] handlers = _handlers;
			for (int i = 0; i < handlers.Length; i++)
			{
				handlers[i].Initialize();
			}
		}

		public void ResetHandler()
		{
			IDialoguePortraitHandler[] handlers = _handlers;
			for (int i = 0; i < handlers.Length; i++)
			{
				handlers[i].Reset();
			}
		}

		public void Activate(bool active)
		{
			IDialoguePortraitHandler[] handlers = _handlers;
			for (int i = 0; i < handlers.Length; i++)
			{
				handlers[i].Activate(active);
			}
		}

		public void Attach(DialogueActorId actor, IDialoguePortraitLoader loader, DialoguePortraitType type, DialoguePortraitId id, string assetPath, DialoguePortraitSkinId skinId, DialoguePortraitEmotionId[] emotionIds)
		{
			IDialoguePortraitHandler[] handlers = _handlers;
			foreach (IDialoguePortraitHandler dialoguePortraitHandler in handlers)
			{
				if (dialoguePortraitHandler.PortraitType == type)
				{
					dialoguePortraitHandler.Activate(active: true);
					dialoguePortraitHandler.Attach(actor, loader, id, assetPath, skinId, emotionIds);
				}
				else
				{
					dialoguePortraitHandler.Activate(active: false);
				}
			}
		}
	}
}
