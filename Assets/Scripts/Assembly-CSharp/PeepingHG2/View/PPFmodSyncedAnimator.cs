using System;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

namespace PeepingHG2.View
{
	[RequireComponent(typeof(Animator))]
	public class PPFmodSyncedAnimator : MonoBehaviour
	{
		[Tooltip("要播的 FMOD event。event 本身要循環（timeline 設 loop region）")]
		[SerializeField]
		private EventReference m_EventRef;

		[Header("FMOD loop region（照 FMOD Studio 裡的數值填）")]
		[Tooltip("loop region 起點（秒）。蓋住整首時填 0")]
		[SerializeField]
		[Min(0f)]
		private float m_LoopStart;

		[Tooltip("loop region 長度（秒）。0 = 從起點到 event 結尾")]
		[SerializeField]
		[Min(0f)]
		private float m_LoopLength;

		[Header("微調")]
		[Tooltip("手動微調（毫秒）。動畫看起來比音樂慢 → 往正調；比音樂快 → 往負調。\n輸出延遲（DSP buffer）已自動扣除，這裡只補剩下的誤差。")]
		[SerializeField]
		private float m_OffsetMs;

		[Tooltip("誤差超過這個秒數就直接跳回音樂位置（卡頓後）；以內則慢慢追上，避免動畫一頓一頓")]
		[SerializeField]
		[Min(0.01f)]
		private float m_ResyncThreshold = 0.05f;

		private const float k_CorrectionRate = 4f;

		private const float k_StartTimeout = 1.5f;

		private Animator m_Animator;

		private float m_OriginalSpeed = 1f;

		private float m_ClipLength;

		private float m_LoopStartSec;

		private float m_LoopLengthSec;

		private float m_OutputLatency;

		private EventInstance m_Instance;

		private int m_StateHash;

		private float m_WaitTime;

		private bool m_SawPlaying;

		private bool m_GaveUp;

		private bool m_WarnedNoLoop;

		private bool m_HasClock;

		private double m_Clock;

		private int m_LastPositionMs;

		private int m_LoopCount;

		public bool IsSynced
		{
			get
			{
				if (m_Instance.isValid() && m_SawPlaying)
				{
					return !m_GaveUp;
				}
				return false;
			}
		}

		public float MusicTime => FoldToTimeline(m_Clock);

		public float OutputLatency => m_OutputLatency;

		private void OnEnable()
		{
			m_Animator = GetComponent<Animator>();
			m_OriginalSpeed = m_Animator.speed;
			m_StateHash = 0;
			m_WaitTime = 0f;
			m_SawPlaying = false;
			m_GaveUp = false;
			ResetClock();
			m_ClipLength = 0f;
			if (m_EventRef.IsNull || m_Animator.runtimeAnimatorController == null)
			{
				return;
			}
			try
			{
				m_Instance = RuntimeManager.CreateInstance(m_EventRef);
			}
			catch (EventNotFoundException)
			{
				PPLog.Warning($"[PPFmodSyncedAnimator] {name}: 找不到 event {m_EventRef}，動畫改為自己跑");
				m_Instance.clearHandle();
				return;
			}
			if (m_Instance.isValid())
			{
				if (!ResolveLoop())
				{
					ReleaseInstance();
					return;
				}
				m_OutputLatency = ResolveOutputLatency();
				m_Animator.speed = 0f;
				m_Instance.start();
			}
		}

		private void OnDisable()
		{
			ReleaseInstance();
			if (m_Animator != null)
			{
				m_Animator.speed = m_OriginalSpeed;
			}
		}

		private void Update()
		{
			if (!m_Instance.isValid() || m_GaveUp)
			{
				return;
			}
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			m_Instance.getPlaybackState(out var state);
			if (!m_SawPlaying)
			{
				if (state != PLAYBACK_STATE.PLAYING)
				{
					m_WaitTime += unscaledDeltaTime;
					if (m_WaitTime > 1.5f)
					{
						PPLog.Warning($"[PPFmodSyncedAnimator] {name}: event {m_EventRef} 一直沒開始播，動畫改為自己跑");
						m_GaveUp = true;
						m_Animator.speed = m_OriginalSpeed;
					}
					else
					{
						ApplyAnimation(0f);
					}
					return;
				}
				m_SawPlaying = true;
			}
			if (state == PLAYBACK_STATE.STOPPED)
			{
				if (!m_WarnedNoLoop)
				{
					PPLog.Warning($"[PPFmodSyncedAnimator] {name}: event {m_EventRef} 播完停止了，請在 FMOD timeline 設 loop region。先自動重播");
					m_WarnedNoLoop = true;
				}
				m_Instance.start();
				ResetClock();
				ApplyAnimation(0f);
				return;
			}
			m_Instance.getTimelinePosition(out var position);
			if ((float)position < (float)m_LastPositionMs - m_LoopLengthSec * 500f)
			{
				m_LoopCount++;
			}
			m_LastPositionMs = position;
			double num = (double)position * 0.001 + (double)m_LoopCount * (double)m_LoopLengthSec - (double)m_OutputLatency;
			if (!m_HasClock && num < 0.0)
			{
				ApplyAnimation(0f);
				return;
			}
			m_Instance.getPaused(out var paused);
			if (!m_HasClock | paused)
			{
				m_Clock = num;
				m_HasClock = true;
			}
			else
			{
				m_Clock += unscaledDeltaTime;
				double num2 = num - m_Clock;
				if (Math.Abs(num2) > (double)m_ResyncThreshold)
				{
					m_Clock = num;
				}
				else
				{
					m_Clock += num2 * (double)Mathf.Clamp01(unscaledDeltaTime * 4f);
				}
			}
			ApplyAnimation(FoldToTimeline(m_Clock));
		}

