using System;

namespace LuXuan.DialogueSystem
{
	[Serializable]
	public class DialogueUiType : IEquatable<DialogueUiType>
	{
		public string Id;

		public DialogueUiType()
		{
			Id = string.Empty;
		}

		public DialogueUiType(string id)
		{
			Id = id;
		}

		public bool Equals(DialogueUiType other)
		{
			if ((object)other == null)
			{
				return false;
			}
			return Id == other.Id;
		}

		public override bool Equals(object obj)
		{
			if (obj is DialogueUiType other)
			{
				return Equals(other);
			}
			return false;
		}

		public static bool operator ==(DialogueUiType left, DialogueUiType right)
		{
			if ((object)left == null || (object)right == null)
			{
				return object.Equals(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(DialogueUiType left, DialogueUiType right)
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

		public static implicit operator string(DialogueUiType value)
		{
			return value.Id;
		}

		public static explicit operator DialogueUiType(string id)
		{
			return new DialogueUiType(id);
		}

		public override string ToString()
		{
			return Id;
		}

		public static bool IsNullOrEmpty(DialogueUiType value)
		{
			if (!(value == null))
			{
				return string.IsNullOrEmpty(value.Id);
			}
			return true;
		}
	}
}
