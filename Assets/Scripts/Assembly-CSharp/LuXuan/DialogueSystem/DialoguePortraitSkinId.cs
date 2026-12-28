using System;

namespace LuXuan.DialogueSystem
{
	[Serializable]
	public sealed class DialoguePortraitSkinId : IEquatable<DialoguePortraitSkinId>
	{
		public string Id;

		public DialoguePortraitSkinId()
		{
			Id = string.Empty;
		}

		public DialoguePortraitSkinId(string id)
		{
			Id = id;
		}

		public bool Equals(DialoguePortraitSkinId other)
		{
			if ((object)other == null)
			{
				return false;
			}
			return Id == other.Id;
		}

		public override bool Equals(object obj)
		{
			if (obj is DialoguePortraitSkinId other)
			{
				return Equals(other);
			}
			return false;
		}

		public static bool operator ==(DialoguePortraitSkinId left, DialoguePortraitSkinId right)
		{
			if ((object)left == null || (object)right == null)
			{
				return object.Equals(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(DialoguePortraitSkinId left, DialoguePortraitSkinId right)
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

		public static implicit operator string(DialoguePortraitSkinId value)
		{
			return value.Id;
		}

		public static explicit operator DialoguePortraitSkinId(string id)
		{
			return new DialoguePortraitSkinId(id);
		}

		public override string ToString()
		{
			return Id;
		}

		public bool IsEmpty()
		{
			return string.IsNullOrEmpty(Id);
		}

		public static bool IsNullOrEmpty(DialoguePortraitSkinId value)
		{
			if (!(value == null))
			{
				return string.IsNullOrEmpty(value.Id);
			}
			return true;
		}
	}
}
