using System;

namespace LuXuan.Math
{
	public static class MathHelper
	{
		public static float Approach(float from, float to, float amount)
		{
			if (from < to)
			{
				from += amount;
				if (from > to)
				{
					return to;
				}
			}
			else
			{
				from -= amount;
				if (from < to)
				{
					return to;
				}
			}
			return from;
		}

		public static int ClampLoop(int v, int max)
		{
			if (max <= 0)
			{
				return v;
			}
			int num = v % System.Math.Abs(System.Math.Abs(max) * System.Math.Sign(v) + System.Math.Sign(v));
			if (num > 0)
			{
				return num;
			}
			if (num < 0)
			{
				return max + num + 1;
			}
			return num;
		}

		public static bool Dice(int number)
		{
			return new Random(Guid.NewGuid().GetHashCode()).Next(100) < number;
		}

		public static float GetForce(float mass, float drag, float km)
		{
			return mass * drag * 0.27777776f * km;
		}

		public static float GetKm(float mass, float drag, float force)
		{
			return force / mass / drag / 0.27777776f;
		}

		public static float Remap(float value, float A, float B, float C, float D)
		{
			return C + (value - A) / (B - A) * (D - C);
		}
	}
}
