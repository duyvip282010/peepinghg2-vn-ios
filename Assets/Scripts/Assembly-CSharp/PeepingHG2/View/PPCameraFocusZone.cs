using System.Collections.Generic;
using PeepingHG2.Character;
using Unity.Cinemachine;
using UnityEngine;

namespace PeepingHG2.View
{
	[DefaultExecutionOrder(-100)]
	[RequireComponent(typeof(Collider2D))]
	public class PPCameraFocusZone : MonoBehaviour
	{
		[Header("特寫鏡頭（平常關著，Priority 與場地鏡頭相同）")]
		[SerializeField]
		private CinemachineCamera m_FocusCamera;

		[Header("所屬場地的追隨鏡頭。它不在作用中（主角不在這個場地）時特寫鏡頭一律關閉")]
		[SerializeField]
		private CinemachineCamera m_LocationCamera;

		private readonly HashSet<Collider2D> m_PlayerColliders = new HashSet<Collider2D>();

		private bool m_IsFocusing;

		private bool m_CutNextBlend;

		private bool IsLocationCameraLive
		{
			get
			{
				if (!(m_LocationCamera == null))
				{
					return m_LocationCamera.isActiveAndEnabled;
				}
				return true;
			}
		}

		private void Awake()
		{
			if (m_FocusCamera != null)
			{
				m_FocusCamera.enabled = false;
			}
		}

		private void OnEnable()
		{
			CinemachineCore.BlendCreatedEvent.AddListener(OnBlendCreated);
		}

		private void OnDisable()
		{
			CinemachineCore.BlendCreatedEvent.RemoveListener(OnBlendCreated);
			m_PlayerColliders.Clear();
			if (m_IsFocusing)
			{
				SetFocus(focus: false, cut: false);
			}
		}

		private void OnTriggerEnter2D(Collider2D other)
		{
			if (IsPlayer(other))
			{
				m_PlayerColliders.Add(other);
			}
		}

		private void OnTriggerExit2D(Collider2D other)
		{
			m_PlayerColliders.Remove(other);
		}

		private void LateUpdate()
		{
			m_CutNextBlend = false;
			if (m_PlayerColliders.Count > 0)
			{
				m_PlayerColliders.RemoveWhere((Collider2D c) => c == null || !c.isActiveAndEnabled);
			}
			bool isLocationCameraLive = IsLocationCameraLive;
			bool flag = isLocationCameraLive && m_PlayerColliders.Count > 0;
			if (flag != m_IsFocusing)
			{
				SetFocus(flag, !isLocationCameraLive);
			}
		}

		private void SetFocus(bool focus, bool cut)
		{
			m_IsFocusing = focus;
			if (!(m_FocusCamera == null))
			{
				m_CutNextBlend = cut;
				m_FocusCamera.enabled = focus;
			}
		}

		private void OnBlendCreated(CinemachineCore.BlendEventParams evt)
		{
			if (m_CutNextBlend)
			{
				CinemachineBlend blend = evt.Blend;
				ICinemachineCamera focusCamera = m_FocusCamera;
				if (blend.CamA == focusCamera || blend.CamB == focusCamera)
				{
					blend.Duration = 0f;
					m_CutNextBlend = false;
				}
			}
		}

		private static bool IsPlayer(Collider2D other)
		{
			return other.GetComponentInParent<CharacterView_Protagonist>() != null;
		}
	}
}
