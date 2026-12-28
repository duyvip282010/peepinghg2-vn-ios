using DG.Tweening;
using PeepingHG2.Event;
using PeepingHG2.Model;
using Unity.Cinemachine;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPCamera : MonoBehaviour
	{
		[SerializeField]
		private CinemachineCamera m_CinemachineCamera;

		[SerializeField]
		private Transform m_CameraTransform;

		private Transform m_TargetTransform;

		private PPLocationModel m_LocationModel;

		public void Init(PPLocationModel locationModel)
		{
			m_TargetTransform = m_CinemachineCamera.Follow;
			m_LocationModel = locationModel;
			m_CinemachineCamera.gameObject.SetActive(value: true);
		}

		public void Activate(bool active)
		{
			m_CinemachineCamera.enabled = active;
		}

		public void ResetFollow()
		{
			m_CinemachineCamera.Follow = m_TargetTransform;
		}

		public void DoMove(PPNodeMoveData[] moveDataList, bool isBack, float backDuration, PPSimpleEvent onMoveComplete = null)
		{
			m_CinemachineCamera.Follow = null;
			Vector3 vector = UnityEngine.Camera.main.transform.position - PPCameraShake.CurrentOffset;
			m_CameraTransform.position = vector;
			DG.Tweening.Sequence sequence = DOTween.Sequence();
			sequence.Pause();
			foreach (PPNodeMoveData pPNodeMoveData in moveDataList)
			{
				Vector2 targetPosition = pPNodeMoveData.TargetPosition;
				sequence.Append(m_CameraTransform.DOMoveLocalXY(targetPosition, pPNodeMoveData.MoveDuration).SetEase(Ease.Linear));
				sequence.AppendInterval(pPNodeMoveData.WaitDuration);
			}
			if (isBack)
			{
				sequence.Append(m_CameraTransform.DOMoveXY(vector, backDuration).SetEase(Ease.Linear));
				sequence.AppendCallback(() =>
				{
					ResetFollow();
				});
			}
			sequence.AppendCallback(() =>
			{
				onMoveComplete?.Invoke();
			});
			sequence.Play();
		}
	}
}
