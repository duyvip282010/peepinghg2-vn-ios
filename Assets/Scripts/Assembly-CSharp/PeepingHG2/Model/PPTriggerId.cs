using System;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPTriggerId : IEquatable<PPTriggerId>
	{
		public string Id;

		public PPTriggerId()
		{
			Id = string.Empty;
		}

		public PPTriggerId(string id)
		{
			Id = id;
		}

		public bool Equals(PPTriggerId other)
		{
			if ((object)other == null)
			{
				return false;
			}
			return Id == other.Id;
		}

		public override bool Equals(object obj)
		{
			if (obj is PPTriggerId other)
			{
				return Equals(other);
			}
			return false;
		}

		public static bool operator ==(PPTriggerId left, PPTriggerId right)
		{
			if ((object)left == null || (object)right == null)
			{
				return object.Equals(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(PPTriggerId left, PPTriggerId right)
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

		public static implicit operator string(PPTriggerId value)
		{
			return value.Id;
		}

		public static explicit operator PPTriggerId(string id)
		{
			return new PPTriggerId(id);
		}

		public override string ToString()
		{
			return Id;
		}

		public static bool IsNullOrEmpty(PPTriggerId value)
		{
			if (!(value == null))
			{
				return string.IsNullOrEmpty(value.Id);
			}
			return true;
		}
	}
}
