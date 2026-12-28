using Unity.Cinemachine;
using UnityEngine;

namespace PeepingHG2.Camera
{
	public class CinemachineCameraControl_Mono : MonoBehaviour, ICinemachineCameraControl
	{
		[SerializeField]
		private CinemachineCamera _cinemachineCamera;

		[SerializeField]
		private CinemachineConfiner2D _confiner;

		public string Name => _cinemachineCamera.Name;

		public bool IsLive => _cinemachineCamera.IsLive;

		private void OnEnable()
		{
			CinemachineCore.CameraActivatedEvent.AddListener(OnCameraActivated);
		}

		private void OnDisable()
		{
			CinemachineCore.CameraActivatedEvent.RemoveListener(OnCameraActivated);
		}

		private void OnCameraActivated(ICinemachineCamera.ActivationEventParams activationEvt)
		{
			if (activationEvt.IncomingCamera == _cinemachineCamera && IsLive)
			{
				TryForceBakeConfiner2D();
			}
		}

		public bool TryForceBakeConfiner2D()
		{
			if (_confiner == null)
			{
				return false;
			}
			if (!_confiner.BoundingShapeIsBaked)
			{
				_confiner.InvalidateBoundingShapeCache();
				_confiner.BakeBoundingShape(_cinemachineCamera, 5f);
				_cinemachineCamera.CancelDamping();
				return true;
			}
			return false;
		}
	}
}
