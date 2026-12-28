using System.Collections.Generic;
using PeepingHG2.Keyword;
using Spine;
using Spine.Unity;
using Spine.Unity.AttachmentTools;
using UnityEngine;

namespace PeepingHG2.View
{
	[DisallowMultipleComponent]
	public class PPSpineSlotKeyword : MonoBehaviour, ICanvasRaycastFilter
	{
		private static readonly int s_StencilId = Shader.PropertyToID("_Stencil");

		private static readonly int s_StencilCompId = Shader.PropertyToID("_StencilComp");

		private static readonly int s_StencilOpId = Shader.PropertyToID("_StencilOp");

		private static readonly int s_StencilReadMaskId = Shader.PropertyToID("_StencilReadMask");

		private static readonly int s_StencilWriteMaskId = Shader.PropertyToID("_StencilWriteMask");

		private static readonly int s_ColorMaskId = Shader.PropertyToID("_ColorMask");

		[SerializeField]
		[Tooltip("畫出這個字的骨架（凜淋浴 CG 是 Masked 底下清晰的那副）。必須開 Multiple Canvas Renderers")]
		private SkeletonGraphic m_SkeletonGraphic;

		[SerializeField]
		[Tooltip("字所在的 slot 名稱")]
		private string m_SlotName = "Tattoo";

		[SerializeField]
		[Tooltip("熱區上的關鍵字收集器（關鍵字 ID 填在它身上）")]
		private KeywordCollector_DynamicImage m_Collector;

		[SerializeField]
		[Tooltip("遮罩圖：從 atlas 切出該附件的圖塊（同方向、不旋轉），只讀 alpha")]
		private Texture2D m_MaskTexture;

		[SerializeField]
		[Tooltip("流光材質（Shaders/UI/PPKeywordMaskFlow.mat），執行時複製一份")]
		private Material m_FlowMaterial;

		[SerializeField]
		[Tooltip("字級（骨架 RectTransform 本地單位）。流光的亮帶寬度、間距、速度都以它為一個字寬")]
		[Min(0.5f)]
		private float m_EmSize = 12f;

		[SerializeField]
		[Tooltip("像素格大小（同單位）；0＝不對齊，亮帶平滑漸變")]
		[Min(0f)]
		private float m_PixelSize;

		[SerializeField]
		[Tooltip("點擊判定往網格外放寬的距離（骨架 RectTransform 本地單位）")]
		[Min(0f)]
		private float m_HitPadding = 2f;

		[SerializeField]
		[Tooltip("蒐集特效起點（收集器的 Effect Start Point 指向它），每幀移到字的中心")]
		private Transform m_EffectPoint;

		private Skeleton m_Skeleton;

		private Slot m_Slot;

		private Attachment m_Original;

		private Attachment m_Clone;

		private Material m_PageMaterial;

		private Material m_FlowInstance;

		private int m_SubmeshCount;

		private float[] m_WorldVertices;

		private bool m_HasWarned;

		private bool IsUncollected
		{
			get
			{
				if (m_Collector != null)
				{
					return m_Collector.HasUncollectedKeyword;
				}
				return false;
			}
		}

		private void Awake()
		{
			if (m_FlowMaterial != null)
			{
				m_FlowInstance = new Material(m_FlowMaterial)
				{
					hideFlags = HideFlags.HideAndDontSave
				};
			}
		}

		private void OnEnable()
		{
			if (m_SkeletonGraphic != null)
			{
				if (!m_SkeletonGraphic.allowMultipleCanvasRenderers)
				{
					Warn("骨架沒開 Multiple Canvas Renderers，刺青流光無法單獨換材質");
				}
				m_SkeletonGraphic.UpdateComplete += HandleUpdateComplete;
				m_SkeletonGraphic.OnInstructionsPrepared += HandleInstructionsPrepared;
				m_SkeletonGraphic.OnMeshAndMaterialsUpdated += HandleMeshAndMaterialsUpdated;
			}
			RefreshAttachment();
		}

