using System.Collections;
using System.Collections.Generic;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using UnityEngine.Serialization;

namespace PeepingHG2.View
{
	public class PPAutoDoorView : MonoBehaviour
	{
		[Header("門的 Animator，用 bool 參數切開／關")]
		[SerializeField]
		private Animator m_Animator;

		[SerializeField]
		private string m_OpenParam = "IsOpen";

		[Header("主角離開感應區後幾秒關門")]
		[SerializeField]
		[Min(0f)]
		private float m_CloseDelay = 1.5f;

		[Header("半途反轉：關到一半再進區就從目前位置開回去（反之亦然）。Closing 可用同一個 clip 把狀態 Speed 設 -1，或獨立倒放 clip")]
		[SerializeField]
		private bool m_ReverseMidway = true;

		[SerializeField]
		private string m_OpeningStateName = "Opening";

		[SerializeField]
		private string m_ClosingStateName = "Closing";

		[Tooltip("Closing 狀態是用 Opening 同一個 clip 把 Speed 設 -1（勾），還是獨立的倒放 clip（不勾）")]
		[SerializeField]
		private bool m_ClosingUsesNegativeSpeed = true;

		[Tooltip("負速度狀態（Speed -1）進入時 Unity 從尾端起播、normalizedTime 從 1 走到 0，數值即門的開度。若實測你的版本是從 0 走到 1，勾這個做鏡像換算")]
		[SerializeField]
		private bool m_ReverseStateTimeIsMirrored;

		private int m_OpeningStateHash;

		private int m_ClosingStateHash;

		[Header("感應區（子物件的 isTrigger Collider2D），可多個，例：門內側一區、門外側一區。留空會自動抓所有子物件")]
		[SerializeField]
		private PPAutoDoorSensor[] m_Sensors;

		[Header("開關門音效：各照一次完整動作（全關→全開／全開→全關）的長度製作。\n半途反轉時跳到對應開度的位置播，反方向的音效淡出停掉")]
		[SerializeField]
		private EventReference m_OpenSfx;

		[Tooltip("開門音效裡「門從全關到全開」對應的秒數，用來把開度換算成音效位置。\n0＝直接用 FMOD event 的長度。event 尾端有殘響、比門的動作長時才需要填（填開門動畫的秒數）")]
		[SerializeField]
		[Min(0f)]
		private float m_OpenSfxSyncLength;

		[SerializeField]
		private EventReference m_CloseSfx;

		[Tooltip("關門音效裡「門從全開到全關」對應的秒數。0＝直接用 FMOD event 的長度")]
		[SerializeField]
		[Min(0f)]
		private float m_CloseSfxSyncLength;

		[Tooltip("門不在主攝影機畫面內就不出聲（切地點、開監視器時）")]
		[FormerlySerializedAs("m_OpenSfxOnlyWhenOnScreen")]
		[SerializeField]
		private bool m_SfxOnlyWhenOnScreen = true;

		private const float k_SfxScreenMargin = 1f;

		private EventInstance m_OpenSfxInstance;

		private EventInstance m_CloseSfxInstance;

		private const string k_PlayerTag = "Player";

		private readonly HashSet<PPAutoDoorSensor> m_OccupiedSensors = new HashSet<PPAutoDoorSensor>();

		private Coroutine m_CloseRoutine;

		private bool m_IsOpen;

		public bool IsOpen => m_IsOpen;

		private void Awake()
		{
			if (m_Animator == null)
			{
				m_Animator = GetComponentInChildren<Animator>();
			}
			m_OpeningStateHash = Animator.StringToHash(m_OpeningStateName);
			m_ClosingStateHash = Animator.StringToHash(m_ClosingStateName);
			if (m_Sensors == null || m_Sensors.Length == 0)
			{
				m_Sensors = GetComponentsInChildren<PPAutoDoorSensor>(includeInactive: true);
			}
			if (m_Sensors.Length == 0)
			{
				PPLog.Warning("[PPAutoDoorView] " + name + " 沒有感應區（PPAutoDoorSensor），自動門不會動作");
				return;
			}
			PPAutoDoorSensor[] sensors = m_Sensors;
			foreach (PPAutoDoorSensor pPAutoDoorSensor in sensors)
			{
				if (pPAutoDoorSensor != null)
				{
					pPAutoDoorSensor.SetOwner(this);
				}
			}
		}

		private void OnDisable()
		{
			m_OccupiedSensors.Clear();
			StopCloseRoutine();
			SetOpen(isOpen: false, playSfx: false);
		}

		public void NotifyEnter(PPAutoDoorSensor sensor, Collider2D collision)
		{
			if (IsPlayer(collision))
			{
				m_OccupiedSensors.Add(sensor);
				StopCloseRoutine();
				SetOpen(isOpen: true);
			}
		}

		public void NotifyExit(PPAutoDoorSensor sensor, Collider2D collision)
		{
			if (IsPlayer(collision))
			{
				NotifySensorCleared(sensor);
			}
		}

		public void NotifySensorCleared(PPAutoDoorSensor sensor)
		{
			if (m_OccupiedSensors.Remove(sensor) && m_OccupiedSensors.Count <= 0 && isActiveAndEnabled)
			{
				StopCloseRoutine();
				m_CloseRoutine = StartCoroutine(CloseAfterDelay());
			}
		}

		public void ForgetSensor(PPAutoDoorSensor sensor)
		{
			m_OccupiedSensors.Remove(sensor);
		}

		private static bool IsPlayer(Collider2D collision)
		{
			if (collision != null)
			{
				return collision.CompareTag("Player");
			}
			return false;
		}

