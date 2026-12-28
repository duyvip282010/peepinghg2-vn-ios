using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	[AddComponentMenu("Layout/PP Flow Layout Group")]
	public class PPFlowLayoutGroup : LayoutGroup
	{
		private struct Entry
		{
			public RectTransform Rect;

			public float Width;

			public float Height;

			public float X;

			public int Line;
		}

		private struct Line
		{
			public float Width;

			public float Height;
		}

		[Tooltip("同一行子物件之間的水平間距")]
		[SerializeField]
		private float m_SpacingX = 4f;

		[Tooltip("行與行之間的垂直間距")]
		[SerializeField]
		private float m_SpacingY = 2f;

		private readonly List<Entry> m_Entries = new List<Entry>();

		private readonly List<Line> m_Lines = new List<Line>();

		public float SpacingX
		{
			get
			{
				return m_SpacingX;
			}
			set
			{
				SetProperty(ref m_SpacingX, value);
			}
		}

		public float SpacingY
		{
			get
			{
				return m_SpacingY;
			}
			set
			{
				SetProperty(ref m_SpacingY, value);
			}
		}

		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < rectChildren.Count; i++)
			{
				float childSize = GetChildSize(rectChildren[i], 0);
				num = Mathf.Max(num, childSize);
				num2 += childSize + ((i > 0) ? m_SpacingX : 0f);
			}
			SetLayoutInputForAxis(num + (float)padding.horizontal, num2 + (float)padding.horizontal, -1f, 0);
		}

		public override void CalculateLayoutInputVertical()
		{
			BuildLines();
			float num = padding.vertical;
			for (int i = 0; i < m_Lines.Count; i++)
			{
				num += m_Lines[i].Height + ((i > 0) ? m_SpacingY : 0f);
			}
			SetLayoutInputForAxis(num, num, -1f, 1);
		}

		public override void SetLayoutHorizontal()
		{
			BuildLines();
			for (int i = 0; i < m_Entries.Count; i++)
			{
				Entry entry = m_Entries[i];
				float startOffset = GetStartOffset(0, m_Lines[entry.Line].Width);
				SetChildAlongAxis(entry.Rect, 0, startOffset + entry.X, entry.Width);
			}
		}

		public override void SetLayoutVertical()
		{
			float alignmentOnAxis = GetAlignmentOnAxis(1);
			float num = padding.top;
			int i = 0;
			for (int j = 0; j < m_Entries.Count; j++)
			{
				Entry entry;
				for (entry = m_Entries[j]; i < entry.Line; i++)
				{
					num += m_Lines[i].Height + m_SpacingY;
				}
				float pos = num + (m_Lines[entry.Line].Height - entry.Height) * alignmentOnAxis;
				SetChildAlongAxis(entry.Rect, 1, pos, entry.Height);
			}
		}

		private void BuildLines()
		{
			m_Entries.Clear();
			m_Lines.Clear();
			float num = Mathf.Max(0f, base.rectTransform.rect.width - (float)padding.horizontal);
			int num2 = 0;
			float num3 = 0f;
			for (int i = 0; i < rectChildren.Count; i++)
			{
				RectTransform rectTransform = rectChildren[i];
				Entry item = new Entry
				{
					Rect = rectTransform,
					Width = GetChildSize(rectTransform, 0),
					Height = GetChildSize(rectTransform, 1)
				};
				int num4 = m_Entries.Count - num2;
				if (num4 != 0 && !(num3 + m_SpacingX + item.Width <= num + 0.001f))
				{
					bool flag = rectTransform.GetComponent<PPFlowLayoutNoBreakBefore>() != null;
					if (!flag || num4 != 1)
					{
						if (flag)
						{
							Entry item2 = m_Entries[m_Entries.Count - 1];
							m_Entries.RemoveAt(m_Entries.Count - 1);
							CloseLine(num2);
							num2 = m_Entries.Count;
							item2.X = 0f;
							item2.Line = m_Lines.Count;
							m_Entries.Add(item2);
							num3 = item2.Width;
							num4 = 1;
						}
						else
						{
							CloseLine(num2);
							num2 = m_Entries.Count;
							num3 = 0f;
							num4 = 0;
						}
					}
				}
				if (num4 > 0)
				{
					num3 += m_SpacingX;
				}
				item.X = num3;
				item.Line = m_Lines.Count;
				num3 += item.Width;
				m_Entries.Add(item);
			}
			if (m_Entries.Count > num2)
			{
				CloseLine(num2);
			}
		}

		private void CloseLine(int lineStart)
		{
			float width = 0f;
			float num = 0f;
			for (int i = lineStart; i < m_Entries.Count; i++)
			{
				width = m_Entries[i].X + m_Entries[i].Width;
				num = Mathf.Max(num, m_Entries[i].Height);
			}
			m_Lines.Add(new Line
			{
				Width = width,
				Height = num
			});
		}

		private static float GetChildSize(RectTransform child, int axis)
		{
			float num = LayoutUtility.GetPreferredSize(child, axis);
			if (num <= 0f)
			{
				num = child.sizeDelta[axis];
			}
			return Mathf.Max(0f, num);
		}
	}
}
