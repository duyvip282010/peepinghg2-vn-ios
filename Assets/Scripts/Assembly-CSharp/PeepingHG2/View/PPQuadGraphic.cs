using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	[RequireComponent(typeof(CanvasRenderer))]
	public class PPQuadGraphic : MaskableGraphic, ICanvasRaycastFilter
	{
		[Tooltip("0＝實心填滿；大於 0＝只畫外框，數值為框線寬度（UI 單位）。")]
		[SerializeField]
		private float m_OutlineWidth;

		[Tooltip("點擊判定往四邊形外放寬的距離（UI 單位），只影響點擊、不影響畫面。")]
		[SerializeField]
		private float m_HitPadding;

		private readonly Vector2[] m_Corners = new Vector2[4];

		private readonly Vector2[] m_Scratch = new Vector2[4];

		private bool m_HasCorners;

		public bool HasCorners => m_HasCorners;

		public void SetCorners(Vector2 bottomLeft, Vector2 topLeft, Vector2 topRight, Vector2 bottomRight)
		{
			if (!m_HasCorners || !(m_Corners[0] == bottomLeft) || !(m_Corners[1] == topLeft) || !(m_Corners[2] == topRight) || !(m_Corners[3] == bottomRight))
			{
				m_Corners[0] = bottomLeft;
				m_Corners[1] = topLeft;
				m_Corners[2] = topRight;
				m_Corners[3] = bottomRight;
				m_HasCorners = true;
				SetVerticesDirty();
			}
		}

		public void ClearCorners()
		{
			if (m_HasCorners)
			{
				m_HasCorners = false;
				SetVerticesDirty();
			}
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();
			if (!m_HasCorners)
			{
				return;
			}
			Color32 color = this.color;
			if (m_OutlineWidth <= 0f)
			{
				for (int i = 0; i < 4; i++)
				{
					vh.AddVert(m_Corners[i], color, Vector2.zero);
				}
				vh.AddTriangle(0, 1, 2);
				vh.AddTriangle(2, 3, 0);
				return;
			}
			Offset(m_Corners, m_OutlineWidth, m_Scratch);
			for (int j = 0; j < 4; j++)
			{
				vh.AddVert(m_Corners[j], color, Vector2.zero);
			}
			for (int k = 0; k < 4; k++)
			{
				vh.AddVert(m_Scratch[k], color, Vector2.zero);
			}
			for (int l = 0; l < 4; l++)
			{
				int num = (l + 1) % 4;
				vh.AddTriangle(l, num, 4 + num);
				vh.AddTriangle(4 + num, 4 + l, l);
			}
		}

		public bool IsRaycastLocationValid(Vector2 screenPoint, UnityEngine.Camera eventCamera)
		{
			if (!m_HasCorners)
			{
				return false;
			}
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, eventCamera, out var localPoint))
			{
				return false;
			}
			if (m_HitPadding > 0f)
			{
				Offset(m_Corners, 0f - m_HitPadding, m_Scratch);
				return ContainsPoint(m_Scratch, localPoint);
			}
			return ContainsPoint(m_Corners, localPoint);
		}

		private static void Offset(Vector2[] src, float distance, Vector2[] dst)
		{
			float num = 0f;
			for (int i = 0; i < 4; i++)
			{
				Vector2 vector = src[i];
				Vector2 vector2 = src[(i + 1) % 4];
				num += vector.x * vector2.y - vector2.x * vector.y;
			}
			float num2 = ((num >= 0f) ? 1f : (-1f));
			for (int j = 0; j < 4; j++)
			{
				int num3 = (j + 3) % 4;
				int num4 = (j + 1) % 4;
				Vector2 normalized = (src[j] - src[num3]).normalized;
				Vector2 normalized2 = (src[num4] - src[j]).normalized;
				Vector2 vector3 = new Vector2(0f - normalized.y, normalized.x) * num2;
				Vector2 vector4 = new Vector2(0f - normalized2.y, normalized2.x) * num2;
				Vector2 vector5 = src[num3] + vector3 * distance;
				Vector2 vector6 = src[j] + vector4 * distance;
				float num5 = Cross(normalized, normalized2);
				if (Mathf.Abs(num5) < 1E-05f)
				{
					dst[j] = src[j] + vector4 * distance;
					continue;
				}
				float num6 = Cross(vector6 - vector5, normalized2) / num5;
				dst[j] = vector5 + normalized * num6;
			}
		}

		private static float Cross(Vector2 a, Vector2 b)
		{
			return a.x * b.y - a.y * b.x;
		}

		private static bool ContainsPoint(Vector2[] poly, Vector2 p)
		{
			bool flag = false;
			int num = 0;
			int num2 = poly.Length - 1;
			while (num < poly.Length)
			{
				Vector2 vector = poly[num];
				Vector2 vector2 = poly[num2];
				if (vector.y > p.y != vector2.y > p.y && p.x < (vector2.x - vector.x) * (p.y - vector.y) / (vector2.y - vector.y) + vector.x)
				{
					flag = !flag;
				}
				num2 = num++;
			}
			return flag;
		}
	}
}
