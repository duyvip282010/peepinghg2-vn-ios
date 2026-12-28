using PeepingHG2.Model;
using Unity.Cinemachine;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMonitorCamera : MonoBehaviour
	{
		[SerializeField]
		private MonitorLocationType m_LocationType;

		[SerializeField]
		private CinemachineCamera m_CinemachineCamera;

		[SerializeField]
		private float m_MoveSpeed = 5f;

		public MonitorLocationType LocationType => m_LocationType;

		public void Activate(bool isActive)
		{
			if (m_CinemachineCamera != null)
			{
				m_CinemachineCamera.gameObject.SetActive(isActive);
			}
		}

		public void WarpTo(Vector3 position)
		{
			if (m_CinemachineCamera != null)
			{
				float z = m_CinemachineCamera.transform.position.z;
				m_CinemachineCamera.transform.position = new Vector3(position.x, position.y, z);
			}
		}
	}
}
