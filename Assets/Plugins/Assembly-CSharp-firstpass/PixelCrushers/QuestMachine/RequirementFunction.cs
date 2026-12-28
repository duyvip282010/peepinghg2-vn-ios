using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public abstract class RequirementFunction : ScriptableObject
	{
		public abstract string typeName { get; }

		public abstract bool IsTrue(WorldModel worldModel);
	}
}
