using System.Reflection;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace PeepingHG2.Camera
{
	[RequireComponent(typeof(UnityEngine.Camera))]
	public class BubbleCameraSync : MonoBehaviour
	{
		[Tooltip("要對齊的主攝影機（掛 Pixel Perfect Camera 的那台）。")]
		[SerializeField]
		private UnityEngine.Camera _sourceCamera;

		[Tooltip("把泡泡貼圖疊回畫面的 RawImage（最底層的 Overlay Canvas、材質用 BubbleComposite）。")]
		[SerializeField]
		private RawImage _compositeImage;

		private static UnityEngine.Camera[] s_Cameras = new UnityEngine.Camera[32];

		private UnityEngine.Camera _camera;

		private PixelPerfectCamera _sourcePixelPerfectCamera;

		private RenderTexture _renderTexture;

		private static readonly FieldInfo s_CinemachineCompatibilityModeField = typeof(PixelPerfectCamera).GetField("m_CinemachineCompatibilityMode", BindingFlags.Instance | BindingFlags.NonPublic);

		private void Awake()
		{
			_camera = GetComponent<UnityEngine.Camera>();
			if (_sourceCamera != null)
			{
				_sourceCamera.TryGetComponent<PixelPerfectCamera>(out _sourcePixelPerfectCamera);
			}
		}

		private void OnEnable()
		{
			RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
		}

		private void OnDisable()
		{
			RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
			if (_camera != null)
			{
				_camera.ResetWorldToCameraMatrix();
				_camera.enabled = false;
			}
			if (_compositeImage != null)
			{
				_compositeImage.enabled = false;
			}
		}

		private void OnDestroy()
		{
			ReleaseRenderTexture();
		}

		private void LateUpdate()
		{
			bool flag = _sourceCamera != null && _compositeImage != null && _sourceCamera.isActiveAndEnabled && !IsSourceCoveredByLaterCamera();
			if (flag)
			{
				RectInt gameRect = GetGameRect(Screen.width, Screen.height);
				EnsureRenderTexture(gameRect.width, gameRect.height);
				UpdateCompositeRect(gameRect, Screen.width, Screen.height);
			}
			if (_camera.enabled != flag)
			{
				_camera.enabled = flag;
			}
			if (_compositeImage != null && _compositeImage.enabled != flag)
			{
				_compositeImage.enabled = flag;
			}
		}

		private void OnBeginCameraRendering(ScriptableRenderContext context, UnityEngine.Camera camera)
		{
			if (!(camera != _camera) && !(_sourceCamera == null))
			{
				_camera.orthographic = true;
				_camera.orthographicSize = GetSourceOrthographicSize();
				_camera.nearClipPlane = _sourceCamera.nearClipPlane;
				_camera.farClipPlane = _sourceCamera.farClipPlane;
				_camera.worldToCameraMatrix = GetSourceWorldToCameraMatrix();
			}
		}

		private float GetSourceOrthographicSize()
		{
			if (_sourcePixelPerfectCamera != null && _sourcePixelPerfectCamera.isActiveAndEnabled && _sourcePixelPerfectCamera.orthographicSize > 0f && !IsCinemachineCompatibilityMode(_sourcePixelPerfectCamera))
			{
				return _sourcePixelPerfectCamera.orthographicSize;
			}
			return _sourceCamera.orthographicSize;
		}

		private static bool IsCinemachineCompatibilityMode(PixelPerfectCamera pixelPerfectCamera)
		{
			if (!(s_CinemachineCompatibilityModeField == null))
			{
				return (bool)s_CinemachineCompatibilityModeField.GetValue(pixelPerfectCamera);
			}
			return true;
		}

		private Matrix4x4 GetSourceWorldToCameraMatrix()
		{
			Transform transform = _sourceCamera.transform;
			Vector3 position = transform.position;
			if (_sourcePixelPerfectCamera != null && _sourcePixelPerfectCamera.isActiveAndEnabled)
			{
				Vector3 vector = _sourcePixelPerfectCamera.RoundToPixel(position) - position;
				vector.z = 0f - vector.z;
				position += vector;
			}
			Matrix4x4 inverse = Matrix4x4.TRS(position, Quaternion.identity, Vector3.one).inverse;
			Matrix4x4 inverse2 = Matrix4x4.Rotate(transform.rotation).inverse;
			return Matrix4x4.Scale(new Vector3(1f, 1f, -1f)) * inverse2 * inverse;
		}

		private RectInt GetGameRect(int screenWidth, int screenHeight)
		{
			float num = ((_sourcePixelPerfectCamera != null && _sourcePixelPerfectCamera.isActiveAndEnabled) ? ((float)_sourcePixelPerfectCamera.refResolutionX / (float)_sourcePixelPerfectCamera.refResolutionY) : ((float)screenWidth / (float)screenHeight));
			int num2 = Mathf.Max(1, Mathf.Min(screenHeight, Mathf.RoundToInt((float)screenWidth / num)));
			int num3 = Mathf.Max(1, Mathf.Min(screenWidth, Mathf.RoundToInt((float)num2 * num)));
			return new RectInt((screenWidth - num3) / 2, (screenHeight - num2) / 2, num3, num2);
		}

		private void EnsureRenderTexture(int width, int height)
		{
			if (!(_renderTexture != null) || _renderTexture.width != width || _renderTexture.height != height)
			{
				ReleaseRenderTexture();
				_renderTexture = new RenderTexture(width, height, GraphicsFormat.R8G8B8A8_SRGB, GraphicsFormat.D24_UNorm_S8_UInt)
				{
					name = "BubbleCamera_RT",
					filterMode = FilterMode.Point
				};
				_renderTexture.Create();
				_camera.targetTexture = _renderTexture;
				_compositeImage.texture = _renderTexture;
			}
		}

		private void ReleaseRenderTexture()
		{
			if (!(_renderTexture == null))
			{
				if (_camera != null)
				{
					_camera.targetTexture = null;
				}
				if (_compositeImage != null)
				{
					_compositeImage.texture = null;
				}
				_renderTexture.Release();
				Object.Destroy(_renderTexture);
				_renderTexture = null;
			}
		}

		private void UpdateCompositeRect(RectInt rect, int screenWidth, int screenHeight)
		{
			RectTransform rectTransform = _compositeImage.rectTransform;
			Vector2 vector = new Vector2((float)rect.x / (float)screenWidth, (float)rect.y / (float)screenHeight);
			Vector2 vector2 = new Vector2((float)(rect.x + rect.width) / (float)screenWidth, (float)(rect.y + rect.height) / (float)screenHeight);
			if (!(rectTransform.anchorMin == vector) || !(rectTransform.anchorMax == vector2))
			{
				rectTransform.anchorMin = vector;
				rectTransform.anchorMax = vector2;
				rectTransform.offsetMin = Vector2.zero;
				rectTransform.offsetMax = Vector2.zero;
			}
		}

		private bool IsSourceCoveredByLaterCamera()
		{
			int allCamerasCount = UnityEngine.Camera.allCamerasCount;
			if (s_Cameras.Length < allCamerasCount)
			{
				s_Cameras = new UnityEngine.Camera[allCamerasCount * 2];
			}
			allCamerasCount = UnityEngine.Camera.GetAllCameras(s_Cameras);
			for (int i = 0; i < allCamerasCount; i++)
			{
				UnityEngine.Camera camera = s_Cameras[i];
				if (!(camera == null) && !(camera == _sourceCamera) && !(camera == _camera) && !(camera.targetTexture != null) && !(camera.depth <= _sourceCamera.depth) && (!camera.TryGetComponent<UniversalAdditionalCameraData>(out var component) || component.renderType == CameraRenderType.Base))
				{
					return true;
				}
			}
			return false;
		}
	}
}
