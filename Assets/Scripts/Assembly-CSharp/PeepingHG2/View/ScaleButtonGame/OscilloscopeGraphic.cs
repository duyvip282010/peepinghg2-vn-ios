using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View.ScaleButtonGame
{
	[RequireComponent(typeof(CanvasRenderer))]
	public class OscilloscopeGraphic : Graphic
	{
		private struct Sample
		{
			public float time;

			public float value;
		}

		[SerializeField]
		private float m_WindowDuration = 2f;

		[SerializeField]
		private float m_LineThickness = 3f;

		[SerializeField]
		private int m_MaxBufferSize = 512;

		private Sample[] m_Buffer;

		private int m_Head;

		private int m_Count;

		private float m_CurrentValue;

		protected override void Awake()
		{
			base.Awake();
			m_Buffer = new Sample[m_MaxBufferSize];
			m_Head = 0;
			m_Count = 0;
		}

		public void SetValue(float value)
		{
			m_CurrentValue = value;
		}

		private void Update()
		{
			if (m_Buffer == null)
			{
				m_Buffer = new Sample[m_MaxBufferSize];
			}
			float time = Time.time;
			int num = (m_Head + m_Count) % m_MaxBufferSize;
			m_Buffer[num] = new Sample
			{
				time = time,
				value = m_CurrentValue
			};
			if (m_Count < m_MaxBufferSize)
			{
				m_Count++;
			}
			else
			{
				m_Head = (m_Head + 1) % m_MaxBufferSize;
			}
			float num2 = time - m_WindowDuration;
			while (m_Count > 0 && m_Buffer[m_Head].time < num2)
			{
				m_Head = (m_Head + 1) % m_MaxBufferSize;
				m_Count--;
			}
			SetVerticesDirty();
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();
			if (m_Buffer == null || m_Count < 2)
			{
				return;
			}
			Rect rect = rectTransform.rect;
			float time = Time.time;
			int vertexIndex = 0;
			bool flag = false;
			Vector2 p = Vector2.zero;
			for (int i = 0; i < m_Count; i++)
			{
				int num = (m_Head + i) % m_MaxBufferSize;
				Sample sample = m_Buffer[num];
				float value = (time - sample.time) / m_WindowDuration;
				value = Mathf.Clamp01(value);
				float x = Mathf.Lerp(rect.xMin, rect.xMax, value);
				Vector2 vector = new Vector2(x, sample.value);
				if (flag)
				{
					DrawSegment(vh, p, vector, ref vertexIndex);
				}
				p = vector;
				flag = true;
			}
		}

		private void DrawSegment(VertexHelper vh, Vector2 p0, Vector2 p1, ref int vertexIndex)
		{
			Vector2 vector = p1 - p0;
			if (!(vector.sqrMagnitude < 0.0001f))
			{
				vector.Normalize();
				Vector2 vector2 = new Vector2(0f - vector.y, vector.x) * (m_LineThickness * 0.5f);
				UIVertex simpleVert = UIVertex.simpleVert;
				simpleVert.color = color;
				simpleVert.position = new Vector3(p0.x + vector2.x, p0.y + vector2.y, 0f);
				vh.AddVert(simpleVert);
				simpleVert.position = new Vector3(p0.x - vector2.x, p0.y - vector2.y, 0f);
				vh.AddVert(simpleVert);
				simpleVert.position = new Vector3(p1.x - vector2.x, p1.y - vector2.y, 0f);
				vh.AddVert(simpleVert);
				simpleVert.position = new Vector3(p1.x + vector2.x, p1.y + vector2.y, 0f);
				vh.AddVert(simpleVert);
				vh.AddTriangle(vertexIndex, vertexIndex + 1, vertexIndex + 2);
				vh.AddTriangle(vertexIndex, vertexIndex + 2, vertexIndex + 3);
				vertexIndex += 4;
			}
		}
	}
}
