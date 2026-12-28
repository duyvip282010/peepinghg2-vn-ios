using System;

namespace LuXuan.DialogueSystem
{
	[Serializable]
	public sealed class DialogueActorId : IEquatable<DialogueActorId>
	{
		public string Id;

		public DialogueActorId()
		{
			Id = string.Empty;
		}

		public DialogueActorId(string id)
		{
			Id = id;
		}

		public bool Equals(DialogueActorId other)
		{
			if ((object)other == null)
			{
				return false;
			}
			return Id == other.Id;
		}

		public override bool Equals(object obj)
		{
			if (obj is DialogueActorId other)
			{
				return Equals(other);
			}
			return false;
		}

		public static bool operator ==(DialogueActorId left, DialogueActorId right)
		{
			if ((object)left == null || (object)right == null)
			{
				return object.Equals(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(DialogueActorId left, DialogueActorId right)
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

		public static implicit operator string(DialogueActorId value)
		{
			return value.Id;
		}

		public static explicit operator DialogueActorId(string id)
		{
			return new DialogueActorId(id);
		}

		public override string ToString()
		{
			return Id;
		}

		public static bool IsNullOrEmpty(DialogueActorId value)
		{
			if (!(value == null))
			{
				return string.IsNullOrEmpty(value.Id);
			}
			return true;
		}
	}
}
