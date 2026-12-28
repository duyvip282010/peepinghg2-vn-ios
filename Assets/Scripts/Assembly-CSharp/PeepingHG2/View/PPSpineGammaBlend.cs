using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(SkeletonGraphic))]
	public class PPSpineGammaBlend : MonoBehaviour
	{
		[SerializeField]
		private SkeletonGraphic m_SkeletonGraphic;

		[Tooltip("顯示混色結果的 RawImage，同時決定取景範圍；材質用 UI/PeepingHG2/SpineGammaBlendComposite，排在骨架 Renderer 之後")]
		[SerializeField]
		private RawImage m_Output;

		[SerializeField]
		private Shader m_SpineToRTShader;

		[Tooltip("骨架貼圖是 straight alpha（Spine 匯出沒勾 Premultiply alpha，材質用 -Straight 版）")]
		[SerializeField]
		private bool m_StraightAlphaTexture = true;

		private const int k_PassNormal = 0;

		private const int k_PassAdditive = 1;

		private const int k_PassMultiply = 2;

		private const int k_PassScreen = 3;

		private static readonly int s_MainTexId = Shader.PropertyToID("_MainTex");

		private static readonly int s_StraightAlphaId = Shader.PropertyToID("_StraightAlphaInput");

		private CommandBuffer m_Command;

		private Material m_SpineMaterial;

		private MaterialPropertyBlock m_Block;

		private RenderTexture m_ResultRT;

		private readonly Vector3[] m_Corners = new Vector3[4];

		private readonly Mesh[] m_SingleMesh = new Mesh[1];

		private readonly Material[] m_SingleMaterial = new Material[1];

		private readonly Texture[] m_SingleTexture = new Texture[1];

		private readonly List<Slot> m_AdjustedSlots = new List<Slot>();

		private readonly List<float> m_AdjustedOriginalAlpha = new List<float>();

		private readonly List<float> m_AdjustedWrittenAlpha = new List<float>();

		public RenderTexture Result => m_ResultRT;

		private void Reset()
		{
			m_SkeletonGraphic = GetComponent<SkeletonGraphic>();
		}

		private void OnEnable()
		{
			if (m_SkeletonGraphic == null)
			{
				m_SkeletonGraphic = GetComponent<SkeletonGraphic>();
			}
			if (m_Output == null || m_SpineToRTShader == null)
			{
				PPLog.Warning("[PPSpineGammaBlend] " + name + "：Output 或 Shader 沒設定，維持 Canvas 原本的混色", this);
				return;
			}
			if (m_Command == null)
			{
				m_Command = new CommandBuffer
				{
					name = "PPSpineGammaBlend"
				};
			}
			if (m_Block == null)
			{
				m_Block = new MaterialPropertyBlock();
			}
			if (m_SpineMaterial == null)
			{
				m_SpineMaterial = new Material(m_SpineToRTShader)
				{
					hideFlags = HideFlags.HideAndDontSave
				};
			}
			m_SkeletonGraphic.disableMeshAssignmentOnOverride = true;
			m_SkeletonGraphic.AssignMeshOverrideSingleRenderer += RenderSingle;
			m_SkeletonGraphic.AssignMeshOverrideMultipleRenderers += RenderMultiple;
			m_SkeletonGraphic.UpdateComplete += HandleUpdateComplete;
			m_Output.enabled = true;
		}

		private void OnDisable()
		{
			if (m_SkeletonGraphic != null)
			{
				m_SkeletonGraphic.AssignMeshOverrideSingleRenderer -= RenderSingle;
				m_SkeletonGraphic.AssignMeshOverrideMultipleRenderers -= RenderMultiple;
				m_SkeletonGraphic.UpdateComplete -= HandleUpdateComplete;
			}
			RestoreAdditiveAlpha();
			if (m_Output != null)
			{
				m_Output.texture = null;
				m_Output.enabled = false;
			}
			ReleaseTexture();
		}

		private void OnDestroy()
		{
			ReleaseTexture();
			DestroyOwned(m_SpineMaterial);
			m_Command?.Release();
			m_Command = null;
		}

		private void HandleUpdateComplete(ISkeletonAnimation animated)
		{
			RestoreAdditiveAlpha();
			if (QualitySettings.activeColorSpace != ColorSpace.Linear)
			{
				return;
			}
			Skeleton skeleton = m_SkeletonGraphic.Skeleton;
			if (skeleton == null)
			{
				return;
			}
			Slot[] items = skeleton.DrawOrder.Items;
			int i = 0;
			for (int count = skeleton.DrawOrder.Count; i < count; i++)
			{
				Slot slot = items[i];
				if (slot.Data.BlendMode == Spine.BlendMode.Additive)
				{
					float attachmentAlpha = GetAttachmentAlpha(slot.Attachment);
					float num = skeleton.A * attachmentAlpha;
					float num2 = num * slot.A;
					if (!(num <= 0f) && !(num2 <= 0f) && !(num2 >= 1f))
					{
						float num3 = Mathf.GammaToLinearSpace(num2) / num;
						m_AdjustedSlots.Add(slot);
						m_AdjustedOriginalAlpha.Add(slot.A);
						m_AdjustedWrittenAlpha.Add(num3);
						slot.A = num3;
					}
				}
			}
		}

		private static float GetAttachmentAlpha(Attachment attachment)
		{
			if (attachment is RegionAttachment regionAttachment)
			{
				return regionAttachment.A;
			}
			if (attachment is MeshAttachment meshAttachment)
			{
				return meshAttachment.A;
			}
			return 0f;
		}

		private void RestoreAdditiveAlpha()
		{
			for (int i = 0; i < m_AdjustedSlots.Count; i++)
			{
				Slot slot = m_AdjustedSlots[i];
				if (slot.A == m_AdjustedWrittenAlpha[i])
				{
					slot.A = m_AdjustedOriginalAlpha[i];
				}
			}
			m_AdjustedSlots.Clear();
			m_AdjustedOriginalAlpha.Clear();
			m_AdjustedWrittenAlpha.Clear();
		}

		private void RenderSingle(Mesh mesh, Material graphicMaterial, Texture texture)
		{
			m_SingleMesh[0] = mesh;
			m_SingleMaterial[0] = graphicMaterial;
			m_SingleTexture[0] = texture;
			RenderMultiple(1, m_SingleMesh, m_SingleMaterial, m_SingleTexture);
		}

		private void RenderMultiple(int meshCount, Mesh[] meshes, Material[] graphicMaterials, Texture[] textures)
		{
			RestoreAdditiveAlpha();
			if (m_Output == null || m_SpineMaterial == null)
			{
				return;
			}
			RectTransform rectTransform = m_Output.rectTransform;
			Rect rect = rectTransform.rect;
			Vector2Int screenPixelSize = GetScreenPixelSize(rectTransform);
			if (screenPixelSize.x <= 0 || screenPixelSize.y <= 0 || rect.width <= 0f || rect.height <= 0f)
			{
				return;
			}
			EnsureTexture(screenPixelSize.x, screenPixelSize.y);
			m_SpineMaterial.SetFloat(s_StraightAlphaId, m_StraightAlphaTexture ? 1f : 0f);
			Matrix4x4 matrix = rectTransform.worldToLocalMatrix * m_SkeletonGraphic.transform.localToWorldMatrix;
			Matrix4x4 proj = Matrix4x4.Ortho(rect.xMin, rect.xMax, rect.yMin, rect.yMax, -10000f, 10000f);
			CommandBuffer command = m_Command;
			command.Clear();
			command.SetRenderTarget(m_ResultRT);
			command.ClearRenderTarget(clearDepth: false, clearColor: true, Color.clear);
			command.SetViewProjectionMatrices(Matrix4x4.identity, proj);
			for (int i = 0; i < meshCount; i++)
			{
				Mesh mesh = meshes[i];
				if (!(mesh == null) && mesh.subMeshCount != 0 && !(textures[i] == null))
				{
					m_Block.Clear();
					m_Block.SetTexture(s_MainTexId, textures[i]);
					command.DrawMesh(mesh, matrix, m_SpineMaterial, 0, PassForMaterial(graphicMaterials[i]), m_Block);
				}
			}
			Graphics.ExecuteCommandBuffer(command);
		}

		private int PassForMaterial(Material graphicMaterial)
		{
			if (graphicMaterial == null)
			{
				return 0;
			}
			if (graphicMaterial == m_SkeletonGraphic.multiplyMaterial)
			{
				return 2;
			}
			if (graphicMaterial == m_SkeletonGraphic.additiveMaterial)
			{
				return 1;
			}
			if (graphicMaterial == m_SkeletonGraphic.screenMaterial)
			{
				return 3;
			}
			return 0;
		}

		private Vector2Int GetScreenPixelSize(RectTransform target)
		{
			Canvas canvas = m_Output.canvas;
			if (canvas == null)
			{
				return Vector2Int.zero;
			}
			canvas = canvas.rootCanvas;
			UnityEngine.Camera cam = ((canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : canvas.worldCamera);
			target.GetWorldCorners(m_Corners);
			Vector2 a = RectTransformUtility.WorldToScreenPoint(cam, m_Corners[0]);
			Vector2 b = RectTransformUtility.WorldToScreenPoint(cam, m_Corners[1]);
			Vector2 b2 = RectTransformUtility.WorldToScreenPoint(cam, m_Corners[3]);
			return new Vector2Int(Mathf.RoundToInt(Vector2.Distance(a, b2)), Mathf.RoundToInt(Vector2.Distance(a, b)));
		}

		private void EnsureTexture(int width, int height)
		{
			if (!(m_ResultRT != null) || m_ResultRT.width != width || m_ResultRT.height != height)
			{
				ReleaseTexture();
				m_ResultRT = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear)
				{
					name = "PPSpineGammaBlend Result",
					filterMode = FilterMode.Bilinear,
					wrapMode = TextureWrapMode.Clamp,
					hideFlags = HideFlags.HideAndDontSave
				};
				m_ResultRT.Create();
				m_Output.texture = m_ResultRT;
			}
		}

		private void ReleaseTexture()
		{
			if (m_Output != null && m_Output.texture == m_ResultRT)
			{
				m_Output.texture = null;
			}
			DestroyOwned(m_ResultRT);
			m_ResultRT = null;
		}

		private static void DestroyOwned(Object obj)
		{
			if (!(obj == null))
			{
				if (Application.isPlaying)
				{
					Object.Destroy(obj);
				}
				else
				{
					Object.DestroyImmediate(obj);
				}
			}
		}
	}
}
