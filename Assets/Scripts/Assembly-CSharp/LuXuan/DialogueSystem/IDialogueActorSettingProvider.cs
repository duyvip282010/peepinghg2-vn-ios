using System;
using System.Collections.Generic;

namespace LuXuan.DialogueSystem
{
	public interface IDialogueActorSettingProvider : IDisposable
	{
		IDialogueActorSettings Get(DialogueActorId actor);

		IEnumerable<IDialogueActorSettings> GetAll();
	}
}
