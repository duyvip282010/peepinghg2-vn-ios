using System;
using UnityEngine.Events;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestMachineSceneEvent
	{
		public string guid = string.Empty;

		public UnityEvent onExecute = new UnityEvent();
	}
}