		private void OnDisable()
		{
			if (m_SkeletonGraphic != null)
			{
				m_SkeletonGraphic.UpdateComplete -= HandleUpdateComplete;
				m_SkeletonGraphic.OnInstructionsPrepared -= HandleInstructionsPrepared;
				m_SkeletonGraphic.OnMeshAndMaterialsUpdated -= HandleMeshAndMaterialsUpdated;
			}
			RestoreOriginal();
		}

		private void OnDestroy()
		{
			if (m_FlowInstance != null)
			{
				Object.Destroy(m_FlowInstance);
			}
			if (m_PageMaterial != null)
			{
				Object.Destroy(m_PageMaterial);
			}
		}

		private void LateUpdate()
		{
			RefreshAttachment();
			UpdateEffectPoint();
			if (m_Slot != null && m_Clone != null && m_Slot.Attachment == m_Clone)
			{
				PPKeywordMaskFlowUtil.Apply(m_FlowInstance, KeywordCollectUtil.GetLinkStyleSettings(), m_EmSize, m_PixelSize);
			}
		}

		private void HandleUpdateComplete(ISkeletonAnimation animated)
		{
			RefreshAttachment();
		}

		private void HandleInstructionsPrepared(SkeletonRendererInstruction instructions)
		{
			m_SubmeshCount = instructions.submeshInstructions.Count;
		}

		private void HandleMeshAndMaterialsUpdated(SkeletonGraphic skeletonGraphic)
		{
			if (m_FlowInstance == null || m_MaskTexture == null || m_Slot == null || m_Clone == null || m_Slot.Attachment != m_Clone)
			{
				return;
			}
			ExposedList<Texture> texturesMultipleCanvasRenderers = skeletonGraphic.TexturesMultipleCanvasRenderers;
			List<CanvasRenderer> canvasRenderers = skeletonGraphic.canvasRenderers;
			int num = Mathf.Min(m_SubmeshCount, Mathf.Min(texturesMultipleCanvasRenderers.Count, canvasRenderers.Count));
			for (int i = 0; i < num; i++)
			{
				if (texturesMultipleCanvasRenderers.Items[i] != m_MaskTexture)
				{
					continue;
				}
				CanvasRenderer canvasRenderer = canvasRenderers[i];
				if (!(canvasRenderer == null))
				{
					if (canvasRenderer.materialCount > 0)
					{
						CopyStencil(canvasRenderer.GetMaterial(0), m_FlowInstance);
					}
					canvasRenderer.SetMaterial(m_FlowInstance, m_MaskTexture);
				}
			}
		}

		private bool ResolveSlot()
		{
			Skeleton skeleton = ((m_SkeletonGraphic != null) ? m_SkeletonGraphic.Skeleton : null);
			if (skeleton == null)
			{
				return false;
			}
			if (skeleton != m_Skeleton)
			{
				m_Skeleton = skeleton;
				m_Slot = skeleton.FindSlot(m_SlotName);
				if (m_Slot == null)
				{
					Warn("找不到 slot「" + m_SlotName + "」");
				}
			}
			return m_Slot != null;
		}

		private void RefreshAttachment()
		{
			if (!ResolveSlot())
			{
				return;
			}
			Attachment attachment = m_Slot.Attachment;
			if (IsUncollected && isActiveAndEnabled)
			{
				if (attachment != null && attachment != m_Clone)
				{
					if (attachment != m_Original)
					{
						m_Original = attachment;
						m_Clone = CreateClone(attachment);
					}
					if (m_Clone != null)
					{
						m_Slot.Attachment = m_Clone;
					}
				}
			}
			else
			{
				RestoreOriginal();
			}
		}

		private void RestoreOriginal()
		{
			if (m_Slot != null && m_Clone != null && m_Slot.Attachment == m_Clone)
			{
				m_Slot.Attachment = m_Original;
			}
		}

