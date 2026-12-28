using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	[RequireComponent(typeof(Image))]
	public class PPOnomatopoeiaDoodleEffect : BaseMeshEffect
	{
		[Tooltip("quad 往外撐幾個 texel，要 ≥ 材質的 _Amplitude，不然抖出去的線條會被切掉")]
		[SerializeField]
		private float m_PaddingTexels = 2f;

		private float m_Seed;

		public float Seed
		{
			get
			{
				return m_Seed;
			}
			set
			{
				m_Seed = value;
				if (graphic != null)
				{
					graphic.SetVerticesDirty();
				}
			}
		}

		public override void ModifyMesh(VertexHelper vh)
		{
			if (IsActive() && vh.currentVertCount != 0 && graphic is Image { overrideSprite: var overrideSprite } && !(overrideSprite == null) && !(overrideSprite.texture == null))
			{
				Vector2 texelSize = overrideSprite.texture.texelSize;
				UIVertex vertex = default;
				Vector2 vector = new Vector2(float.MaxValue, float.MaxValue);
				Vector2 vector2 = new Vector2(float.MinValue, float.MinValue);
				Vector2 lhs = vector;
				Vector2 lhs2 = vector2;
				for (int i = 0; i < vh.currentVertCount; i++)
				{
					vh.PopulateUIVertex(ref vertex, i);
					vector = Vector2.Min(vector, vertex.position);
					vector2 = Vector2.Max(vector2, vertex.position);
					lhs = Vector2.Min(lhs, vertex.uv0);
					lhs2 = Vector2.Max(lhs2, vertex.uv0);
				}
				Vector4 uv = new Vector4(lhs.x, lhs.y, lhs2.x, lhs2.y);
				Vector2 vector3 = (vector + vector2) * 0.5f;
				float num = (lhs2.x - lhs.x) / texelSize.x;
				float num2 = (lhs2.y - lhs.y) / texelSize.y;
				float num3 = ((num > 0f) ? ((vector2.x - vector.x) / num) : 0f);
				float num4 = ((num2 > 0f) ? ((vector2.y - vector.y) / num2) : 0f);
				float num5 = Mathf.Max(0f, m_PaddingTexels);
				for (int j = 0; j < vh.currentVertCount; j++)
				{
					vh.PopulateUIVertex(ref vertex, j);
					float num6 = Mathf.Sign(vertex.position.x - vector3.x);
					float num7 = Mathf.Sign(vertex.position.y - vector3.y);
					vertex.position.x += num6 * num5 * num3;
					vertex.position.y += num7 * num5 * num4;
					vertex.uv0.x += num6 * num5 * texelSize.x;
					vertex.uv0.y += num7 * num5 * texelSize.y;
					vertex.uv1 = uv;
					vertex.uv2 = new Vector4(m_Seed, 0f, 0f, 0f);
					vh.SetUIVertex(vertex, j);
				}
			}
		}
	}
}
