using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class PPPetCameraKeywordText : TMP_LinkShower
	{
		[Tooltip("文字左右兩側留白（佔四邊形寬度的比例），讓字落在車牌邊框內。")]
		[Range(0f, 0.45f)]
		[SerializeField]
		private float m_PaddingX = 0.08f;

		[Tooltip("文字上下留白（佔四邊形高度的比例）。")]
		[Range(0f, 0.45f)]
		[SerializeField]
		private float m_PaddingY = 0.12f;

		private readonly Vector2[] m_Quad = new Vector2[4];

		private bool m_HasQuad;

		private Vector3[] m_Warped;

		private static TMP_LinkFlowSettings s_Fallback;

		protected override TMP_LinkFlowSettings LinkStyleSettings
		{
			get
			{
				PPSceneFinder instance = Singleton<PPSceneFinder>.Instance;
				PPGameDesignConfig pPGameDesignConfig = ((instance != null) ? instance.DesignConfig : null);
				if (pPGameDesignConfig != null && pPGameDesignConfig.KeywordLinkFlow_Video != null)
				{
					return pPGameDesignConfig.KeywordLinkFlow_Video;
				}
				return s_Fallback ?? (s_Fallback = PPGameDesignConfig.CreateVideoKeywordLinkFlowDefault());
			}
		}

		public void SetText(string keywordId, string displayText)
		{
			TMPText.text = (string.IsNullOrEmpty(displayText) ? string.Empty : ("<link=\"" + keywordId + "\">" + displayText + "</link>"));
		}

		public void SetQuad(Vector2 bottomLeft, Vector2 topLeft, Vector2 topRight, Vector2 bottomRight)
		{
			if (!m_HasQuad || !(m_Quad[0] == bottomLeft) || !(m_Quad[1] == topLeft) || !(m_Quad[2] == topRight) || !(m_Quad[3] == bottomRight))
			{
				m_Quad[0] = bottomLeft;
				m_Quad[1] = topLeft;
				m_Quad[2] = topRight;
				m_Quad[3] = bottomRight;
				m_HasQuad = true;
				ApplyWarp();
			}
		}

		protected virtual void OnEnable()
		{
			TMPro_EventManager.TEXT_CHANGED_EVENT.Add(HandleTextChanged);
			ApplyWarp();
		}

		protected override void OnDisable()
		{
			TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(HandleTextChanged);
			base.OnDisable();
		}

		private void HandleTextChanged(Object obj)
		{
			if (obj == TMPText)
			{
				ApplyWarp();
			}
		}

		private void ApplyWarp()
		{
			if (!m_HasQuad)
			{
				return;
			}
			TMP_TextInfo textInfo = TMPText.textInfo;
			if (textInfo == null || textInfo.meshInfo == null || textInfo.meshInfo.Length == 0)
			{
				return;
			}
			TMP_MeshInfo tMP_MeshInfo = textInfo.meshInfo[0];
			Vector3[] vertices = tMP_MeshInfo.vertices;
			Mesh mesh = tMP_MeshInfo.mesh;
			if (vertices == null || mesh == null)
			{
				return;
			}
			Vector2 vector = new Vector2(float.MaxValue, float.MaxValue);
			Vector2 vector2 = new Vector2(float.MinValue, float.MinValue);
			bool flag = false;
			for (int i = 0; i < textInfo.characterCount; i++)
			{
				TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[i];
				if (tMP_CharacterInfo.isVisible && tMP_CharacterInfo.materialReferenceIndex == 0)
				{
					for (int j = 0; j < 4; j++)
					{
						Vector3 vector3 = vertices[tMP_CharacterInfo.vertexIndex + j];
						vector = Vector2.Min(vector, vector3);
						vector2 = Vector2.Max(vector2, vector3);
					}
					flag = true;
				}
			}
			if (!flag)
			{
				return;
			}
			Vector2 vector4 = vector2 - vector;
			if (!(vector4.x <= 0f) && !(vector4.y <= 0f))
			{
				if (m_Warped == null || m_Warped.Length != vertices.Length)
				{
					m_Warped = new Vector3[vertices.Length];
				}
				for (int k = 0; k < vertices.Length; k++)
				{
					Vector3 vector5 = vertices[k];
					float t = Mathf.Lerp(m_PaddingX, 1f - m_PaddingX, (vector5.x - vector.x) / vector4.x);
					float t2 = Mathf.Lerp(m_PaddingY, 1f - m_PaddingY, (vector5.y - vector.y) / vector4.y);
					Vector2 a = Vector2.LerpUnclamped(m_Quad[0], m_Quad[3], t);
					Vector2 b = Vector2.LerpUnclamped(m_Quad[1], m_Quad[2], t);
					Vector2 vector6 = Vector2.LerpUnclamped(a, b, t2);
					m_Warped[k] = new Vector3(vector6.x, vector6.y, vector5.z);
				}
				mesh.vertices = m_Warped;
				mesh.RecalculateBounds();
				TMPText.canvasRenderer.SetMesh(mesh);
			}
		}
	}
}
