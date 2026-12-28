using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public interface IQuestMachineID
	{
		StringField id { get; }

		StringField displayName { get; }

		Sprite image { get; }
	}
}
