using System.Collections.Generic;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using FMOD.Studio;
using FMODUnity;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PeepingHG2.View.TouchGame
{
	public class PPTouchGamePunishmentMechanic : PPTouchGameLevelMechanic
	{
		[Header("觸發條件")]
		[Tooltip("哪個體位索引會累積懲罰計量條（對應 LevelData.Positions 陣列）")]
		[SerializeField]
		private int m_TriggerPositionIndex;

		[Tooltip("累積多少秒觸發懲罰")]
		[SerializeField]
		private float m_PunishmentDuration = 3f;

		[Header("懲罰動畫")]
		[SerializeField]
		private string m_PunishmentBool = "Punishment";

		[Tooltip("觸發懲罰時要設定 bool 的所有 Animator")]
		[SerializeField]
		private List<Animator> m_PunishmentAnimators;

		[Header("懲罰音效")]
		[Tooltip("懲罰循環動畫（下方指定的 Animator 停在指定 state）播放期間持續播放（Loop），離開該 state、遊戲結束時停止（允許 FMOD 端淡出）。\nFMOD event 沒有 loop region 時，播完會由程式重新 start。留空＝不播。")]
		[SerializeField]
		private EventReference m_PunishmentSfx;

		[Tooltip("判斷懲罰循環動畫用的 Animator（凜：container-Lowerbody）。")]
		[SerializeField]
		private Animator m_PunishmentSfxAnimator;

		[Tooltip("懲罰循環動畫的 State 名稱（base layer；凜：pissed-off-loop）。")]
		[SerializeField]
		private string m_PunishmentSfxStateName = "pissed-off-loop";

		[Header("逃脫動畫")]
		[Tooltip("bool 設回 false 後，等待哪個 Animator 上的逃脫動畫播完才解除封鎖")]
		[SerializeField]
		private Animator m_EscapeAnimatorToWatch;

		[Tooltip("逃脫動畫的 State 名稱（留空則不等待）")]
		[SerializeField]
		private string m_EscapeAnimationStateName;

		[Header("逃脫提示 UI")]
		[Tooltip("懲罰期間顯示的提示 GameObject（含搖動圖示與逃脫環形 Slider）")]
		[SerializeField]
		private GameObject m_EscapeHintObject;

		[Tooltip("環形逃脫進度條")]
		[SerializeField]
		private Slider m_EscapeSlider;

		[Header("逃脫參數")]
		[Tooltip("逃脫所需累積值")]
		[SerializeField]
		private float m_EscapeRequiredValue = 100f;

		[Tooltip("滑鼠速度需超過此閾值（% 螢幕寬/秒，例如 5 = 每秒移動螢幕寬度的 5%）才算有效搖動")]
		[SerializeField]
		private float m_MouseSpeedThreshold = 5f;

		[Tooltip("每移動螢幕寬度 1% 增加的逃脫值（預設 3 → 約 2 秒連續搖動可逃脫）")]
		[SerializeField]
		private float m_EscapeGrowthPerUnit = 3f;

		private RectTransform m_TouchZoneRect;

		private UnityEngine.Camera m_TouchZoneCamera;

		private bool m_IsTouchingInPosition;

		private float m_Accumulation;

		private bool m_IsPunishing;

		private bool m_IsPlayingEscapeAnimation;

		private float m_EscapeProgress;

		private Vector2 m_LastMousePosition;

		private CancellationTokenSource m_EscapeCts;

		private EventInstance m_PunishmentSfxInstance;

		public override bool BlocksNormalInput
		{
			get
			{
				if (!m_IsPunishing)
				{
					return m_IsPlayingEscapeAnimation;
				}
				return true;
			}
		}

		public override void OnGameStart(RectTransform touchZoneRect)
		{
			m_TouchZoneRect = touchZoneRect;
			if (touchZoneRect != null)
			{
				Canvas componentInParent = touchZoneRect.GetComponentInParent<Canvas>();
				m_TouchZoneCamera = ((componentInParent != null) ? componentInParent.worldCamera : null);
			}
			m_EscapeHintObject?.SetActive(value: false);
			m_LastMousePosition = Mouse.current?.position.ReadValue() ?? Vector2.zero;
		}

		public override void OnTouchDown(int positionIndex)
		{
			if (!m_IsPunishing)
			{
				m_IsTouchingInPosition = positionIndex == m_TriggerPositionIndex;
			}
		}

		public override void OnTouchUp(int positionIndex)
		{
			m_IsTouchingInPosition = false;
		}

		public override void OnGameUpdate(float deltaTime)
		{
			UpdatePunishmentSfx();
			if (m_IsPunishing)
			{
				UpdateEscape(deltaTime);
			}
			else if (!m_IsPlayingEscapeAnimation)
			{
				UpdateAccumulation(deltaTime);
			}
		}

		public override void OnGameEnd(bool success)
		{
			m_EscapeCts?.Cancel();
			StopPunishmentSfx();
			if (m_IsPunishing || m_IsPlayingEscapeAnimation)
			{
				foreach (Animator punishmentAnimator in m_PunishmentAnimators)
				{
					if (punishmentAnimator != null)
					{
						punishmentAnimator.SetBool(m_PunishmentBool, value: false);
					}
				}
			}
			ResetState();
			m_EscapeHintObject?.SetActive(value: false);
		}

		private void UpdateAccumulation(float deltaTime)
		{
			if (m_IsTouchingInPosition)
			{
				m_Accumulation += deltaTime;
				if (m_Accumulation >= m_PunishmentDuration)
				{
					TriggerPunishment();
				}
			}
		}

		private void TriggerPunishment()
		{
			m_IsPunishing = true;
			m_Accumulation = 0f;
			m_EscapeProgress = 0f;
			foreach (Animator punishmentAnimator in m_PunishmentAnimators)
			{
				if (punishmentAnimator != null)
				{
					punishmentAnimator.SetBool(m_PunishmentBool, value: true);
				}
			}
			m_EscapeHintObject?.SetActive(value: true);
			if (m_EscapeSlider != null)
			{
				m_EscapeSlider.value = 0f;
			}
			m_LastMousePosition = Mouse.current?.position.ReadValue() ?? Vector2.zero;
		}

		private void UpdatePunishmentSfx()
		{
			if (!(m_PunishmentSfxAnimator != null) || string.IsNullOrEmpty(m_PunishmentSfxStateName) || !m_PunishmentSfxAnimator.isActiveAndEnabled || !m_PunishmentSfxAnimator.GetCurrentAnimatorStateInfo(0).IsName(m_PunishmentSfxStateName))
			{
				StopPunishmentSfx();
			}
			else if (m_PunishmentSfxInstance.isValid())
			{
				m_PunishmentSfxInstance.getPlaybackState(out var state);
				if (state == PLAYBACK_STATE.STOPPED)
				{
					m_PunishmentSfxInstance.start();
				}
			}
			else
			{
				if (m_PunishmentSfx.IsNull)
				{
					return;
				}
				PPAudioManager pPAudioManager = ((Singleton<PPMainApplication>.Instance != null) ? Singleton<PPMainApplication>.Instance.AudioManager : null);
				if (pPAudioManager != null)
				{
					m_PunishmentSfxInstance = pPAudioManager.CreateAudio(m_PunishmentSfx);
					if (m_PunishmentSfxInstance.isValid())
					{
						m_PunishmentSfxInstance.start();
					}
				}
			}
		}

		private void StopPunishmentSfx()
		{
			if (m_PunishmentSfxInstance.isValid())
			{
				m_PunishmentSfxInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
				m_PunishmentSfxInstance.release();
				m_PunishmentSfxInstance.clearHandle();
			}
		}

		private void OnDestroy()
		{
			StopPunishmentSfx();
		}

		private void UpdateEscape(float deltaTime)
		{
			if (Mouse.current == null)
			{
				return;
			}
			Vector2 vector = Mouse.current.position.ReadValue();
			Vector2 vector2 = vector - m_LastMousePosition;
			m_LastMousePosition = vector;
			if (IsMouseInTouchZone(vector) && deltaTime > 0f)
			{
				float num = vector2.magnitude / (float)Screen.width * 100f;
				if (num / deltaTime > m_MouseSpeedThreshold)
				{
					m_EscapeProgress = Mathf.Min(m_EscapeProgress + num * m_EscapeGrowthPerUnit, m_EscapeRequiredValue);
				}
			}
			if (m_EscapeSlider != null)
			{
				m_EscapeSlider.value = m_EscapeProgress / m_EscapeRequiredValue;
			}
			if (m_EscapeProgress >= m_EscapeRequiredValue)
			{
				BeginEscape();
			}
		}

		private void BeginEscape()
		{
			m_IsPunishing = false;
			m_IsPlayingEscapeAnimation = true;
			foreach (Animator punishmentAnimator in m_PunishmentAnimators)
			{
				if (punishmentAnimator != null)
				{
					punishmentAnimator.SetBool(m_PunishmentBool, value: false);
				}
			}
			m_EscapeHintObject?.SetActive(value: false);
			m_EscapeCts = new CancellationTokenSource();
			WaitForEscapeAnimation(m_EscapeCts.Token).Forget();
		}

		private async UniTaskVoid WaitForEscapeAnimation(CancellationToken ct)
		{
			Animator watcher = m_EscapeAnimatorToWatch;
			if (watcher != null && !string.IsNullOrEmpty(m_EscapeAnimationStateName))
			{
				await UniTask.NextFrame(ct);
				await UniTask.WaitUntil(() => watcher.GetCurrentAnimatorStateInfo(0).IsName(m_EscapeAnimationStateName), PlayerLoopTiming.Update, ct);
				await UniTask.WaitUntil(() =>
				{
					AnimatorStateInfo currentAnimatorStateInfo = watcher.GetCurrentAnimatorStateInfo(0);
					return !watcher.IsInTransition(0) && currentAnimatorStateInfo.normalizedTime >= 1f;
				}, PlayerLoopTiming.Update, ct);
			}
			if (!ct.IsCancellationRequested)
			{
				FinishEscape();
			}
		}

		private void FinishEscape()
		{
			m_IsPlayingEscapeAnimation = false;
			ResetState();
		}

		private bool IsMouseInTouchZone(Vector2 screenPos)
		{
			if (m_TouchZoneRect == null)
			{
				return true;
			}
			return RectTransformUtility.RectangleContainsScreenPoint(m_TouchZoneRect, screenPos, m_TouchZoneCamera);
		}

		private void ResetState()
		{
			m_IsPunishing = false;
			m_IsPlayingEscapeAnimation = false;
			m_EscapeProgress = 0f;
			m_Accumulation = 0f;
			m_IsTouchingInPosition = false;
			m_EscapeCts?.Dispose();
			m_EscapeCts = null;
			if (m_EscapeSlider != null)
			{
				m_EscapeSlider.value = 0f;
			}
		}
	}
}
