using Common.Utilities;
using DG.Tweening;
using FMOD.Studio;
using FMODUnity;
using LuXuan.UI;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View.PumpGame
{
	public class PPPageView_PumpGame : PPPageViewBase
	{
		[Header("Settings")]
		[SerializeField]
		private Animator m_Animator;

		[SerializeField]
		private string m_AnimatorBoolName = "IsOn";

		[Header("Rumble")]
		[SerializeField]
		private Transform m_RumbleTarget;

		[SerializeField]
		private float m_RumbleStrength = 0.1f;

		[SerializeField]
		private int m_RumbleVibrato = 10;

		[SerializeField]
		private float m_RumbleRandomness = 90f;

		[Header("Valve Rumble (Vertical)")]
		[SerializeField]
		private Transform m_ValveTarget;

		[SerializeField]
		private float m_ValveRumbleStrengthY = 0.05f;

		[Header("Valve Cooldown")]
		[SerializeField]
		private GameObject m_ValveIndicator;

		private float m_ValveCooldown = 2f;

		[Header("Sfx")]
		[Tooltip("水泵運轉中的循環音，Animator 停在 On Loop 狀態時播放（FMOD event 本身需為 loop，建議在 event 端加 AHDSR release 讓關閉動畫期間有收尾）")]
		[SerializeField]
		private EventReference m_SfxRef_OnLoop;

		private bool m_IsOn;

		private bool m_IsValveInCooldown;

		private Tween m_RumbleTween;

		private Tween m_ValveRumbleTween;

		private Vector3 m_OriginalLocalPosition;

		private Vector3 m_ValveOriginalLocalPosition;

		private int m_RumbleRequestCount;

		private EventInstance m_OnLoopSfxInstance;

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
			m_OriginalLocalPosition = m_RumbleTarget.localPosition;
			m_ValveOriginalLocalPosition = m_ValveTarget.localPosition;
		}

		public override void OpenPage()
		{
			base.OpenPage();
			m_IsValveInCooldown = false;
			UpdateView();
		}

		public void UpdateView(bool isClickValveAutomatically = false)
		{
			if (gameObject.activeInHierarchy)
			{
				bool flag = Singleton<PPMainApplication>.Instance.StoryManager.HasCompletedConditionId("balcony_pump_off");
				m_IsOn = !flag;
				m_Animator.SetBool(m_AnimatorBoolName, m_IsOn);
				if (m_IsOn)
				{
					m_Animator.Play("On Loop", 0, 0f);
				}
				else
				{
					m_Animator.Play("Default", 0, 0f);
				}
				if (m_ValveIndicator != null)
				{
					m_ValveIndicator.SetActive(!m_IsValveInCooldown);
				}
				if (isClickValveAutomatically)
				{
					HandleOnValveClick();
				}
			}
		}

		public void HandleOnValveClick()
		{
			if (m_IsValveInCooldown)
			{
				return;
			}
			m_IsValveInCooldown = true;
			if (m_ValveIndicator != null)
			{
				m_ValveIndicator.SetActive(value: false);
			}
			m_IsOn = !m_IsOn;
			PPStoryManager storyManager = Singleton<PPMainApplication>.Instance.StoryManager;
			if (m_IsOn)
			{
				storyManager.AddCompletedConditionId("balcony_pump_on");
				storyManager.RemoveCompletedConditionId("balcony_pump_off");
			}
			else
			{
				storyManager.AddCompletedConditionId("balcony_pump_off");
				storyManager.RemoveCompletedConditionId("balcony_pump_on");
			}
			UpdateAnimator();
			DOVirtual.DelayedCall(m_ValveCooldown, () =>
			{
				m_IsValveInCooldown = false;
				if (m_ValveIndicator != null)
				{
					m_ValveIndicator.SetActive(value: true);
				}
			}).SetTarget(this);
		}

		private void UpdateAnimator()
		{
			m_Animator.SetBool(m_AnimatorBoolName, m_IsOn);
		}

		public void SetRumbleActive(bool active, float strength = -1f)
		{
			if (active)
			{
				m_RumbleRequestCount++;
				ApplyRumble(strength);
				return;
			}
			m_RumbleRequestCount--;
			if (m_RumbleRequestCount <= 0)
			{
				m_RumbleRequestCount = 0;
				KillRumble();
			}
		}

		private void ApplyRumble(float strength)
		{
			float num = ((strength > 0f) ? strength : m_RumbleStrength);
			if (m_RumbleTween != null && m_RumbleTween.IsActive())
			{
				m_RumbleTween.Kill();
			}
			m_RumbleTween = m_RumbleTarget.DOShakePosition(0.8f, num, m_RumbleVibrato, m_RumbleRandomness, snapping: false, fadeOut: false).SetLoops(-1, LoopType.Restart);
			if (m_ValveRumbleTween != null && m_ValveRumbleTween.IsActive())
			{
				m_ValveRumbleTween.Kill();
			}
			float num2 = num / Mathf.Max(m_RumbleStrength, 0.001f);
			float y = m_ValveRumbleStrengthY * num2;
			m_ValveRumbleTween = m_ValveTarget.DOShakePosition(0.8f, new Vector3(0f, y, 0f), m_RumbleVibrato, m_RumbleRandomness, snapping: false, fadeOut: false).SetLoops(-1, LoopType.Restart);
		}

		private void KillRumble()
		{
			if (m_RumbleTween != null)
			{
				m_RumbleTween.Kill();
				m_RumbleTween = null;
			}
			if (m_ValveRumbleTween != null)
			{
				m_ValveRumbleTween.Kill();
				m_ValveRumbleTween = null;
			}
			m_RumbleTarget.localPosition = m_OriginalLocalPosition;
			m_ValveTarget.localPosition = m_ValveOriginalLocalPosition;
		}

		public void SetOnLoopSfxActive(bool active)
		{
			if (active)
			{
				if (m_OnLoopSfxInstance.isValid() || m_SfxRef_OnLoop.IsNull)
				{
					return;
				}
				PPAudioManager pPAudioManager = Singleton<PPMainApplication>.Instance?.AudioManager;
				if (pPAudioManager != null)
				{
					m_OnLoopSfxInstance = pPAudioManager.CreateAudio(m_SfxRef_OnLoop);
					if (m_OnLoopSfxInstance.isValid())
					{
						m_OnLoopSfxInstance.start();
					}
				}
			}
			else if (m_OnLoopSfxInstance.isValid())
			{
				m_OnLoopSfxInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
				m_OnLoopSfxInstance.release();
				m_OnLoopSfxInstance.clearHandle();
			}
		}

		protected override void OnDestroy()
		{
			SetOnLoopSfxActive(active: false);
			KillRumble();
			DOTween.Kill(this);
			base.OnDestroy();
		}
	}
}
