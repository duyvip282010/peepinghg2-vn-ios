using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace PeepingHG2.Rendering
{
	public class OutlineMaskFeature : ScriptableRendererFeature
	{
		private struct OutlineSettings
		{
			public Color CoreColor;

			public Color GlowColor;

			public float GlowIntensity;

			public float GlowRadius;

			public float GlowAdditive;

			public bool GlowEnabled => GlowIntensity > 0f;
		}

		private class OutlineMaskData : ContextItem
		{
			public TextureHandle Mask;

			public TextureHandle GlowHalf;

			public TextureHandle GlowQuarter;

			public bool HasGlow;

			public override void Reset()
			{
				Mask = TextureHandle.nullHandle;
				GlowHalf = TextureHandle.nullHandle;
				GlowQuarter = TextureHandle.nullHandle;
				HasGlow = false;
			}
		}

		private class OutlineExtractPass : ScriptableRenderPass
		{
			private class ExtractPassData
			{
				public Material Material;

				public TextureHandle Source;

				public Color SanitizeColor;
			}

			private class BlitPassData
			{
				public TextureHandle Source;

				public Material Material;

				public Vector4 BlurParams;
			}

			private Material m_ExtractMaterial;

			private Material m_BlurMaterial;

			private OutlineSettings m_Settings;

			public OutlineExtractPass()
			{
				profilingSampler = new ProfilingSampler("Outline Extract");
			}

			public void Setup(Material extractMaterial, Material blurMaterial, OutlineSettings settings)
			{
				m_ExtractMaterial = extractMaterial;
				m_BlurMaterial = blurMaterial;
				m_Settings = settings;
			}

			public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
			{
				UniversalCameraData universalCameraData = frameData.Get<UniversalCameraData>();
				UniversalResourceData universalResourceData = frameData.Get<UniversalResourceData>();
				TextureHandle activeColorTexture = universalResourceData.activeColorTexture;
				if (!activeColorTexture.IsValid())
				{
					return;
				}
				RenderTextureDescriptor cameraTargetDescriptor = universalCameraData.cameraTargetDescriptor;
				cameraTargetDescriptor.depthBufferBits = 0;
				cameraTargetDescriptor.msaaSamples = 1;
				cameraTargetDescriptor.useMipMap = false;
				cameraTargetDescriptor.autoGenerateMips = false;
				TextureHandle textureHandle = UniversalRenderer.CreateRenderGraphTexture(renderGraph, cameraTargetDescriptor, "_OutlineSanitizedColor", clear: false);
				RenderTextureDescriptor renderTextureDescriptor = cameraTargetDescriptor;
				renderTextureDescriptor.graphicsFormat = (SystemInfo.IsFormatSupported(GraphicsFormat.R8_UNorm, GraphicsFormatUsage.Render) ? GraphicsFormat.R8_UNorm : GraphicsFormat.R8G8B8A8_UNorm);
				TextureHandle textureHandle2 = UniversalRenderer.CreateRenderGraphTexture(renderGraph, renderTextureDescriptor, "_OutlineMask", clear: false);
				ExtractPassData passData;
				using (IRasterRenderGraphBuilder rasterRenderGraphBuilder = renderGraph.AddRasterRenderPass<ExtractPassData>("Outline Extract", out passData, profilingSampler, "C:\\GameDev\\PeepingHG2\\PeepingHG2\\Assets\\Main\\Scripts\\Utilities\\OutlineMaskFeature.cs", 258))
				{
					passData.Material = m_ExtractMaterial;
					passData.Source = activeColorTexture;
					passData.SanitizeColor = m_Settings.CoreColor.linear;
					rasterRenderGraphBuilder.UseTexture(in activeColorTexture);
					rasterRenderGraphBuilder.SetRenderAttachment(textureHandle, 0, AccessFlags.WriteAll);
					rasterRenderGraphBuilder.SetRenderAttachment(textureHandle2, 1, AccessFlags.WriteAll);
					rasterRenderGraphBuilder.AllowPassCulling(value: false);
					rasterRenderGraphBuilder.SetRenderFunc((ExtractPassData data, RasterGraphContext context) =>
					{
						RTHandle rTHandle = data.Source;
						s_PropertyBlock.Clear();
						s_PropertyBlock.SetTexture(kBlitTextureId, rTHandle);
						s_PropertyBlock.SetVector(kBlitScaleBiasId, kFullScreenScaleBias);
						s_PropertyBlock.SetVector(kSanitizeColorId, data.SanitizeColor);
						DrawFullScreen(context.cmd, data.Material, s_PropertyBlock);
					});
				}
				universalResourceData.cameraColor = textureHandle;
				OutlineMaskData orCreate = frameData.GetOrCreate<OutlineMaskData>();
				orCreate.Mask = textureHandle2;
				orCreate.HasGlow = false;
				if (m_Settings.GlowEnabled && m_BlurMaterial != null)
				{
					RecordGlow(renderGraph, renderTextureDescriptor, textureHandle2, orCreate);
				}
			}

			private void RecordGlow(RenderGraph renderGraph, RenderTextureDescriptor maskDesc, TextureHandle mask, OutlineMaskData maskData)
			{
				RenderTextureDescriptor desc = maskDesc;
				desc.width = Mathf.Max(1, maskDesc.width / 2);
				desc.height = Mathf.Max(1, maskDesc.height / 2);
				RenderTextureDescriptor desc2 = maskDesc;
				desc2.width = Mathf.Max(1, maskDesc.width / 4);
				desc2.height = Mathf.Max(1, maskDesc.height / 4);
				TextureHandle textureHandle = UniversalRenderer.CreateRenderGraphTexture(renderGraph, desc, "_OutlineGlowHalfA", clear: false, FilterMode.Bilinear);
				TextureHandle textureHandle2 = UniversalRenderer.CreateRenderGraphTexture(renderGraph, desc, "_OutlineGlowHalfB", clear: false, FilterMode.Bilinear);
				TextureHandle textureHandle3 = UniversalRenderer.CreateRenderGraphTexture(renderGraph, desc2, "_OutlineGlowQuarterA", clear: false, FilterMode.Bilinear);
				TextureHandle textureHandle4 = UniversalRenderer.CreateRenderGraphTexture(renderGraph, desc2, "_OutlineGlowQuarterB", clear: false, FilterMode.Bilinear);
				float num = Mathf.Max(0f, m_Settings.GlowRadius);
				Vector4 blurParams = new Vector4(num / (float)desc.width, 0f, 0f, 0f);
				Vector4 blurParams2 = new Vector4(0f, num / (float)desc.height, 0f, 0f);
				Vector4 blurParams3 = new Vector4(num / (float)desc2.width, 0f, 0f, 0f);
				Vector4 blurParams4 = new Vector4(0f, num / (float)desc2.height, 0f, 0f);
				AddBlitPass(renderGraph, "Outline Glow Down 1/2", mask, textureHandle, null, Vector4.zero);
				AddBlitPass(renderGraph, "Outline Glow Blur H 1/2", textureHandle, textureHandle2, m_BlurMaterial, blurParams);
				AddBlitPass(renderGraph, "Outline Glow Blur V 1/2", textureHandle2, textureHandle, m_BlurMaterial, blurParams2);
				AddBlitPass(renderGraph, "Outline Glow Down 1/4", textureHandle, textureHandle3, null, Vector4.zero);
				AddBlitPass(renderGraph, "Outline Glow Blur H 1/4", textureHandle3, textureHandle4, m_BlurMaterial, blurParams3);
				AddBlitPass(renderGraph, "Outline Glow Blur V 1/4", textureHandle4, textureHandle3, m_BlurMaterial, blurParams4);
				maskData.GlowHalf = textureHandle;
				maskData.GlowQuarter = textureHandle3;
				maskData.HasGlow = true;
			}

			private void AddBlitPass(RenderGraph renderGraph, string name, TextureHandle source, TextureHandle destination, Material material, Vector4 blurParams)
			{
				BlitPassData passData;
				using IRasterRenderGraphBuilder rasterRenderGraphBuilder = renderGraph.AddRasterRenderPass<BlitPassData>(name, out passData, profilingSampler, "C:\\GameDev\\PeepingHG2\\PeepingHG2\\Assets\\Main\\Scripts\\Utilities\\OutlineMaskFeature.cs", 324);
				passData.Source = source;
				passData.Material = material;
				passData.BlurParams = blurParams;
				rasterRenderGraphBuilder.UseTexture(in source);
				rasterRenderGraphBuilder.SetRenderAttachment(destination, 0, AccessFlags.WriteAll);
				rasterRenderGraphBuilder.AllowPassCulling(value: false);
				rasterRenderGraphBuilder.SetRenderFunc((BlitPassData data, RasterGraphContext context) =>
				{
					RTHandle rTHandle = data.Source;
					if (data.Material == null)
					{
						Blitter.BlitTexture(context.cmd, rTHandle, kFullScreenScaleBias, 0f, bilinear: true);
					}
					else
					{
						s_PropertyBlock.Clear();
						s_PropertyBlock.SetTexture(kBlitTextureId, rTHandle);
						s_PropertyBlock.SetVector(kBlitScaleBiasId, kFullScreenScaleBias);
						s_PropertyBlock.SetVector(kBlurParamsId, data.BlurParams);
						DrawFullScreen(context.cmd, data.Material, s_PropertyBlock);
					}
				});
			}
		}

		private class OutlineCompositePass : ScriptableRenderPass
		{
			private class PassData
			{
				public Material Material;

				public TextureHandle Mask;

				public TextureHandle GlowHalf;

				public TextureHandle GlowQuarter;

				public bool HasGlow;

				public OutlineSettings Settings;
			}

			private Material m_Material;

			private OutlineSettings m_Settings;

			public OutlineCompositePass()
			{
				profilingSampler = new ProfilingSampler("Outline Composite");
			}

			public void Setup(Material material, OutlineSettings settings)
			{
				m_Material = material;
				m_Settings = settings;
			}

			public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
			{
				if (m_Material == null || !frameData.Contains<OutlineMaskData>())
				{
					return;
				}
				OutlineMaskData outlineMaskData = frameData.Get<OutlineMaskData>();
				if (!outlineMaskData.Mask.IsValid())
				{
					return;
				}
				TextureHandle activeColorTexture = frameData.Get<UniversalResourceData>().activeColorTexture;
				if (!activeColorTexture.IsValid())
				{
					return;
				}
				PassData passData;
				using IRasterRenderGraphBuilder rasterRenderGraphBuilder = renderGraph.AddRasterRenderPass<PassData>("Outline Composite", out passData, profilingSampler, "C:\\GameDev\\PeepingHG2\\PeepingHG2\\Assets\\Main\\Scripts\\Utilities\\OutlineMaskFeature.cs", 387);
				passData.Material = m_Material;
				passData.Mask = outlineMaskData.Mask;
				passData.GlowHalf = outlineMaskData.GlowHalf;
				passData.GlowQuarter = outlineMaskData.GlowQuarter;
				passData.HasGlow = outlineMaskData.HasGlow;
				passData.Settings = m_Settings;
				rasterRenderGraphBuilder.UseTexture(in outlineMaskData.Mask);
				if (outlineMaskData.HasGlow)
				{
					rasterRenderGraphBuilder.UseTexture(in outlineMaskData.GlowHalf);
					rasterRenderGraphBuilder.UseTexture(in outlineMaskData.GlowQuarter);
				}
				rasterRenderGraphBuilder.SetRenderAttachment(activeColorTexture, 0);
				rasterRenderGraphBuilder.AllowPassCulling(value: false);
				rasterRenderGraphBuilder.SetRenderFunc((PassData data, RasterGraphContext context) =>
				{
					RTHandle rTHandle = data.Mask;
					RTHandle rTHandle2 = (data.HasGlow ? ((RTHandle)data.GlowHalf) : rTHandle);
					RTHandle rTHandle3 = (data.HasGlow ? ((RTHandle)data.GlowQuarter) : rTHandle);
					OutlineSettings settings = data.Settings;
					float x = (data.HasGlow ? settings.GlowIntensity : 0f);
					s_PropertyBlock.Clear();
					s_PropertyBlock.SetTexture(kBlitTextureId, rTHandle);
					s_PropertyBlock.SetTexture(kGlowHalfId, rTHandle2);
					s_PropertyBlock.SetTexture(kGlowQuarterId, rTHandle3);
					s_PropertyBlock.SetVector(kBlitScaleBiasId, kFullScreenScaleBias);
					s_PropertyBlock.SetVector(kCoreColorId, settings.CoreColor.linear);
					s_PropertyBlock.SetVector(kGlowColorId, settings.GlowColor.linear);
					s_PropertyBlock.SetVector(kGlowParamsId, new Vector4(x, Mathf.Clamp01(settings.GlowAdditive), 0.5f, 0.5f));
					s_PropertyBlock.SetFloat(kDebugViewId, DebugMaskView ? 1f : 0f);
					DrawFullScreen(context.cmd, data.Material, s_PropertyBlock);
				});
			}
		}

		private const string kMaskShaderName = "Custom/PixelOutlineGlow";

		private const string kExtractShaderName = "Hidden/Custom/OutlineExtract";

		private const string kCompositeShaderName = "Hidden/Custom/OutlineComposite";

		private const string kBlurShaderName = "Hidden/Custom/OutlineGlowBlur";

		private static readonly int kMatOutlineColorId = Shader.PropertyToID("_OutlineColor");

		private static readonly int kMatGlowColorId = Shader.PropertyToID("_GlowColor");

		private static readonly int kMatGlowIntensityId = Shader.PropertyToID("_GlowIntensity");

		private static readonly int kMatGlowRadiusId = Shader.PropertyToID("_GlowRadius");

		private static readonly int kMatGlowAdditiveId = Shader.PropertyToID("_GlowAdditive");

		private static readonly int kBlitTextureId = Shader.PropertyToID("_BlitTexture");

		private static readonly int kBlitScaleBiasId = Shader.PropertyToID("_BlitScaleBias");

		private static readonly int kSanitizeColorId = Shader.PropertyToID("_OutlineSanitizeColor");

		private static readonly int kBlurParamsId = Shader.PropertyToID("_OutlineGlowBlurParams");

		private static readonly int kCoreColorId = Shader.PropertyToID("_OutlineCoreColor");

		private static readonly int kGlowColorId = Shader.PropertyToID("_OutlineGlowColor");

		private static readonly int kGlowParamsId = Shader.PropertyToID("_OutlineGlowParams");

		private static readonly int kGlowHalfId = Shader.PropertyToID("_OutlineGlowHalf");

		private static readonly int kGlowQuarterId = Shader.PropertyToID("_OutlineGlowQuarter");

		private static readonly int kDebugViewId = Shader.PropertyToID("_OutlineDebugView");

		private static readonly Vector4 kFullScreenScaleBias = new Vector4(1f, 1f, 0f, 0f);

		private static MaterialPropertyBlock s_PropertyBlockInstance;

		[Header("Shaders")]
		[Tooltip("輪廓標記 shader（SpriteOutline.mat 使用）。保留參照以確保打包時不被剝離。")]
		[SerializeField]
		private Shader m_MaskShader;

		[SerializeField]
		private Shader m_ExtractShader;

		[SerializeField]
		private Shader m_CompositeShader;

		[SerializeField]
		private Shader m_BlurShader;

		[Header("Outline")]
		[Tooltip("輪廓參數來源，通常指定 SpriteOutline.mat；讀取 _OutlineColor / _GlowColor / _GlowIntensity / _GlowRadius / _GlowAdditive。")]
		[SerializeField]
		private Material m_OutlineMaterial;

		[Tooltip("找不到 Outline Material 時使用的顏色。")]
		[SerializeField]
		private Color m_FallbackColor = new Color(0.97f, 0.86f, 0.23f, 1f);

		private OutlineExtractPass m_ExtractPass;

		private OutlineCompositePass m_CompositePass;

		private Material m_ExtractMaterial;

		private Material m_CompositeMaterial;

		private Material m_BlurMaterial;

		private const float kOutlineBoundsExpansion = 2f;

		private static readonly Plane[] s_FrustumPlanes = new Plane[6];

		public static bool DebugMaskView { get; set; }

		private static MaterialPropertyBlock s_PropertyBlock => s_PropertyBlockInstance ?? (s_PropertyBlockInstance = new MaterialPropertyBlock());

		public override void Create()
		{
			if (m_MaskShader == null)
			{
				m_MaskShader = Shader.Find("Custom/PixelOutlineGlow");
			}
			if (m_ExtractShader == null)
			{
				m_ExtractShader = Shader.Find("Hidden/Custom/OutlineExtract");
			}
			if (m_CompositeShader == null)
			{
				m_CompositeShader = Shader.Find("Hidden/Custom/OutlineComposite");
			}
			if (m_BlurShader == null)
			{
				m_BlurShader = Shader.Find("Hidden/Custom/OutlineGlowBlur");
			}
			CoreUtils.Destroy(m_ExtractMaterial);
			CoreUtils.Destroy(m_CompositeMaterial);
			CoreUtils.Destroy(m_BlurMaterial);
			m_ExtractMaterial = ((m_ExtractShader != null) ? CoreUtils.CreateEngineMaterial(m_ExtractShader) : null);
			m_CompositeMaterial = ((m_CompositeShader != null) ? CoreUtils.CreateEngineMaterial(m_CompositeShader) : null);
			m_BlurMaterial = ((m_BlurShader != null) ? CoreUtils.CreateEngineMaterial(m_BlurShader) : null);
			m_ExtractPass = new OutlineExtractPass
			{
				renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing
			};
			m_ExtractPass.ConfigureInput(ScriptableRenderPassInput.Color);
			m_CompositePass = new OutlineCompositePass
			{
				renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing
			};
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (OutlineController.ActiveCount <= 0 || m_ExtractMaterial == null || m_CompositeMaterial == null)
			{
				return;
			}
			CameraType cameraType = renderingData.cameraData.cameraType;
			if (cameraType == CameraType.Preview || cameraType == CameraType.Reflection || OutlineController.IsLdrTargetCamera(renderingData.cameraData.camera))
			{
				return;
			}
			GeometryUtility.CalculateFrustumPlanes(renderingData.cameraData.camera, s_FrustumPlanes);
			bool flag = false;
			IReadOnlyList<OutlineController> activeControllers = OutlineController.ActiveControllers;
			for (int i = 0; i < activeControllers.Count; i++)
			{
				OutlineController outlineController = activeControllers[i];
				SpriteRenderer spriteRenderer = ((outlineController != null) ? outlineController.OutlineRenderer : null);
				if (!(spriteRenderer == null) && spriteRenderer.enabled && spriteRenderer.gameObject.activeInHierarchy)
				{
					Bounds bounds = spriteRenderer.bounds;
					bounds.Expand(2f);
					if (GeometryUtility.TestPlanesAABB(s_FrustumPlanes, bounds))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				OutlineSettings settings = ResolveSettings();
				m_ExtractPass.Setup(m_ExtractMaterial, m_BlurMaterial, settings);
				m_CompositePass.Setup(m_CompositeMaterial, settings);
				renderer.EnqueuePass(m_ExtractPass);
				renderer.EnqueuePass(m_CompositePass);
			}
		}

		protected override void Dispose(bool disposing)
		{
			CoreUtils.Destroy(m_ExtractMaterial);
			CoreUtils.Destroy(m_CompositeMaterial);
			CoreUtils.Destroy(m_BlurMaterial);
			m_ExtractMaterial = null;
			m_CompositeMaterial = null;
			m_BlurMaterial = null;
		}

		private OutlineSettings ResolveSettings()
		{
			OutlineSettings result = new OutlineSettings
			{
				CoreColor = m_FallbackColor,
				GlowColor = m_FallbackColor,
				GlowIntensity = 3f,
				GlowRadius = 1.5f,
				GlowAdditive = 1f
			};
			Material outlineMaterial = m_OutlineMaterial;
			if (outlineMaterial == null)
			{
				return result;
			}
			if (outlineMaterial.HasProperty(kMatOutlineColorId))
			{
				result.CoreColor = outlineMaterial.GetColor(kMatOutlineColorId);
			}
			result.GlowColor = (outlineMaterial.HasProperty(kMatGlowColorId) ? outlineMaterial.GetColor(kMatGlowColorId) : result.CoreColor);
			if (outlineMaterial.HasProperty(kMatGlowIntensityId))
			{
				result.GlowIntensity = outlineMaterial.GetFloat(kMatGlowIntensityId);
			}
			if (outlineMaterial.HasProperty(kMatGlowRadiusId))
			{
				result.GlowRadius = outlineMaterial.GetFloat(kMatGlowRadiusId);
			}
			if (outlineMaterial.HasProperty(kMatGlowAdditiveId))
			{
				result.GlowAdditive = outlineMaterial.GetFloat(kMatGlowAdditiveId);
			}
			return result;
		}

		private static void DrawFullScreen(RasterCommandBuffer cmd, Material material, MaterialPropertyBlock block)
		{
			cmd.DrawProcedural(Matrix4x4.identity, material, 0, MeshTopology.Triangles, 3, 1, block);
		}
	}
}
