using System;
using Common.Utilities;
using LuXuan.Localization;
using PeepingHG2;
using PeepingHG2.Manager;
using UnityEngine.Localization;

namespace LuXuan.DialogueSystem
{
	public class StartDialogueLineUseCase : IStartDialogueLineUseCase
	{
		private readonly IDialogueTextFormatter _textFormatter;

		private readonly IDialogueActorSettingProvider _actorSettingProvider;

		public event Action<DialogueActor, DialogueString, Action> OnDialogueLineStart;

		public StartDialogueLineUseCase(IDialogueActorSettingProvider actorSettingProvider, IDialogueNodeEditorMediator nodeEditorMediator, IDialogueTextFormatter textFormatter)
		{
			_textFormatter = textFormatter;
			_actorSettingProvider = actorSettingProvider;
			nodeEditorMediator.SetOnDialogueLineStartAction(StartDialogueLine);
		}

		public void StartDialogueLine(DialogueActorId actorId, DialogueStringParams dialogueLineParams, Action onFinish)
		{
			if (DialogueActorId.IsNullOrEmpty(actorId))
			{
				actorId = new DialogueActorId("Unknown");
			}
			_actorSettingProvider.Get(actorId);
			DialogueString name;
			if (actorId == "Protagonist" && _textFormatter.TryGetArgument("ProtagonistName", out var value) && !string.IsNullOrEmpty(value))
			{
				name = new DialogueString(new LocalizedTextProperty
				{
					Text = value
				});
			}
			else if (Singleton<PPMainApplication>.Instance == null)
			{
				name = new DialogueString(new LocalizedTextProperty
				{
					Text = GetActorNameWithoutMainApp(actorId)
				});
			}
			else
			{
				LocalizedString characterName = Singleton<PPMainApplication>.Instance.CharacterSettingManager.GetCharacterName(actorId);
				name = new DialogueString(new LocalizedTextProperty
				{
					Text = characterName.GetLocalizedString()
				});
			}
			DialogueActor arg = new DialogueActor(actorId, name);
			DialogueString arg2 = _textFormatter.Format(dialogueLineParams);
			PPAudioManager pPAudioManager = null;
			if (Singleton<PPMainApplication>.Instance != null)
			{
				pPAudioManager = Singleton<PPMainApplication>.Instance.AudioManager;
			}
			else if (Singleton<PPGalleryApplication>.Instance != null)
			{
				pPAudioManager = Singleton<PPGalleryApplication>.Instance.AudioManager;
			}
			pPAudioManager?.PlayVoiceByDialogueKey(dialogueLineParams.LocalizedText);
			OnDialogueLineStart?.Invoke(arg, arg2, onFinish);
			if (Singleton<PPMainApplication>.Instance != null)
			{
				Singleton<PPMainApplication>.Instance.DialogueHistoryManager?.Append(actorId, dialogueLineParams.LocalizedText);
			}
			else if (Singleton<PPGalleryApplication>.Instance != null)
			{
				Singleton<PPGalleryApplication>.Instance.DialogueHistoryManager?.Append(actorId, dialogueLineParams.LocalizedText);
			}
		}

		private string GetActorNameWithoutMainApp(DialogueActorId actorId)
		{
			if (Singleton<PPGalleryApplication>.Instance != null)
			{
				return Singleton<PPGalleryApplication>.Instance.GetActorName(actorId);
			}
			return PPExtension.GetUILocalizedText("CharacterFallbackName_Protagonist");
		}
	}
}
