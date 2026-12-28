using System;

namespace LuXuan.DialogueSystem
{
	[Serializable]
	public sealed class DialoguePortraitDisplayType : IEquatable<DialoguePortraitDisplayType>
	{
		public string Id;

		public DialoguePortraitDisplayType()
		{
			Id = string.Empty;
		}

		public DialoguePortraitDisplayType(string id)
		{
			Id = id;
		}

		public bool Equals(DialoguePortraitDisplayType other)
		{
			if ((object)other == null)
			{
				return false;
			}
			return Id == other.Id;
		}

		public override bool Equals(object obj)
		{
			if (obj is DialoguePortraitDisplayType other)
			{
				return Equals(other);
			}
			return false;
		}

		public static bool operator ==(DialoguePortraitDisplayType left, DialoguePortraitDisplayType right)
		{
			if ((object)left == null || (object)right == null)
			{
				return object.Equals(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(DialoguePortraitDisplayType left, DialoguePortraitDisplayType right)
		{
			if ((object)left == null || (object)right == null)
			{
				return !object.Equals(left, right);
			}
			return !left.Equals(right);
		}

		public override int GetHashCode()
		{
			return Id.GetHashCode();
		}

		public override string ToString()
		{
			return Id;
		}

		public static bool IsNullOrEmpty(DialoguePortraitDisplayType value)
		{
			if (!(value == null))
			{
				return string.IsNullOrEmpty(value.Id);
			}
			return true;
		}
	}
}
