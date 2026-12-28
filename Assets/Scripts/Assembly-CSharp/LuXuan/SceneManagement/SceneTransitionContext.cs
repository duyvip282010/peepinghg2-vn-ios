using System;

namespace LuXuan.SceneManagement
{
	[Serializable]
	public class SceneTransitionContext : IEquatable<SceneTransitionContext>
	{
		public string Id;

		public SceneTransitionContext()
		{
			Id = string.Empty;
		}

		public SceneTransitionContext(string id)
		{
			Id = id;
		}

		public bool Equals(SceneTransitionContext other)
		{
			if ((object)other == null)
			{
				return false;
			}
			return Id == other.Id;
		}

		public override bool Equals(object obj)
		{
			if (obj is SceneTransitionContext other)
			{
				return Equals(other);
			}
			return false;
		}

		public static bool operator ==(SceneTransitionContext left, SceneTransitionContext right)
		{
			if ((object)left == null || (object)right == null)
			{
				return object.Equals(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(SceneTransitionContext left, SceneTransitionContext right)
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

		public static implicit operator string(SceneTransitionContext value)
		{
			return value.Id;
		}

		public static explicit operator SceneTransitionContext(string id)
		{
			return new SceneTransitionContext(id);
		}

		public override string ToString()
		{
			return Id;
		}

		public static bool IsNullOrEmpty(SceneTransitionContext value)
		{
			if (!(value == null))
			{
				return string.IsNullOrEmpty(value.Id);
			}
			return true;
		}
	}
}
