using Spine.Unity;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace PeepingHG2
{
	[RequireComponent(typeof(SkeletonGraphic))]
	public class PPSpineFrostedGlass : MonoBehaviour
	{
		[SerializeField]
		private SkeletonGraphic m_SkeletonGraphic;

		[Tooltip("顯示模糊結果的 RawImage，同時決定取景範圍；材質用 UI/PeepingHG2/FrostedGlassComposite")]
		[SerializeField]
		private RawImage m_Output;

		[SerializeField]
		private Shader m_SpineToRTShader;

		[SerializeField]
		private Shader m_BlurShader;

		[Tooltip("骨架本身不畫到 Canvas，只畫毛玻璃（整片都是玻璃時用）")]
		[SerializeField]
		private bool m_HideSourceSkeleton;

		[Tooltip("骨架貼圖是 straight alpha（Spine 匯出沒勾 Premultiply alpha）")]
		[SerializeField]
		private bool m_StraightAlphaTexture = true;

		[Header("模糊")]
		[Tooltip("骨架畫進 RT 時的縮小倍率（相對螢幕像素）")]
		[SerializeField]
		[Range(1f, 8f)]
		private int m_Downsample = 2;

		[Tooltip("Dual Kawase 來回次數；每多一次模糊半徑約加倍")]
		[SerializeField]
		[Range(0f, 6f)]
		private int m_BlurIterations = 2;

		[Tooltip("取樣距離倍率；微調模糊半徑")]
		[SerializeField]
		[Range(0.5f, 4f)]
		private float m_BlurOffset = 1.5f;

		private const int k_PassNormal = 0;

		private const int k_PassAdditive = 1;

		private const int k_PassMultiply = 2;

		private const int k_PassScreen = 3;

		private const int k_PassDown = 0;

		private const int k_PassUp = 1;

		private const int k_MaxIterations = 6;

		private static readonly int s_MainTexId = Shader.PropertyToID("_MainTex");

		private static readonly int s_StraightAlphaId = Shader.PropertyToID("_StraightAlphaInput");

		private static readonly int s_SourceId = Shader.PropertyToID("_PPFrostSource");

		private static readonly int s_TexelId = Shader.PropertyToID("_PPFrostTexel");

		private static readonly int[] s_TempIds = CreateTempIds();

		private CommandBuffer m_Command;

		private Material m_SpineMaterial;

		private Material m_BlurMaterial;

		private MaterialPropertyBlock m_Block;

		private RenderTexture m_SceneRT;

		private RenderTexture m_ResultRT;

		private readonly Vector3[] m_Corners = new Vector3[4];

		private readonly Mesh[] m_SingleMesh = new Mesh[1];

		private readonly Material[] m_SingleMaterial = new Material[1];

		private readonly Texture[] m_SingleTexture = new Texture[1];

		public RenderTexture Result => m_ResultRT;

		private static int[] CreateTempIds()
		{
			int[] array = new int[6];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Shader.PropertyToID("_PPFrostTemp" + i);
			}
			return array;
		}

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
			if (m_Output == null || m_SpineToRTShader == null || m_BlurShader == null)
			{
				PPLog.Warning("[PPSpineFrostedGlass] " + name + "：Output 或 Shader 沒設定，毛玻璃不會畫");
				return;
			}
			if (m_Command == null)
			{
				m_Command = new CommandBuffer
				{
					name = "PPSpineFrostedGlass"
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
			if (m_BlurMaterial == null)
			{
				m_BlurMaterial = new Material(m_BlurShader)
				{
					hideFlags = HideFlags.HideAndDontSave
				};
			}
			m_SkeletonGraphic.disableMeshAssignmentOnOverride = m_HideSourceSkeleton;
			m_SkeletonGraphic.AssignMeshOverrideSingleRenderer += RenderSingle;
			m_SkeletonGraphic.AssignMeshOverrideMultipleRenderers += RenderMultiple;
			m_Output.enabled = true;
		}

		private void OnDisable()
		{
			if (m_SkeletonGraphic != null)
			{
				m_SkeletonGraphic.AssignMeshOverrideSingleRenderer -= RenderSingle;
				m_SkeletonGraphic.AssignMeshOverrideMultipleRenderers -= RenderMultiple;
				m_SkeletonGraphic.disableMeshAssignmentOnOverride = true;
			}
			if (m_Output != null)
			{
				m_Output.texture = null;
				m_Output.enabled = false;
			}
			ReleaseTextures();
		}

		private void OnDestroy()
		{
			ReleaseTextures();
			DestroyOwned(m_SpineMaterial);
			DestroyOwned(m_BlurMaterial);
			m_Command?.Release();
			m_Command = null;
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
			int width = Mathf.Max(1, screenPixelSize.x / m_Downsample);
			int height = Mathf.Max(1, screenPixelSize.y / m_Downsample);
			EnsureTextures(width, height);
			m_SpineMaterial.SetFloat(s_StraightAlphaId, m_StraightAlphaTexture ? 1f : 0f);
			Matrix4x4 matrix = rectTransform.worldToLocalMatrix * m_SkeletonGraphic.transform.localToWorldMatrix;
			Matrix4x4 proj = Matrix4x4.Ortho(rect.xMin, rect.xMax, rect.yMin, rect.yMax, -10000f, 10000f);
			CommandBuffer command = m_Command;
			command.Clear();
			command.SetRenderTarget(m_SceneRT);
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
			Blur(command, width, height);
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

		private void Blur(CommandBuffer cmd, int width, int height)
		{
			int num = Mathf.Clamp(m_BlurIterations, 0, 6);
			RenderTextureFormat format = m_SceneRT.format;
			RenderTargetIdentifier source = m_SceneRT;
			int num2 = width;
			int num3 = height;
			int num4 = 0;
			for (int i = 0; i < num; i++)
			{
				int num5 = Mathf.Max(1, num2 / 2);
				int num6 = Mathf.Max(1, num3 / 2);
				if (num5 == num2 && num6 == num3)
				{
					break;
				}
				cmd.GetTemporaryRT(s_TempIds[i], num5, num6, 0, FilterMode.Bilinear, format);
				BlurPass(cmd, source, num2, num3, s_TempIds[i], 0);
				source = s_TempIds[i];
				num2 = num5;
				num3 = num6;
				num4++;
			}
			for (int num7 = num4 - 2; num7 >= 0; num7--)
			{
				BlurPass(cmd, source, num2, num3, s_TempIds[num7], 1);
				source = s_TempIds[num7];
				num2 = Mathf.Max(1, num2 * 2);
				num3 = Mathf.Max(1, num3 * 2);
			}
			BlurPass(cmd, source, num2, num3, m_ResultRT, (num4 > 0) ? 1 : 0);
			for (int j = 0; j < num4; j++)
			{
				cmd.ReleaseTemporaryRT(s_TempIds[j]);
			}
		}

		private void BlurPass(CommandBuffer cmd, RenderTargetIdentifier source, int sourceWidth, int sourceHeight, RenderTargetIdentifier destination, int pass)
		{
			cmd.SetGlobalTexture(s_SourceId, source);
			cmd.SetGlobalVector(s_TexelId, new Vector4(1f / (float)sourceWidth, 1f / (float)sourceHeight, m_BlurOffset, 0f));
			cmd.SetRenderTarget(destination);
			cmd.DrawProcedural(Matrix4x4.identity, m_BlurMaterial, pass, MeshTopology.Triangles, 3);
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

		private void EnsureTextures(int width, int height)
		{
			if (!(m_SceneRT != null) || m_SceneRT.width != width || m_SceneRT.height != height)
			{
				ReleaseTextures();
				m_SceneRT = CreateTexture("PPFrostedGlass Scene", width, height);
				m_ResultRT = CreateTexture("PPFrostedGlass Result", width, height);
				m_Output.texture = m_ResultRT;
			}
		}

		private static RenderTexture CreateTexture(string textureName, int width, int height)
		{
			RenderTexture renderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
			renderTexture.name = textureName;
			renderTexture.filterMode = FilterMode.Bilinear;
			renderTexture.wrapMode = TextureWrapMode.Clamp;
			renderTexture.hideFlags = HideFlags.HideAndDontSave;
			renderTexture.Create();
			return renderTexture;
		}

		private void ReleaseTextures()
		{
			if (m_Output != null && m_Output.texture == m_ResultRT)
			{
				m_Output.texture = null;
			}
			DestroyOwned(m_SceneRT);
			DestroyOwned(m_ResultRT);
			m_SceneRT = null;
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