		private Attachment CreateClone(Attachment source)
		{
			if (m_MaskTexture == null || m_FlowInstance == null)
			{
				Warn("遮罩圖或流光材質沒設定");
				return null;
			}
			if (!((source as IHasTextureRegion)?.Region is AtlasRegion atlasRegion) || (!(source is MeshAttachment) && !(source is RegionAttachment)))
			{
				Warn("slot「" + m_SlotName + "」的附件不是 atlas 上的 Region／Mesh，無法換成流光");
				return null;
			}
			if (atlasRegion.degrees != 0)
			{
				Warn("slot「" + m_SlotName + "」的圖塊在 atlas 裡是旋轉的，遮罩圖方向可能對不上");
			}
			if (m_PageMaterial == null)
			{
				Material material = ((atlasRegion.page != null) ? (atlasRegion.page.rendererObject as Material) : null);
				m_PageMaterial = ((material != null) ? new Material(material) : new Material(m_FlowInstance));
				m_PageMaterial.hideFlags = HideFlags.HideAndDontSave;
				m_PageMaterial.name = m_MaskTexture.name + " (Keyword Mask Page)";
				m_PageMaterial.mainTexture = m_MaskTexture;
			}
			AtlasRegion atlasRegion2 = atlasRegion.Clone();
			atlasRegion2.page = m_PageMaterial.ToSpineAtlasPage();
			atlasRegion2.name = m_MaskTexture.name;
			atlasRegion2.index = -1;
			atlasRegion2.x = 0;
			atlasRegion2.y = 0;
			atlasRegion2.u = 0f;
			atlasRegion2.u2 = 1f;
			bool flag = atlasRegion.v > atlasRegion.v2;
			atlasRegion2.v = (flag ? 1f : 0f);
			atlasRegion2.v2 = (flag ? 0f : 1f);
			return source.GetRemappedClone(atlasRegion2, cloneMeshAsLinked: true, useOriginalRegionSize: true);
		}

		public bool IsRaycastLocationValid(Vector2 screenPoint, UnityEngine.Camera eventCamera)
		{
			if (!IsUncollected)
			{
				return false;
			}
			if (!TryGetMeshSpace(out var space, out var scale, out var offset))
			{
				return false;
			}
			if (!TryComputeWorldVertices(out var _, out var triangles))
			{
				return false;
			}
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(space, screenPoint, eventCamera, out var localPoint))
			{
				return false;
			}
			Vector2 p = (localPoint - offset) / scale;
			float num = m_HitPadding / scale;
			float num2 = num * num;
			float[] worldVertices = m_WorldVertices;
			for (int i = 0; i + 2 < triangles.Length; i += 3)
			{
				int num3 = triangles[i] * 2;
				int num4 = triangles[i + 1] * 2;
				int num5 = triangles[i + 2] * 2;
				Vector2 vector = new Vector2(worldVertices[num3], worldVertices[num3 + 1]);
				Vector2 vector2 = new Vector2(worldVertices[num4], worldVertices[num4 + 1]);
				Vector2 vector3 = new Vector2(worldVertices[num5], worldVertices[num5 + 1]);
				if (IsInTriangle(p, vector, vector2, vector3))
				{
					return true;
				}
				if (num > 0f && (DistanceSqrToSegment(p, vector, vector2) <= num2 || DistanceSqrToSegment(p, vector2, vector3) <= num2 || DistanceSqrToSegment(p, vector3, vector) <= num2))
				{
					return true;
				}
			}
			return false;
		}

		private void UpdateEffectPoint()
		{
			if (m_EffectPoint == null || !IsUncollected || !TryGetMeshSpace(out var space, out var scale, out var offset) || !TryComputeWorldVertices(out var attachment, out var _))
			{
				return;
			}
			int num = attachment.WorldVerticesLength / 2;
			if (num != 0)
			{
				Vector2 zero = Vector2.zero;
				for (int i = 0; i < num; i++)
				{
					zero += new Vector2(m_WorldVertices[i * 2], m_WorldVertices[i * 2 + 1]);
				}
				Vector2 vector = zero / num * scale + offset;
				m_EffectPoint.position = space.TransformPoint(vector);
			}
		}

