using System;
using LuXuan.Localization;
using UnityEngine;
using UnityEngine.Localization;

namespace LuXuan.DialogueSystem.Unity
{
	[CreateAssetMenu(fileName = "DialogueActorSettings", menuName = "LuXuan/Dialogue/DialogueActorSettings")]
	public class DialogueActorSettings_ScriptableObject : ScriptableObject, IDialogueActorSettings
	{
		[SerializeField]
		private DialogueActorId _actor;

		[SerializeField]
		private LocalizedString _name;

		[SerializeField]
		private DialoguePortraitSettings[] _portraitSettings;

		public DialogueActorId Actor => _actor;

		public DialogueStringParams GetNameStringParams()
		{
			return new DialogueStringParams(new LocalizationKey((Guid)_name.TableReference, (long)_name.TableEntryReference), new LocalizationArguments(_name.Arguments, _name));
		}

		public DialoguePortraitSettings GetPortraitSettings(DialoguePortraitId id)
		{
			if (DialoguePortraitId.IsNullOrEmpty(id))
			{
				return default;
			}
			DialoguePortraitSettings[] portraitSettings = _portraitSettings;
			for (int i = 0; i < portraitSettings.Length; i++)
			{
				DialoguePortraitSettings result = portraitSettings[i];
				if (result.PortraitId == id)
				{
					return result;
				}
			}
			return default;
		}
	}
}
