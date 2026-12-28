using System;

namespace LuXuan.Pause
{
	[Serializable]
	public sealed class PauseLayer : IEquatable<PauseLayer>
	{
		public string Id;

		public PauseLayer()
		{
			Id = string.Empty;
		}

		public PauseLayer(string id)
		{
			Id = id;
		}

		public bool Equals(PauseLayer other)
		{
			if ((object)other == null)
			{
				return false;
			}
			return Id == other.Id;
		}

		public override bool Equals(object obj)
		{
			if (obj is PauseLayer other)
			{
				return Equals(other);
			}
			return false;
		}

		public static bool operator ==(PauseLayer left, PauseLayer right)
		{
			if ((object)left == null || (object)right == null)
			{
				return object.Equals(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(PauseLayer left, PauseLayer right)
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

		public static implicit operator string(PauseLayer value)
		{
			return value.Id;
		}

		public static explicit operator PauseLayer(string id)
		{
			return new PauseLayer(id);
		}

		public override string ToString()
		{
			return Id;
		}

		public static bool IsNullOrEmpty(PauseLayer value)
		{
			if (!(value == null))
			{
				return string.IsNullOrEmpty(value.Id);
			}
			return true;
		}
	}
}
