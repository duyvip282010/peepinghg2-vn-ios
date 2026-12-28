using UnityEngine;

namespace LuXuan
{
	public static class DebugHelper
	{
		public struct Box
		{
			public Vector3 LocalFrontTopLeft { get; private set; }

			public Vector3 LocalFrontTopRight { get; private set; }

			public Vector3 LocalFrontBottomLeft { get; private set; }

			public Vector3 LocalFrontBottomRight { get; private set; }

			public Vector3 LocalBackTopLeft => -LocalFrontBottomRight;

			public Vector3 LocalBackTopRight => -LocalFrontBottomLeft;

			public Vector3 LocalBackBottomLeft => -LocalFrontTopRight;

			public Vector3 LocalBackBottomRight => -LocalFrontTopLeft;

			public Vector3 FrontTopLeft => LocalFrontTopLeft + origin;

			public Vector3 FrontTopRight => LocalFrontTopRight + origin;

			public Vector3 FrontBottomLeft => LocalFrontBottomLeft + origin;

			public Vector3 FrontBottomRight => LocalFrontBottomRight + origin;

			public Vector3 BackTopLeft => LocalBackTopLeft + origin;

			public Vector3 BackTopRight => LocalBackTopRight + origin;

			public Vector3 BackBottomLeft => LocalBackBottomLeft + origin;

			public Vector3 BackBottomRight => LocalBackBottomRight + origin;

			public Vector3 origin { get; private set; }

			public Box(Vector3 origin, Vector3 halfExtents, Quaternion orientation)
				: this(origin, halfExtents)
			{
				Rotate(orientation);
			}

			public Box(Vector3 origin, Vector3 halfExtents)
			{
				this = default;
				LocalFrontTopLeft = new Vector3(0f - halfExtents.x, halfExtents.y, 0f - halfExtents.z);
				LocalFrontTopRight = new Vector3(halfExtents.x, halfExtents.y, 0f - halfExtents.z);
				LocalFrontBottomLeft = new Vector3(0f - halfExtents.x, 0f - halfExtents.y, 0f - halfExtents.z);
				LocalFrontBottomRight = new Vector3(halfExtents.x, 0f - halfExtents.y, 0f - halfExtents.z);
				this.origin = origin;
			}

			public void Rotate(Quaternion orientation)
			{
				LocalFrontTopLeft = RotatePointAroundPivot(LocalFrontTopLeft, Vector3.zero, orientation);
				LocalFrontTopRight = RotatePointAroundPivot(LocalFrontTopRight, Vector3.zero, orientation);
				LocalFrontBottomLeft = RotatePointAroundPivot(LocalFrontBottomLeft, Vector3.zero, orientation);
				LocalFrontBottomRight = RotatePointAroundPivot(LocalFrontBottomRight, Vector3.zero, orientation);
			}

			private static Vector3 RotatePointAroundPivot(Vector3 point, Vector3 pivot, Quaternion rotation)
			{
				Vector3 vector = point - pivot;
				return pivot + rotation * vector;
			}
		}

		public static void DrawBoxCastOnHit(Vector3 origin, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float hitInfoDistance, Color color)
		{
			origin = CastCenterOnCollision(origin, direction, hitInfoDistance);
			DrawBox(origin, halfExtents, orientation, color);
		}

		public static void DrawBoxCast(Vector3 origin, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float distance, Color color)
		{
			direction.Normalize();
			Box box = new Box(origin, halfExtents, orientation);
			Box box2 = new Box(origin + direction * distance, halfExtents, orientation);
			Debug.DrawLine(box.BackBottomLeft, box2.BackBottomLeft, color);
			Debug.DrawLine(box.BackBottomRight, box2.BackBottomRight, color);
			Debug.DrawLine(box.BackTopLeft, box2.BackTopLeft, color);
			Debug.DrawLine(box.BackTopRight, box2.BackTopRight, color);
			Debug.DrawLine(box.FrontTopLeft, box2.FrontTopLeft, color);
			Debug.DrawLine(box.FrontTopRight, box2.FrontTopRight, color);
			Debug.DrawLine(box.FrontBottomLeft, box2.FrontBottomLeft, color);
			Debug.DrawLine(box.FrontBottomRight, box2.FrontBottomRight, color);
			DrawBox(box, color);
			DrawBox(box2, color);
		}

