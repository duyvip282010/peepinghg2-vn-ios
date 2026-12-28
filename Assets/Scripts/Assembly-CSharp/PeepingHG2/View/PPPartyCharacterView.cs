using System;
using System.Collections;
using System.Collections.Generic;
using LuXuan.Audio.Unity;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.View
{
	public class PPPartyCharacterView : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		[Header("Animator")]
		[SerializeField]
		private Animator m_Animator;

		[SerializeField]
		private string m_IdleStateName = "Party_Idle";

		[SerializeField]
		private string m_BreakStateName = "Party_Break";

		[Tooltip("雙人 Idle 彩蛋的特殊 Idle state 名稱（沒參與彩蛋的角色留空即可）")]
		[SerializeField]
		private string m_DuoIdleStateName = "";

		[SerializeField]
		private float m_CrossFadeDuration = 0.15f;

		[Header("體位清單（至少一個，只有一個也需要，供 PostClimax 重啟）")]
		[SerializeField]
		private List<PPPartyPositionSetting> m_Positions = new List<PPPartyPositionSetting>();

		[Header("Hover 反白")]
		[SerializeField]
		private List<OutlineController> m_Outlines = new List<OutlineController>();

		private bool m_IsClickable;

		private bool m_IsInParty;

		private Coroutine m_ClimaxRoutine;

		private readonly List<(PPInteractableArea area, bool wasEnabled)> m_SuppressedAreas = new List<(PPInteractableArea, bool)>();

		private Vector3 m_PreDuoIdlePosition;

		private const float CLIMAX_ENTER_TIMEOUT = 3f;

		public PPPartyCharacterState State { get; private set; }

		public bool IsInDuoIdle { get; private set; }

		public int CurrentPositionIndex { get; private set; }

		public IReadOnlyList<PPPartyPositionSetting> Positions => m_Positions;

		public PPPartyPositionSetting CurrentPosition
		{
			get
			{
				if (m_Positions.Count <= 0)
				{
					return null;
				}
				return m_Positions[Mathf.Clamp(CurrentPositionIndex, 0, m_Positions.Count - 1)];
			}
		}

		private bool CanRespondToPointer
		{
			get
			{
				if (m_IsInParty && m_IsClickable)
				{
					return State != PPPartyCharacterState.Active;
				}
				return false;
			}
		}

		public event Action<PPPartyCharacterView> OnClicked;

		public bool ValidateAnimatorStates()
		{
			if (m_Animator == null)
			{
				PPLog.Error("[Party] 角色 " + name + " 沒有指定 Animator");
				return false;
			}
			if (!m_Animator.isActiveAndEnabled || m_Animator.runtimeAnimatorController == null)
			{
				return true;
			}
			if (m_Positions.Count == 0)
			{
				PPLog.Error("[Party] 角色 " + name + " 沒有設定任何體位");
				return false;
			}
			bool flag = ValidateState(m_IdleStateName, "Idle");
			flag &= ValidateState(m_BreakStateName, "Break");
			if (!string.IsNullOrEmpty(m_DuoIdleStateName))
			{
				flag &= ValidateState(m_DuoIdleStateName, "DuoIdle");
			}
			for (int i = 0; i < m_Positions.Count; i++)
			{
				flag &= ValidateState(m_Positions[i].ActiveStateName, $"體位[{i}] Active");
				flag &= ValidateState(m_Positions[i].ClimaxStateName, $"體位[{i}] Climax");
				flag &= ValidateState(m_Positions[i].PostClimaxStateName, $"體位[{i}] PostClimax");
			}
			return flag;
		}

		private bool ValidateState(string stateName, string label)
		{
			if (string.IsNullOrEmpty(stateName))
			{
				PPLog.Error("[Party] 角色 " + name + " 的 " + label + " state 名稱為空");
				return false;
			}
			if (!m_Animator.HasState(0, Animator.StringToHash(stateName)))
			{
				PPLog.Error("[Party] 角色 " + name + " 的 Animator 第 0 層沒有 " + label + " state「" + stateName + "」");
				return false;
			}
			return true;
		}

		public void EnterParty()
		{
			m_IsInParty = true;
			m_SuppressedAreas.Clear();
			PPInteractableArea[] componentsInChildren = GetComponentsInChildren<PPInteractableArea>(includeInactive: true);
			foreach (PPInteractableArea pPInteractableArea in componentsInChildren)
			{
				m_SuppressedAreas.Add((pPInteractableArea, pPInteractableArea.enabled));
				pPInteractableArea.enabled = false;
			}
			if (m_Outlines.Count == 0)
			{
				m_Outlines.AddRange(GetComponentsInChildren<OutlineController>(includeInactive: true));
			}
			EnterIdle();
		}

		public void ExitParty()
		{
			StopClimaxRoutine();
			LeaveDuoIdleIfNeeded();
			m_IsInParty = false;
			m_IsClickable = false;
			SetHighlight(highlight: false);
			foreach (var (pPInteractableArea, flag) in m_SuppressedAreas)
			{
				if (pPInteractableArea != null)
				{
					pPInteractableArea.enabled = flag;
				}
			}
			m_SuppressedAreas.Clear();
			State = PPPartyCharacterState.Idle;
			SetAnimatorSpeed(1f);
			StopAnimationEventSfx();
			CrossFadeTo(m_IdleStateName);
		}

		public void EnterIdle()
		{
			StopClimaxRoutine();
			LeaveDuoIdleIfNeeded();
			StopAnimationEventSfx();
			State = PPPartyCharacterState.Idle;
			SetAnimatorSpeed(1f);
			CrossFadeTo(m_IdleStateName);
		}

		public void EnterActive(int positionIndex, float animSpeed)
		{
			StopClimaxRoutine();
			LeaveDuoIdleIfNeeded();
			State = PPPartyCharacterState.Active;
			CurrentPositionIndex = Mathf.Clamp(positionIndex, 0, Mathf.Max(0, m_Positions.Count - 1));
			PPPartyPositionSetting currentPosition = CurrentPosition;
			if (currentPosition == null)
			{
				PPLog.Error("[Party] 角色 " + name + " 沒有設定任何體位，無法進入 Active");
				return;
			}
			StopAnimationEventSfx();
			CrossFadeTo(currentPosition.ActiveStateName);
			SetAnimatorSpeed(animSpeed);
		}

		public void EnterBreak()
		{
			StopClimaxRoutine();
			LeaveDuoIdleIfNeeded();
			State = PPPartyCharacterState.Break;
			SetAnimatorSpeed(1f);
			StopAnimationEventSfx();
			CrossFadeTo(m_BreakStateName);
		}

		public void EnterDuoIdle(Vector3 worldPosition)
		{
			if (State == PPPartyCharacterState.Idle && !IsInDuoIdle)
			{
				if (string.IsNullOrEmpty(m_DuoIdleStateName))
				{
					PPLog.Error("[Party] 角色 " + name + " 沒有設定 DuoIdleStateName，無法進入雙人 Idle 彩蛋");
					return;
				}
				IsInDuoIdle = true;
				m_PreDuoIdlePosition = transform.position;
				transform.position = new Vector3(worldPosition.x, worldPosition.y, transform.position.z);
				SetAnimatorSpeed(1f);
				StopAnimationEventSfx();
				CrossFadeTo(m_DuoIdleStateName);
			}
		}

		public void ExitDuoIdle()
		{
			if (IsInDuoIdle)
			{
				LeaveDuoIdleIfNeeded();
				if (State == PPPartyCharacterState.Idle)
				{
					StopAnimationEventSfx();
					CrossFadeTo(m_IdleStateName);
				}
			}
		}

		private void LeaveDuoIdleIfNeeded()
		{
			if (IsInDuoIdle)
			{
				IsInDuoIdle = false;
				transform.position = m_PreDuoIdlePosition;
			}
		}

		public void EnterClimax(Action<float> onDurationKnown, Action onComplete)
		{
			StopClimaxRoutine();
			PPPartyPositionSetting currentPosition = CurrentPosition;
			if (currentPosition == null)
			{
				PPLog.Error("[Party] 角色 " + name + " 沒有設定任何體位，無法進入 Climax");
				onDurationKnown?.Invoke(0f);
				onComplete?.Invoke();
			}
			else
			{
				State = PPPartyCharacterState.Climax;
				SetAnimatorSpeed(1f);
				StopAnimationEventSfx();
				CrossFadeTo(currentPosition.ClimaxStateName);
				m_ClimaxRoutine = StartCoroutine(ClimaxRoutine(currentPosition, onDurationKnown, onComplete));
			}
		}

		private IEnumerator ClimaxRoutine(PPPartyPositionSetting position, Action<float> onDurationKnown, Action onComplete)
		{
			if (position.ClimaxDurationOverride > 0f)
			{
				onDurationKnown?.Invoke(position.ClimaxDurationOverride);
				yield return new WaitForSeconds(position.ClimaxDurationOverride);
			}
			else
			{
				float waited = 0f;
				bool entered = true;
				while (!m_Animator.GetCurrentAnimatorStateInfo(0).IsName(position.ClimaxStateName))
				{
					waited += Time.deltaTime;
					if (waited >= 3f)
					{
						PPLog.Error($"[Party] 角色 {name} 等了 {3f} 秒都沒進入 Climax state「{position.ClimaxStateName}」，請檢查 Animator state 名稱。直接視為播完");
						entered = false;
						break;
					}
					yield return null;
				}
				if (entered)
				{
					AnimatorStateInfo currentAnimatorStateInfo = m_Animator.GetCurrentAnimatorStateInfo(0);
					float obj = currentAnimatorStateInfo.length * (1f - Mathf.Clamp01(currentAnimatorStateInfo.normalizedTime));
					onDurationKnown?.Invoke(obj);
					while (m_Animator.GetCurrentAnimatorStateInfo(0).IsName(position.ClimaxStateName) && m_Animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
					{
						yield return null;
					}
				}
				else
				{
					onDurationKnown?.Invoke(0f);
				}
			}
			m_ClimaxRoutine = null;
			EnterPostClimaxInternal(position);
			onComplete?.Invoke();
		}

		private void EnterPostClimaxInternal(PPPartyPositionSetting position)
		{
			State = PPPartyCharacterState.PostClimax;
			SetAnimatorSpeed(1f);
			if (!m_Animator.GetCurrentAnimatorStateInfo(0).IsName(position.PostClimaxStateName) && (!m_Animator.IsInTransition(0) || !m_Animator.GetNextAnimatorStateInfo(0).IsName(position.PostClimaxStateName)))
			{
				CrossFadeTo(position.PostClimaxStateName);
			}
		}

		public void SetAnimatorSpeed(float speed)
		{
			if (m_Animator != null)
			{
				m_Animator.speed = speed;
			}
		}

		public void SetClickable(bool clickable)
		{
			m_IsClickable = clickable;
			if (!clickable)
			{
				SetHighlight(highlight: false);
			}
		}

		private void StopAnimationEventSfx()
		{
			if (!(m_Animator == null))
			{
				AnimationEventAudioPlayer component = m_Animator.GetComponent<AnimationEventAudioPlayer>();
				if (component != null)
				{
					component.StopLiveSfx();
				}
			}
		}

		private void CrossFadeTo(string stateName)
		{
			if (m_Animator == null)
			{
				PPLog.Error("[Party] 角色 " + name + " 沒有指定 Animator");
			}
			else if (string.IsNullOrEmpty(stateName))
			{
				PPLog.Error("[Party] 角色 " + name + " 的 Animator state 名稱為空");
			}
			else
			{
				m_Animator.CrossFade(stateName, m_CrossFadeDuration, 0, 0f);
			}
		}

		private void StopClimaxRoutine()
		{
			if (m_ClimaxRoutine != null)
			{
				StopCoroutine(m_ClimaxRoutine);
				m_ClimaxRoutine = null;
			}
		}

		private void SetHighlight(bool highlight)
		{
			foreach (OutlineController outline in m_Outlines)
			{
				if (outline != null)
				{
					outline.SetHighlight(highlight);
				}
			}
		}

		private void OnDisable()
		{
			StopClimaxRoutine();
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (CanRespondToPointer)
			{
				OnClicked?.Invoke(this);
			}
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			if (CanRespondToPointer)
			{
				SetHighlight(highlight: true);
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			SetHighlight(highlight: false);
		}
	}
}
