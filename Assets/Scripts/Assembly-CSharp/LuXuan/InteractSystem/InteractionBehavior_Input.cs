using System;

namespace LuXuan.InteractSystem
{
	[Serializable]
	[AddTypeMenu("Input", 0)]
	public struct InteractionBehavior_Input : IInteractionBehavior, IEquatable<IInteractionBehavior>
	{
		public string InputName;

		public InteractionBehavior_Input(string inputName)
		{
			InputName = inputName;
		}

		public override readonly int GetHashCode()
		{
			return InputName.GetHashCode();
		}

		public override readonly bool Equals(object obj)
		{
			if (obj is IInteractionBehavior other)
			{
				return Equals(other);
			}
			return false;
		}

		public readonly bool Equals(IInteractionBehavior other)
		{
			if (other is InteractionBehavior_Input interactionBehavior_Input)
			{
				return interactionBehavior_Input.InputName == InputName;
			}
			return false;
		}
	}
}
