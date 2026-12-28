using System;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPKeywordId : IEquatable<PPKeywordId>
	{
		public string Id;

		public PPKeywordId()
		{
			Id = string.Empty;
		}

		public PPKeywordId(string id)
		{
			Id = id;
		}

		public bool Equals(PPKeywordId other)
		{
			if ((object)other == null)
			{
				return false;
			}
			return Id == other.Id;
		}

		public override bool Equals(object obj)
		{
			if (obj is PPKeywordId other)
			{
				return Equals(other);
			}
			return false;
		}

		public static bool operator ==(PPKeywordId left, PPKeywordId right)
		{
			if ((object)left == null || (object)right == null)
			{
				return object.Equals(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(PPKeywordId left, PPKeywordId right)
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

		public static implicit operator string(PPKeywordId value)
		{
			return value.Id;
		}

		public static explicit operator PPKeywordId(string id)
		{
			return new PPKeywordId(id);
		}

		public override string ToString()
		{
			return Id;
		}

		public static bool IsNullOrEmpty(PPKeywordId value)
		{
			if (!(value == null))
			{
				return string.IsNullOrEmpty(value.Id);
			}
			return true;
		}
	}
}