		private IEnumerator CloseAfterDelay()
		{
			yield return new WaitForSeconds(m_CloseDelay);
			m_CloseRoutine = null;
			SetOpen(isOpen: false);
		}

		private void StopCloseRoutine()
		{
			if (m_CloseRoutine != null)
			{
				StopCoroutine(m_CloseRoutine);
				m_CloseRoutine = null;
			}
		}

		private void SetOpen(bool isOpen, bool playSfx = true)
		{
			bool flag = isOpen != m_IsOpen;
			m_IsOpen = isOpen;
			if (flag || !playSfx)
			{
				StopSfx(ref m_OpenSfxInstance);
				StopSfx(ref m_CloseSfxInstance);
			}
			if (!(m_Animator == null) && !string.IsNullOrEmpty(m_OpenParam))
			{
				if (flag & playSfx)
				{
					PlayDoorSfx(isOpen);
				}
				m_Animator.SetBool(m_OpenParam, isOpen);
				ReverseMidwayIfNeeded(isOpen);
			}
		}

		private void PlayDoorSfx(bool isOpen)
		{
			float opennessForSfx = GetOpennessForSfx(isOpen);
			if (isOpen)
			{
				PlaySfx(m_OpenSfx, m_OpenSfxSyncLength, opennessForSfx, ref m_OpenSfxInstance, "開門");
			}
			else
			{
				PlaySfx(m_CloseSfx, m_CloseSfxSyncLength, 1f - opennessForSfx, ref m_CloseSfxInstance, "關門");
			}
		}

		private float GetOpennessForSfx(bool isOpen)
		{
			float result = (isOpen ? 0f : 1f);
			if (!m_ReverseMidway)
			{
				return result;
			}
			AnimatorStateInfo currentAnimatorStateInfo = m_Animator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.shortNameHash == m_ClosingStateHash || currentAnimatorStateInfo.shortNameHash == m_OpeningStateHash)
			{
				return GetOpenness(currentAnimatorStateInfo);
			}
			if (m_Animator.IsInTransition(0))
			{
				int shortNameHash = m_Animator.GetNextAnimatorStateInfo(0).shortNameHash;
				if (shortNameHash == m_ClosingStateHash)
				{
					return 1f;
				}
				if (shortNameHash == m_OpeningStateHash)
				{
					return 0f;
				}
			}
			return result;
		}

		private void PlaySfx(EventReference eventRef, float syncLengthSetting, float progress, ref EventInstance slot, string label)
		{
			if (eventRef.IsNull || progress >= 1f || (m_SfxOnlyWhenOnScreen && !PPScreenVisibility.IsOnScreen(transform, 1f)))
			{
				return;
			}
			StopSfx(ref slot);
			EventInstance eventInstance;
			try
			{
				eventInstance = RuntimeManager.CreateInstance(eventRef);
			}
			catch (EventNotFoundException ex)
			{
				PPLog.Warning("[PPAutoDoorView] " + name + " 找不到" + label + "音效 event：" + ex.Message);
				return;
			}
			if (!eventInstance.isValid())
			{
				return;
			}
			if (progress > 0f)
			{
				float sfxSyncLength = GetSfxSyncLength(eventInstance, syncLengthSetting);
				if (sfxSyncLength > 0f)
				{
					eventInstance.setTimelinePosition(Mathf.RoundToInt(progress * sfxSyncLength * 1000f));
				}
			}
			eventInstance.set3DAttributes(Vector3.zero.To3DAttributes());
			eventInstance.start();
			eventInstance.release();
			slot = eventInstance;
		}

		private static float GetSfxSyncLength(EventInstance instance, float syncLengthSetting)
		{
			if (syncLengthSetting > 0f)
			{
				return syncLengthSetting;
			}
			if (instance.getDescription(out var description) == RESULT.OK && description.getLength(out var length) == RESULT.OK)
			{
				return (float)length * 0.001f;
			}
			return 0f;
		}

		private static void StopSfx(ref EventInstance instance)
		{
			if (instance.isValid())
			{
				instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
				instance.clearHandle();
			}
		}

		private void ReverseMidwayIfNeeded(bool isOpen)
		{
			if (m_ReverseMidway)
			{
				int num = (isOpen ? m_ClosingStateHash : m_OpeningStateHash);
				int stateNameHash = (isOpen ? m_OpeningStateHash : m_ClosingStateHash);
				AnimatorStateInfo currentAnimatorStateInfo = m_Animator.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.shortNameHash == num)
				{
					float openness = GetOpenness(currentAnimatorStateInfo);
					float normalizedTime = (isOpen ? openness : OpennessToClosingOffset(openness));
					m_Animator.Play(stateNameHash, 0, normalizedTime);
				}
			}
		}

		private static bool IsPlayingBackward(AnimatorStateInfo info)
		{
			return info.speed * info.speedMultiplier < 0f;
		}

		private float GetOpenness(AnimatorStateInfo info)
		{
			float normalizedTime = info.normalizedTime;
			if (!IsPlayingBackward(info))
			{
				float num = Mathf.Clamp01(normalizedTime);
				if (info.shortNameHash != m_ClosingStateHash)
				{
					return num;
				}
				return 1f - num;
			}
			float value = ((normalizedTime >= 0f) ? normalizedTime : (1f + normalizedTime));
			value = Mathf.Clamp01(value);
			if (!m_ReverseStateTimeIsMirrored)
			{
				return value;
			}
			return 1f - value;
		}

		private float OpennessToClosingOffset(float openness)
		{
			if (!m_ClosingUsesNegativeSpeed)
			{
				return 1f - openness;
			}
			if (!m_ReverseStateTimeIsMirrored)
			{
				return openness;
			}
			return 1f - openness;
		}
	}
}
