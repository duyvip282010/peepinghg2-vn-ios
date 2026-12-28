using System;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPHintItemId : IEquatable<PPHintItemId>
	{
		public string Id;

		public PPHintItemId()
		{
			Id = string.Empty;
		}

		public PPHintItemId(string id)
		{
			Id = id;
		}

		public bool Equals(PPHintItemId other)
		{
			if ((object)other == null)
			{
				return false;
			}
			return Id == other.Id;
		}

		public override bool Equals(object obj)
		{
			if (obj is PPHintItemId other)
			{
				return Equals(other);
			}
			return false;
		}

		public static bool operator ==(PPHintItemId left, PPHintItemId right)
		{
			if ((object)left == null || (object)right == null)
			{
				return object.Equals(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(PPHintItemId left, PPHintItemId right)
		{
			if ((object)left == null || (object)right == null)
			{
				return !object.Equals(left, right);
			}
			return !left.Equals(right);
		}

		public override int GetHashCode()
		{
			if (Id != null)
			{
				return Id.GetHashCode();
			}
			return 0;
		}

		public static implicit operator string(PPHintItemId value)
		{
			return value?.Id;
		}

		public static explicit operator PPHintItemId(string id)
		{
			return new PPHintItemId(id);
		}

		public override string ToString()
		{
			return Id;
		}

		public static bool IsNullOrEmpty(PPHintItemId value)
		{
			if (!(value == null))
			{
				return string.IsNullOrEmpty(value.Id);
			}
			return true;
		}
	}
}
