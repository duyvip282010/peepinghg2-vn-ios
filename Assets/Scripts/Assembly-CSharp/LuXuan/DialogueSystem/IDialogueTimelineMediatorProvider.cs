using System.Collections.Generic;

namespace LuXuan.DialogueSystem
{
	public interface IDialogueTimelineMediatorProvider
	{
		IEnumerable<IDialogueTimelineMediator> GetAll();
	}
}