		private void ResetClock()
		{
			m_HasClock = false;
			m_Clock = 0.0;
			m_LastPositionMs = 0;
			m_LoopCount = 0;
		}

		private float FoldToTimeline(double unwrapped)
		{
			if (unwrapped < 0.0)
			{
				return 0f;
			}
			double num = m_LoopStartSec + m_LoopLengthSec;
			if (unwrapped < num || m_LoopLengthSec <= 0f)
			{
				return (float)unwrapped;
			}
			double num2 = (unwrapped - (double)m_LoopStartSec) % (double)m_LoopLengthSec;
			return (float)((double)m_LoopStartSec + num2);
		}

		private void ApplyAnimation(float timelineTime)
		{
			if (m_StateHash != 0 || TryResolveState())
			{
				float normalizedTime = Mathf.Repeat((timelineTime + m_OffsetMs * 0.001f) / m_ClipLength, 1f);
				m_Animator.Play(m_StateHash, 0, normalizedTime);
			}
		}

		private bool TryResolveState()
		{
			if (!m_Animator.isInitialized)
			{
				return false;
			}
			AnimatorClipInfo[] currentAnimatorClipInfo = m_Animator.GetCurrentAnimatorClipInfo(0);
			if (currentAnimatorClipInfo.Length == 0 || currentAnimatorClipInfo[0].clip == null || currentAnimatorClipInfo[0].clip.length <= 0f)
			{
				return false;
			}
			int fullPathHash = m_Animator.GetCurrentAnimatorStateInfo(0).fullPathHash;
			if (fullPathHash == 0)
			{
				return false;
			}
			m_StateHash = fullPathHash;
			AnimationClip clip = currentAnimatorClipInfo[0].clip;
			m_ClipLength = clip.length;
			float num = m_LoopStartSec + m_LoopLengthSec;
			if (m_ClipLength < num - 0.01f)
			{
				PPLog.Warning($"[PPFmodSyncedAnimator] {name}: clip「{clip.name}」{m_ClipLength:F3}s 比音樂 {num:F3}s 短，" + $"音樂播到 {m_ClipLength:F3}s 時動畫會從頭播。clip 請做成 {num:F3}s（照音樂秒數打 key）");
			}
			return true;
		}

		private bool ResolveLoop()
		{
			float num = 0f;
			if (m_Instance.getDescription(out var description) == RESULT.OK && description.getLength(out var length) == RESULT.OK)
			{
				num = (float)length * 0.001f;
			}
			m_LoopStartSec = m_LoopStart;
			m_LoopLengthSec = ((m_LoopLength > 0f) ? m_LoopLength : (num - m_LoopStart));
			if (m_LoopLengthSec <= 0f)
			{
				PPLog.Warning($"[PPFmodSyncedAnimator] {name}: loop 長度算不出來（event 長度 {num:F3}s、起點 {m_LoopStart:F3}s），請手動填 loop region");
				return false;
			}
			return true;
		}

		private static float ResolveOutputLatency()
		{
			FMOD.System coreSystem = RuntimeManager.CoreSystem;
			if (coreSystem.getDSPBufferSize(out var bufferlength, out var numbuffers) != RESULT.OK)
			{
				return 0f;
			}
			if (coreSystem.getSoftwareFormat(out var samplerate, out var _, out var _) != RESULT.OK || samplerate <= 0)
			{
				return 0f;
			}
			return (float)bufferlength * (float)numbuffers / (float)samplerate;
		}

		private void ReleaseInstance()
		{
			if (m_Instance.isValid())
			{
				m_Instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
				m_Instance.release();
				m_Instance.clearHandle();
			}
		}
	}
}
