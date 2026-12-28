using System;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPSkillId : IEquatable<PPSkillId>
	{
		public string Id;

		public PPSkillId()
		{
			Id = string.Empty;
		}

		public PPSkillId(string id)
		{
			Id = id;
		}

		public bool Equals(PPSkillId other)
		{
			if ((object)other == null)
			{
				return false;
			}
			return Id == other.Id;
		}

		public override bool Equals(object obj)
		{
			if (obj is PPSkillId other)
			{
				return Equals(other);
			}
			return false;
		}

		public static bool operator ==(PPSkillId left, PPSkillId right)
		{
			if ((object)left == null || (object)right == null)
			{
				return object.Equals(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(PPSkillId left, PPSkillId right)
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

		public static implicit operator string(PPSkillId value)
		{
			return value?.Id;
		}

		public static explicit operator PPSkillId(string id)
		{
			return new PPSkillId(id);
		}

		public override string ToString()
		{
			return Id;
		}

		public static bool IsNullOrEmpty(PPSkillId value)
		{
			if (!(value == null))
			{
				return string.IsNullOrEmpty(value.Id);
			}
			return true;
		}
	}
}
