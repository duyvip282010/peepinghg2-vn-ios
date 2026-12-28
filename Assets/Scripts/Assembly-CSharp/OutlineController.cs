using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

[RequireComponent(typeof(SpriteRenderer))]
public class OutlineController : MonoBehaviour
{
	public Material outlineMaterial;

	private static readonly List<OutlineController> s_Active = new List<OutlineController>();

	private SpriteRenderer mainRenderer;

	private SpriteRenderer outlineRenderer;

	private bool isOutlineActive;

	private bool isCounted;

	private static bool s_HiddenForLdrCamera;

	public static int ActiveCount => s_Active.Count;

	public static IReadOnlyList<OutlineController> ActiveControllers => s_Active;

	public SpriteRenderer OutlineRenderer => outlineRenderer;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		s_Active.Clear();
		s_HiddenForLdrCamera = false;
		RenderPipelineManager.beginCameraRendering -= HandleBeginCameraRendering;
		RenderPipelineManager.endCameraRendering -= HandleEndCameraRendering;
	}

	private void Awake()
	{
		mainRenderer = GetComponent<SpriteRenderer>();
	}

	private void OnEnable()
	{
		UpdateActiveCount();
	}

	private void OnDisable()
	{
		UpdateActiveCount();
	}

	private void OnDestroy()
	{
		isOutlineActive = false;
		UpdateActiveCount();
	}

	public void SetHighlight(bool active)
	{
		if (active != isOutlineActive)
		{
			isOutlineActive = active;
			if (active)
			{
				EnableOutline();
			}
			else
			{
				DisableOutline();
			}
		}
	}

	private void EnableOutline()
	{
		if (outlineMaterial == null)
		{
			PPLog.Error("Outline Material is not assigned in OutlineController!", this);
			return;
		}
		if (mainRenderer == null)
		{
			mainRenderer = GetComponent<SpriteRenderer>();
			if (mainRenderer == null)
			{
				return;
			}
		}
		GameObject gameObject = new GameObject("OutlineRenderer");
		gameObject.transform.SetParent(transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		outlineRenderer = gameObject.AddComponent<SpriteRenderer>();
		outlineRenderer.sharedMaterial = outlineMaterial;
		outlineRenderer.sortingLayerID = mainRenderer.sortingLayerID;
		outlineRenderer.sortingOrder = mainRenderer.sortingOrder;
		SyncProperties();
		outlineRenderer.spriteSortPoint = mainRenderer.spriteSortPoint;
		UpdateActiveCount();
	}

	private void DisableOutline()
	{
		if (outlineRenderer != null)
		{
			Object.Destroy(outlineRenderer.gameObject);
			outlineRenderer = null;
		}
		UpdateActiveCount();
	}

	private void UpdateActiveCount()
	{
		bool flag = isOutlineActive && outlineRenderer != null && isActiveAndEnabled;
		if (flag != isCounted)
		{
			isCounted = flag;
			if (flag)
			{
				s_Active.Add(this);
			}
			else
			{
				s_Active.Remove(this);
			}
			if ((s_Active.Count == 1) & flag)
			{
				RenderPipelineManager.beginCameraRendering += HandleBeginCameraRendering;
				RenderPipelineManager.endCameraRendering += HandleEndCameraRendering;
			}
			else if (s_Active.Count == 0)
			{
				RenderPipelineManager.beginCameraRendering -= HandleBeginCameraRendering;
				RenderPipelineManager.endCameraRendering -= HandleEndCameraRendering;
			}
		}
	}

	public static bool IsLdrTargetCamera(Camera camera)
	{
		RenderTexture renderTexture = ((camera != null) ? camera.targetTexture : null);
		if (renderTexture != null)
		{
			return !GraphicsFormatUtility.IsHDRFormat(renderTexture.graphicsFormat);
		}
		return false;
	}

	private static void HandleBeginCameraRendering(ScriptableRenderContext context, Camera camera)
	{
		if (!IsLdrTargetCamera(camera))
		{
			return;
		}
		s_HiddenForLdrCamera = true;
		for (int i = 0; i < s_Active.Count; i++)
		{
			SpriteRenderer spriteRenderer = ((s_Active[i] != null) ? s_Active[i].outlineRenderer : null);
			if (spriteRenderer != null)
			{
				spriteRenderer.enabled = false;
			}
		}
	}

	private static void HandleEndCameraRendering(ScriptableRenderContext context, Camera camera)
	{
		if (!s_HiddenForLdrCamera)
		{
			return;
		}
		s_HiddenForLdrCamera = false;
		for (int i = 0; i < s_Active.Count; i++)
		{
			SpriteRenderer spriteRenderer = ((s_Active[i] != null) ? s_Active[i].outlineRenderer : null);
			if (spriteRenderer != null)
			{
				spriteRenderer.enabled = true;
			}
		}
	}

	private void LateUpdate()
	{
		if (isOutlineActive && outlineRenderer != null)
		{
			SyncProperties();
		}
	}

	private void SyncProperties()
	{
		outlineRenderer.sprite = mainRenderer.sprite;
		outlineRenderer.flipX = mainRenderer.flipX;
		outlineRenderer.flipY = mainRenderer.flipY;
	}
}
