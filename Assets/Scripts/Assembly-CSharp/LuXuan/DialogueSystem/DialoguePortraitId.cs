using System;

namespace LuXuan.DialogueSystem
{
	[Serializable]
	public sealed class DialoguePortraitId : IEquatable<DialoguePortraitId>
	{
		public string Id;

		public DialoguePortraitId()
		{
			Id = string.Empty;
		}

		public DialoguePortraitId(string id)
		{
			Id = id;
		}

		public bool Equals(DialoguePortraitId other)
		{
			if ((object)other == null)
			{
				return false;
			}
			return Id == other.Id;
		}

		public override bool Equals(object obj)
		{
			if (obj is DialoguePortraitId other)
			{
				return Equals(other);
			}
			return false;
		}

		public static bool operator ==(DialoguePortraitId left, DialoguePortraitId right)
		{
			if ((object)left == null || (object)right == null)
			{
				return object.Equals(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(DialoguePortraitId left, DialoguePortraitId right)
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

		public static implicit operator string(DialoguePortraitId value)
		{
			return value.Id;
		}

		public static explicit operator DialoguePortraitId(string id)
		{
			return new DialoguePortraitId(id);
		}

		public override string ToString()
		{
			return Id;
		}

		public bool IsEmpty()
		{
			return string.IsNullOrEmpty(Id);
		}

		public static bool IsNullOrEmpty(DialoguePortraitId value)
		{
			if (!(value == null))
			{
				return string.IsNullOrEmpty(value.Id);
			}
			return true;
		}
	}
}
