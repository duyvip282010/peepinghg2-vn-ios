using UnityEngine;

namespace LuXuan.Math
{
	public static class VectorExtensions
	{
		public static Vector3 GetClosestPointToFiniteLine(this Vector3 point, Vector3 start, Vector3 end)
		{
			Vector3 vector = end - start;
			float magnitude = vector.magnitude;
			vector.Normalize();
			float value = Vector3.Dot(point - start, vector);
			value = Mathf.Clamp(value, 0f, magnitude);
			return start + vector * value;
		}

		public static Vector3 GetClosestPointToInfiniteLine(this Vector3 point, Vector3 start, Vector3 direction)
		{
			direction.Normalize();
			float num = Vector3.Dot(point - start, direction);
			return start + direction * num;
		}

		public static bool IsInTriangleSpace(this Vector3 P, Vector3 A, Vector3 B, Vector3 C)
		{
			float num = (A.x - C.x) * (P.y - C.y) - (A.y - C.y) * (P.x - C.x);
			float num2 = (B.x - A.x) * (P.y - A.y) - (B.y - A.y) * (P.x - A.x);
			if (num < 0f != num2 < 0f && num != 0f && num2 != 0f)
			{
				return false;
			}
			float num3 = (C.x - B.x) * (P.y - B.y) - (C.y - B.y) * (P.x - B.x);
			if (num3 != 0f)
			{
				return num3 < 0f == num + num2 <= 0f;
			}
			return true;
		}

		public static Vector3 Remap(this Vector3 point, float A, float B, float C, float D)
		{
			return new Vector3(MathHelper.Remap(point.x, A, B, C, D), MathHelper.Remap(point.y, A, B, C, D), MathHelper.Remap(point.z, A, B, C, D));
		}
	}
}
