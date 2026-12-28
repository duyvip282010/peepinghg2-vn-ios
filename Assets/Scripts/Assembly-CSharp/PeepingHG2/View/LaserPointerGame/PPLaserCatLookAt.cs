using UnityEngine;

namespace PeepingHG2.View.LaserPointerGame
{
	public class PPLaserCatLookAt : MonoBehaviour
	{
		public Transform HeadBone;

		public Transform Target;

		public Vector3 LookAtAxis = Vector3.forward;

		public float MaxAngle = 60f;

		public float SmoothSpeed = 5f;

		public float TargetSmoothTime = 0.2f;

		public float MinDistance = 0.5f;

		[Range(0f, 1f)]
		public float Weight = 1f;

		public bool IsLaserActive;

		public bool IsOccluded;

		private float m_CurrentWeight;

		private Vector3 m_SmoothedTargetPos;

		private Vector3 m_PosVelocity;

		private Vector3 m_ReferenceDir;

		private Vector3 m_LastValidTargetPos;

		private Vector3 m_InitialCenterPos;

		private bool m_IsFirstFrame = true;

		public bool IsTargetValid { get; private set; }

		public void ForceSetPosition(Vector3 pos)
		{
			m_SmoothedTargetPos = pos;
			m_LastValidTargetPos = pos;
			m_InitialCenterPos = pos;
			m_PosVelocity = Vector3.zero;
			m_IsFirstFrame = false;
			if (Target != null)
			{
				Target.position = pos;
			}
			if (HeadBone != null)
			{
				m_ReferenceDir = (pos - HeadBone.position).normalized;
			}
		}

		private void LateUpdate()
		{
			if (HeadBone == null || Target == null || m_ReferenceDir == Vector3.zero)
			{
				return;
			}
			if (m_IsFirstFrame)
			{
				ForceSetPosition(Target.position);
			}
			Vector3 normalized = (Target.position - HeadBone.position).normalized;
			float num = Vector3.Angle(m_ReferenceDir, normalized);
			IsTargetValid = IsLaserActive && num <= MaxAngle && !IsOccluded;
			if (IsTargetValid)
			{
				m_LastValidTargetPos = Target.position;
			}
			else
			{
				m_LastValidTargetPos = m_InitialCenterPos;
			}
			m_CurrentWeight = Mathf.Lerp(m_CurrentWeight, Weight, Time.deltaTime * SmoothSpeed);
			if (!(m_CurrentWeight <= 0.001f))
			{
				m_SmoothedTargetPos = Vector3.SmoothDamp(m_SmoothedTargetPos, m_LastValidTargetPos, ref m_PosVelocity, TargetSmoothTime);
				Vector3 forward = m_SmoothedTargetPos - HeadBone.position;
				if (forward.magnitude < MinDistance)
				{
					forward = forward.normalized * MinDistance;
				}
				Quaternion b = Quaternion.LookRotation(forward);
				HeadBone.rotation = Quaternion.Slerp(HeadBone.rotation, b, m_CurrentWeight);
			}
		}
	}
}
