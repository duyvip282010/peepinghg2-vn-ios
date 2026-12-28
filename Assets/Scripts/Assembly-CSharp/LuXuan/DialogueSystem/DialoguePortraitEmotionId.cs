using System;

namespace LuXuan.DialogueSystem
{
	[Serializable]
	public class DialoguePortraitEmotionId : IEquatable<DialoguePortraitEmotionId>
	{
		public string Id;

		public DialoguePortraitEmotionId()
		{
			Id = string.Empty;
		}

		public DialoguePortraitEmotionId(string id)
		{
			Id = id;
		}

		public bool Equals(DialoguePortraitEmotionId other)
		{
			if ((object)other == null)
			{
				return false;
			}
			return Id == other.Id;
		}

		public override bool Equals(object obj)
		{
			if (obj is DialoguePortraitEmotionId other)
			{
				return Equals(other);
			}
			return false;
		}

		public static bool operator ==(DialoguePortraitEmotionId left, DialoguePortraitEmotionId right)
		{
			if ((object)left == null || (object)right == null)
			{
				return object.Equals(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(DialoguePortraitEmotionId left, DialoguePortraitEmotionId right)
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

		public static implicit operator string(DialoguePortraitEmotionId value)
		{
			return value.Id;
		}

		public static explicit operator DialoguePortraitEmotionId(string id)
		{
			return new DialoguePortraitEmotionId(id);
		}

		public override string ToString()
		{
			return Id;
		}

		public static bool IsNullOrEmpty(DialoguePortraitEmotionId value)
		{
			if (!(value == null))
			{
				return string.IsNullOrEmpty(value.Id);
			}
			return true;
		}
	}
}
