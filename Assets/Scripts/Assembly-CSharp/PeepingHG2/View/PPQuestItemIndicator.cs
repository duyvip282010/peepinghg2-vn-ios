using System;
using Common.Utilities;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPQuestItemIndicator : MonoBehaviour
	{
		[Header("UI References")]
		[SerializeField]
		private RectTransform _canvasRect;

		[SerializeField]
		private RectTransform _indicatorRoot;

		[SerializeField]
		private RectTransform _iconRect;

		[SerializeField]
		private RectTransform _arrowRect;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[Header("Settings")]
		[SerializeField]
		private PPLocationType _targetLocation;

		[SerializeField]
		private float _edgeMargin = 50f;

		[SerializeField]
		private bool _hideArrowWhenOnScreen = true;

		[SerializeField]
		private float _fadeSpeed = 5f;

		private UnityEngine.Camera _mainCam;

		private bool _isLocationMatch;

		private bool _isMonitorActive;

		private void Start()
		{
			_mainCam = UnityEngine.Camera.main;
			UpdateLocationMatch();
			UpdateMonitorMode();
		}

		private void OnEnable()
		{
			Singleton<PPMainApplication>.Instance.GameManager.GameModel.OnLocationChanged += UpdateLocationMatch;
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			instance.OnMonitorModeChanged = (PPSimpleEvent)Delegate.Combine(instance.OnMonitorModeChanged, new PPSimpleEvent(UpdateMonitorMode));
			UpdateLocationMatch();
			UpdateMonitorMode();
		}

		private void OnDisable()
		{
			if (Singleton<PPMainApplication>.Instance != null)
			{
				Singleton<PPMainApplication>.Instance.GameManager.GameModel.OnLocationChanged -= UpdateLocationMatch;
				PPMainApplication instance = Singleton<PPMainApplication>.Instance;
				instance.OnMonitorModeChanged = (PPSimpleEvent)Delegate.Remove(instance.OnMonitorModeChanged, new PPSimpleEvent(UpdateMonitorMode));
			}
		}

		private void UpdateLocationMatch()
		{
			_isLocationMatch = Singleton<PPMainApplication>.Instance.GameManager.GameModel.CurrentLocationType == _targetLocation;
		}

		private void UpdateMonitorMode()
		{
			_isMonitorActive = Singleton<PPMainApplication>.Instance.IsMonitorActive;
		}

		private void LateUpdate()
		{
			if (!_isLocationMatch || _isMonitorActive)
			{
				if (_canvasGroup.alpha > 0f)
				{
					_canvasGroup.alpha = Mathf.Lerp(_canvasGroup.alpha, 0f, Time.deltaTime * _fadeSpeed);
					if (_canvasGroup.alpha < 0.01f)
					{
						_canvasGroup.alpha = 0f;
					}
				}
				return;
			}
			Vector3 screenPos = _mainCam.WorldToScreenPoint(transform.position);
			Vector3 vector = _mainCam.WorldToViewportPoint(transform.position);
			if (vector.x < 0f || vector.x > 1f || vector.y < 0f || vector.y > 1f || vector.z < 0f)
			{
				UpdateOffScreenIndicator(screenPos);
				if (_arrowRect != null)
				{
					_arrowRect.gameObject.SetActive(value: true);
				}
				_canvasGroup.alpha = Mathf.Lerp(_canvasGroup.alpha, 1f, Time.deltaTime * _fadeSpeed);
			}
			else
			{
				UpdateOnScreenIndicator(screenPos);
				if (_hideArrowWhenOnScreen && _arrowRect != null)
				{
					_arrowRect.gameObject.SetActive(value: false);
				}
				_canvasGroup.alpha = Mathf.Lerp(_canvasGroup.alpha, 1f, Time.deltaTime * _fadeSpeed);
			}
		}

		private void UpdateOffScreenIndicator(Vector3 screenPos)
		{
			Vector2 vector = new Vector2(Screen.width, Screen.height) * 0.5f;
			if (screenPos.z < 0f)
			{
				screenPos *= -1f;
			}
			Vector2 normalized = ((Vector2)screenPos - vector).normalized;
			float num = (float)Screen.width * 0.5f - _edgeMargin;
			float num2 = (float)Screen.height * 0.5f - _edgeMargin;
			float num3 = normalized.y / normalized.x;
			Vector2 vector2 = ((!(Mathf.Abs(normalized.x) * num2 > Mathf.Abs(normalized.y) * num)) ? new Vector2(Mathf.Sign(normalized.y) * num2 / num3, Mathf.Sign(normalized.y) * num2) : new Vector2(Mathf.Sign(normalized.x) * num, Mathf.Sign(normalized.x) * num * num3));
			Vector2 screenPoint = vector2 + vector;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRect, screenPoint, null, out var localPoint);
			_indicatorRoot.anchoredPosition = localPoint;
			if (_arrowRect != null)
			{
				float z = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
				_arrowRect.localRotation = Quaternion.Euler(0f, 0f, z);
			}
			if (_iconRect != null)
			{
				_iconRect.localRotation = Quaternion.identity;
			}
		}

		private void UpdateOnScreenIndicator(Vector3 screenPos)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRect, screenPos, null, out var localPoint);
			_indicatorRoot.anchoredPosition = localPoint;
			if (_arrowRect != null)
			{
				_arrowRect.localRotation = Quaternion.identity;
			}
		}
	}
}