		public static void DrawBoxCast2D(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, Color color)
		{
			Quaternion orientation = Quaternion.Euler(0f, 0f, angle);
			DrawBoxCast(origin, size / 2f, direction, orientation, distance, color);
		}

		public static void DrawBox(Vector3 origin, Vector3 halfExtents, Quaternion orientation, Color color)
		{
			DrawBox(new Box(origin, halfExtents, orientation), color);
		}

		public static void DrawBox(Box box, Color color)
		{
			Debug.DrawLine(box.FrontTopLeft, box.FrontTopRight, color);
			Debug.DrawLine(box.FrontTopRight, box.FrontBottomRight, color);
			Debug.DrawLine(box.FrontBottomRight, box.FrontBottomLeft, color);
			Debug.DrawLine(box.FrontBottomLeft, box.FrontTopLeft, color);
			Debug.DrawLine(box.BackTopLeft, box.BackTopRight, color);
			Debug.DrawLine(box.BackTopRight, box.BackBottomRight, color);
			Debug.DrawLine(box.BackBottomRight, box.BackBottomLeft, color);
			Debug.DrawLine(box.BackBottomLeft, box.BackTopLeft, color);
			Debug.DrawLine(box.FrontTopLeft, box.BackTopLeft, color);
			Debug.DrawLine(box.FrontTopRight, box.BackTopRight, color);
			Debug.DrawLine(box.FrontBottomRight, box.BackBottomRight, color);
			Debug.DrawLine(box.FrontBottomLeft, box.BackBottomLeft, color);
		}

		private static Vector3 CastCenterOnCollision(Vector3 origin, Vector3 direction, float hitInfoDistance)
		{
			return origin + direction.normalized * hitInfoDistance;
		}

		public static void DrawArrow(Vector3 pos, Vector3 direction, Color color, float arrowHeadLength = 0.25f, float arrowHeadAngle = 20f)
		{
			if (!(direction == Vector3.zero))
			{
				Gizmos.color = color;
				Gizmos.DrawRay(pos, direction);
				Vector3 vector = Quaternion.LookRotation(direction) * Quaternion.Euler(180f + arrowHeadAngle, 0f, 0f) * new Vector3(0f, 0f, 1f);
				Vector3 vector2 = Quaternion.LookRotation(direction) * Quaternion.Euler(180f - arrowHeadAngle, 0f, 0f) * new Vector3(0f, 0f, 1f);
				Vector3 vector3 = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 180f + arrowHeadAngle, 0f) * new Vector3(0f, 0f, 1f);
				Vector3 vector4 = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 180f - arrowHeadAngle, 0f) * new Vector3(0f, 0f, 1f);
				Gizmos.DrawRay(pos + direction, vector * arrowHeadLength);
				Gizmos.DrawRay(pos + direction, vector2 * arrowHeadLength);
				Gizmos.DrawRay(pos + direction, vector3 * arrowHeadLength);
				Gizmos.DrawRay(pos + direction, vector4 * arrowHeadLength);
			}
		}

		public static void DrawArrow2D(Vector3 pos, Vector3 direction, Color color, float arrowHeadLength = 0.25f, float arrowHeadAngle = 20f)
		{
			if (!(direction == Vector3.zero))
			{
				Gizmos.color = color;
				Gizmos.DrawRay(pos, direction);
				Vector3 vector = Quaternion.LookRotation(direction) * Quaternion.Euler(180f + arrowHeadAngle, 0f, 0f) * new Vector3(0f, 0f, 1f);
				Vector3 vector2 = Quaternion.LookRotation(direction) * Quaternion.Euler(180f - arrowHeadAngle, 0f, 0f) * new Vector3(0f, 0f, 1f);
				Gizmos.DrawRay(pos + direction, vector * arrowHeadLength);
				Gizmos.DrawRay(pos + direction, vector2 * arrowHeadLength);
			}
		}
	}
}
