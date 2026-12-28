using System;

namespace LuXuan.DialogueSystem
{
	public class SetDialogueUITypeUseCase : ISetDialogueUITypeUseCase
	{
		public event Action<DialogueUiType> OnSetDialogueUIType;

		public SetDialogueUITypeUseCase(IDialogueNodeEditorMediator nodeEditorMediator)
		{
			nodeEditorMediator.SetOnSetDialogueUITypeAction(SetDialogueUIType);
		}

		public void SetDialogueUIType(DialogueUiType uiType)
		{
			OnSetDialogueUIType?.Invoke(uiType);
		}
	}
}