		private bool TryGetMeshSpace(out RectTransform space, out float scale, out Vector2 offset)
		{
			space = null;
			scale = 0f;
			offset = Vector2.zero;
			if (m_SkeletonGraphic == null)
			{
				return false;
			}
			scale = m_SkeletonGraphic.MeshScale;
			if (scale <= 0f)
			{
				return false;
			}
			offset = m_SkeletonGraphic.MeshOffset;
			List<CanvasRenderer> canvasRenderers = m_SkeletonGraphic.canvasRenderers;
			if (m_SkeletonGraphic.allowMultipleCanvasRenderers && canvasRenderers.Count > 0 && canvasRenderers[0] != null)
			{
				space = canvasRenderers[0].transform as RectTransform;
			}
			if (space == null)
			{
				space = m_SkeletonGraphic.rectTransform;
			}
			return true;
		}

		private bool TryComputeWorldVertices(out VertexAttachment attachment, out int[] triangles)
		{
			attachment = null;
			triangles = null;
			if (!ResolveSlot() || !m_Slot.Bone.Active || m_Slot.A <= 0f)
			{
				return false;
			}
			if (!(m_Slot.Attachment is MeshAttachment { Triangles: not null, WorldVerticesLength: var worldVerticesLength } meshAttachment))
			{
				return false;
			}
			if (m_WorldVertices == null || m_WorldVertices.Length < worldVerticesLength)
			{
				m_WorldVertices = new float[worldVerticesLength];
			}
			meshAttachment.ComputeWorldVertices(m_Slot, 0, worldVerticesLength, m_WorldVertices, 0);
			attachment = meshAttachment;
			triangles = meshAttachment.Triangles;
			return true;
		}

		private static bool IsInTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
		{
			float num = Cross(p, a, b);
			float num2 = Cross(p, b, c);
			float num3 = Cross(p, c, a);
			bool flag = num < 0f || num2 < 0f || num3 < 0f;
			bool flag2 = num > 0f || num2 > 0f || num3 > 0f;
			return !(flag & flag2);
		}

		private static float Cross(Vector2 p, Vector2 a, Vector2 b)
		{
			return (p.x - b.x) * (a.y - b.y) - (a.x - b.x) * (p.y - b.y);
		}

		private static float DistanceSqrToSegment(Vector2 p, Vector2 a, Vector2 b)
		{
			Vector2 vector = b - a;
			float sqrMagnitude = vector.sqrMagnitude;
			float num = ((sqrMagnitude > 0f) ? Mathf.Clamp01(Vector2.Dot(p - a, vector) / sqrMagnitude) : 0f);
			return (a + vector * num - p).sqrMagnitude;
		}

		private static void CopyStencil(Material source, Material target)
		{
			if (!(source == null) && !(target == null))
			{
				CopyFloat(source, target, s_StencilId);
				CopyFloat(source, target, s_StencilCompId);
				CopyFloat(source, target, s_StencilOpId);
				CopyFloat(source, target, s_StencilReadMaskId);
				CopyFloat(source, target, s_StencilWriteMaskId);
				CopyFloat(source, target, s_ColorMaskId);
			}
		}

		private static void CopyFloat(Material source, Material target, int id)
		{
			if (source.HasProperty(id))
			{
				float num = source.GetFloat(id);
				if (target.GetFloat(id) != num)
				{
					target.SetFloat(id, num);
				}
			}
		}

		private void Warn(string message)
		{
			if (!m_HasWarned)
			{
				m_HasWarned = true;
				PPLog.Warning("[PPSpineSlotKeyword] " + name + "：" + message, this);
			}
		}
	}
}
