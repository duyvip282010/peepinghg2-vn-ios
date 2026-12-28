using System;

namespace LuXuan.DialogueSystem
{
	public class SetDialoguePortraitUseCase : ISetDialoguePortraitUseCase
	{
		private readonly IDialogueActorSettingProvider _actorSettingProvider;

		private readonly IDialoguePortraitParamsUpdater _paramsUpdater;

		public event Action<DialogueActorId, DialoguePortraitParams> OnSetDialoguePortrait;

		public SetDialoguePortraitUseCase(IDialogueActorSettingProvider actorSettingProvider, IDialogueNodeEditorMediator nodeEditorMediator, IDialoguePortraitParamsUpdater paramsUpdater)
		{
			_actorSettingProvider = actorSettingProvider;
			_paramsUpdater = paramsUpdater;
			nodeEditorMediator.SetOnSetDialoguePortraitAction(SetDialoguePortrait);
		}

		public void SetDialoguePortrait(DialogueActorId actorId, DialoguePortraitParams portraitParams)
		{
			if (DialogueActorId.IsNullOrEmpty(actorId))
			{
				actorId = new DialogueActorId("Unknown");
			}
			IDialogueActorSettings dialogueActorSettings = _actorSettingProvider.Get(actorId);
			portraitParams = _paramsUpdater.UpdateParams(actorId, portraitParams);
			DialoguePortraitSettings portraitSettings = dialogueActorSettings.GetPortraitSettings(portraitParams.PortraitId);
			portraitParams.PortraitType = portraitSettings.PortraitType;
			portraitParams.PortraitAssetPath = portraitSettings.PortraitAssetPath;
			OnSetDialoguePortrait?.Invoke(actorId, portraitParams);
		}
	}
}
