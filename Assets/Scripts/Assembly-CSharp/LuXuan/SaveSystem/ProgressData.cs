using System;

namespace LuXuan.SaveSystem
{
	[Serializable]
	public class ProgressData : IEquatable<ProgressData>
	{
		public float Progress;

		public ProgressData(float progress)
		{
			Progress = progress;
		}

		public bool Equals(ProgressData other)
		{
			if (other == null)
			{
				return false;
			}
			return Progress == other.Progress;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			ProgressData progressData = obj as ProgressData;
			if (progressData == null)
			{
				return false;
			}
			return Equals(progressData);
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public override string ToString()
		{
			return $"Progress: {Progress}";
		}

		public static bool operator ==(ProgressData left, ProgressData right)
		{
			if ((object)left == null || (object)right == null)
			{
				return object.Equals(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(ProgressData left, ProgressData right)
		{
			if ((object)left == null || (object)right == null)
			{
				return !object.Equals(left, right);
			}
			return !left.Equals(right);
		}

		public static bool operator >(ProgressData left, ProgressData right)
		{
			return left.Progress > right.Progress;
		}

		public static bool operator >=(ProgressData left, ProgressData right)
		{
			return left.Progress >= right.Progress;
		}

		public static bool operator <(ProgressData left, ProgressData right)
		{
			return left.Progress < right.Progress;
		}

		public static bool operator <=(ProgressData left, ProgressData right)
		{
			return left.Progress <= right.Progress;
		}

		public static ProgressData operator +(ProgressData left, ProgressData right)
		{
			return new ProgressData(left.Progress + right.Progress);
		}

		public static ProgressData operator -(ProgressData left, ProgressData right)
		{
			return new ProgressData(left.Progress - right.Progress);
		}

		public static ProgressData operator *(ProgressData left, ProgressData right)
		{
			return new ProgressData(left.Progress * right.Progress);
		}

		public static ProgressData operator /(ProgressData left, ProgressData right)
		{
			return new ProgressData(left.Progress / right.Progress);
		}

		public static ProgressData operator %(ProgressData left, ProgressData right)
		{
			return new ProgressData(left.Progress % right.Progress);
		}
	}
}
