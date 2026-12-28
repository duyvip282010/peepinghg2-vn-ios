using System;
using UnityEngine.Events;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestEvent : UnityEvent<Quest>
	{
	}
}
