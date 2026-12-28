using System;
using System.Collections.Generic;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using FMOD.Studio;
using FMODUnity;
using LuXuan.DialogueSystem;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.View.TouchGame
{
	public class PPPageView_TouchGame : PPPageViewBase
	{
		[Serializable]
		public struct LevelMapping
		{
			public DialogueActorId ActorId;

			public PPTouchGameLevelData LevelData;
		}

		[Header("Configuration")]
		[SerializeField]
		private List<LevelMapping> m_LevelMappings;

		[SerializeField]
		private PeepingHG2.PPBaseCursorType m_TouchCursorType = PeepingHG2.PPBaseCursorType.Interactable;

		[Header("Interaction")]
		[SerializeField]
		private PPTouchZone m_TouchZone;

		[Header("Character Container")]
		[SerializeField]
		private Transform m_CharacterSpawnRoot;

		[SerializeField]
		private Image m_BackgroundImage;

		[SerializeField]
		private string m_SuccessTriggerName = "OnSuccess";

		[Header("End Game Animators")]
		[SerializeField]
		private string m_ClimaxTriggerName = "Climax";

		[SerializeField]
		private string m_RunawayTriggerName = "Runaway";

		[SerializeField]
		private List<Animator> m_ClimaxAnimators;

		[SerializeField]
		private List<Animator> m_RunawayAnimators;

		[Header("Gauges")]
		[SerializeField]
		private Slider m_OrgasmSlider;

		[SerializeField]
		private Slider m_RunawaySlider;

		[SerializeField]
		private TextMeshProUGUI m_HornyValueText;

		[Header("Result UI")]
		[SerializeField]
		private GameObject m_ResultPanel;

		[SerializeField]
		private LocalizeStringEvent m_ResultTitle;

		[SerializeField]
		private LocalizedString m_LocString_Success;

		[SerializeField]
		private LocalizedString m_LocString_Runway;

		private PPTouchGameLevelData m_LevelData;

		private PPTouchGameCharacter m_CurrentCharacter;

		private PPTouchGameLevelMechanic m_LevelMechanic;

		private int m_ActivePositionIndex;

		private int m_LastUpperPositionIndex = -1;

		private int m_LastLowerPositionIndex = -1;

		private bool m_InitialParamsApplied;

		private bool m_IsTouching;

		private float m_OrgasmProgress;

		private float m_RunawayProgress;

		private bool m_IsGameActive;

		private bool m_IsSettling;

		private DialogueActorId m_ActorId;

		private PPSimpleEvent m_OnComplete;

		private PPTouchGameFaceConfig m_ActiveFaceConfig;

		private string m_CurrentFaceAnimName;

		private EventInstance m_TouchSfx;

		private EventInstance m_TouchHoldSfx;

		private EventInstance m_ClimaxSfx;

		private int m_StartHornyValue;

		public void UpdateView(DialogueActorId actorId, PPSimpleEvent onComplete = null)
		{
			LevelMapping levelMapping = m_LevelMappings.Find((LevelMapping m) => m.ActorId != null && m.ActorId.Id == actorId.Id);
			if (levelMapping.LevelData == null)
			{
				PPLog.Error("[PPPageView_TouchGame]  " + actorId.Id + " 沒有對應的毛手毛腳關卡設定資料");
				onComplete?.Invoke();
				OnCancel();
				return;
			}
			m_ActorId = actorId;
			m_LevelData = levelMapping.LevelData;
			m_IsGameActive = true;
			m_InitialParamsApplied = false;
			m_OrgasmProgress = 0f;
			m_RunawayProgress = 0f;
			m_ResultPanel.SetActive(value: false);
			m_OnComplete = onComplete;
			m_TouchZone.OnTouchDown += HandleTouchDown;
			m_TouchZone.OnTouchUp += HandleTouchUp;
			m_TouchZone.OnMouseEnter += HandleMouseEnter;
			m_TouchZone.OnMouseExit += HandleMouseExit;
			SpawnCharacter();
			UpdateGauges();
			UpdateHornyDisplay();
			InitializeDefaultPositions();
			UpdatePositionMasks();
			int num = (m_StartHornyValue = Singleton<PPMainApplication>.Instance.GameManager.GetHornyValue(actorId.Id));
			m_ActiveFaceConfig = default;
			if (m_LevelData.FaceConfigs != null)
			{
				PPTouchGameFaceConfig[] faceConfigs = m_LevelData.FaceConfigs;
				for (int num2 = 0; num2 < faceConfigs.Length; num2++)
				{
					PPTouchGameFaceConfig activeFaceConfig = faceConfigs[num2];
					if (num >= activeFaceConfig.RequiredHornyValue)
					{
						m_ActiveFaceConfig = activeFaceConfig;
					}
				}
			}
			m_CurrentFaceAnimName = null;
			UpdateFaceAnimation();
		}

		private void SpawnCharacter()
		{
			if (m_CurrentCharacter != null)
			{
				UnityEngine.Object.Destroy(m_CurrentCharacter.gameObject);
				m_CurrentCharacter = null;
				m_LevelMechanic = null;
			}
			if (m_LevelData.CharacterPrefab == null)
			{
				PPLog.Error("[PPPageView_TouchGame] " + m_ActorId.Id + " 沒有設定 CharacterPrefab");
				return;
			}
			m_CurrentCharacter = UnityEngine.Object.Instantiate(m_LevelData.CharacterPrefab, m_CharacterSpawnRoot);
			if (m_BackgroundImage != null && m_CurrentCharacter.BackgroundImage != null)
			{
				m_BackgroundImage.sprite = m_CurrentCharacter.BackgroundImage;
			}
			m_CurrentCharacter.ConfigureArm(m_LevelData.ArmConfig);
			int hornyValue = Singleton<PPMainApplication>.Instance.GameManager.GetHornyValue(m_ActorId.Id);
			m_CurrentCharacter.SetupPositionButtons(m_LevelData.Positions, hornyValue, SelectPosition);
			m_LevelMechanic = m_CurrentCharacter.GetComponent<PPTouchGameLevelMechanic>();
			m_LevelMechanic?.OnGameStart((m_TouchZone != null) ? (m_TouchZone.transform as RectTransform) : null);
		}

		private void InitializeDefaultPositions()
		{
			if (m_CurrentCharacter == null)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			int num = -1;
			int num2 = -1;
			for (int i = 0; i < m_LevelData.Positions.Length; i++)
			{
				PPTouchGamePositionSettings pPTouchGamePositionSettings = m_LevelData.Positions[i];
				if (pPTouchGamePositionSettings.TargetPart == PPTouchGameBodyPart.Upper)
				{
					if (num < 0)
					{
						num = i;
					}
					if (!flag)
					{
						PlayIfNamed(m_CurrentCharacter.UpperBodyAnimator, pPTouchGamePositionSettings.IdleAnimationName);
						PlayIfNamed(m_CurrentCharacter.UpperCamAnimator, pPTouchGamePositionSettings.IdleAnimationName);
						flag = true;
					}
				}
				else if (pPTouchGamePositionSettings.TargetPart == PPTouchGameBodyPart.Lower)
				{
					if (num2 < 0)
					{
						num2 = i;
					}
					if (!flag2)
					{
						PlayIfNamed(m_CurrentCharacter.LowerBodyAnimator, pPTouchGamePositionSettings.IdleAnimationName);
						PlayIfNamed(m_CurrentCharacter.LowerCamAnimator, pPTouchGamePositionSettings.IdleAnimationName);
						flag2 = true;
					}
				}
			}
			if (m_LevelData.Positions.Length != 0)
			{
				m_ActivePositionIndex = 0;
			}
			m_LastUpperPositionIndex = num;
			m_LastLowerPositionIndex = num2;
			m_CurrentCharacter.SetArmTouched(touched: false);
		}

		private static void PlayIfNamed(Animator animator, string stateName)
		{
			if (animator != null && !string.IsNullOrEmpty(stateName))
			{
				animator.Play(stateName);
			}
		}

		private static void CrossFadeIfNamed(Animator animator, string stateName)
		{
			if (animator != null && !string.IsNullOrEmpty(stateName))
			{
				animator.CrossFade(stateName, 0.1f);
			}
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			StopTouchSfx();
			StopInstance(ref m_ClimaxSfx, FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
			if (m_TouchZone != null)
			{
				m_TouchZone.OnTouchDown -= HandleTouchDown;
				m_TouchZone.OnTouchUp -= HandleTouchUp;
				m_TouchZone.OnMouseEnter -= HandleMouseEnter;
				m_TouchZone.OnMouseExit -= HandleMouseExit;
			}
			Cursor.visible = true;
		}

		private void HandleTouchDown()
		{
			if (m_IsGameActive && m_ActivePositionIndex >= 0)
			{
				m_LevelMechanic?.OnTouchDown(m_ActivePositionIndex);
				if (m_LevelMechanic == null || !m_LevelMechanic.BlocksNormalInput)
				{
					StartTouching();
				}
			}
		}

		private void HandleTouchUp()
		{
			if (m_IsGameActive && m_ActivePositionIndex >= 0)
			{
				m_LevelMechanic?.OnTouchUp(m_ActivePositionIndex);
				if (m_LevelMechanic == null || !m_LevelMechanic.BlocksNormalInput)
				{
					StopTouching();
				}
			}
		}

		private void StartTouching()
		{
			if (m_IsTouching || m_CurrentCharacter == null)
			{
				return;
			}
			m_IsTouching = true;
			PPTouchGamePositionSettings pPTouchGamePositionSettings = m_LevelData.Positions[m_ActivePositionIndex];
			bool flag = pPTouchGamePositionSettings.TargetPart == PPTouchGameBodyPart.Upper;
			Animator animator = (flag ? m_CurrentCharacter.UpperBodyAnimator : m_CurrentCharacter.LowerBodyAnimator);
			Animator animator2 = (flag ? m_CurrentCharacter.UpperCamAnimator : m_CurrentCharacter.LowerCamAnimator);
			CrossFadeIfNamed(animator, pPTouchGamePositionSettings.TouchedAnimationName);
			CrossFadeIfNamed(animator2, pPTouchGamePositionSettings.TouchedAnimationName);
			m_CurrentCharacter.SetArmTouched(touched: true);
			m_CurrentCharacter.SetTouchParam(touching: true);
			if (pPTouchGamePositionSettings.OverrideFaceAnimation && !string.IsNullOrEmpty(pPTouchGamePositionSettings.FaceTouchBoolParam))
			{
				if (m_CurrentCharacter.FaceAnimator != null)
				{
					m_CurrentCharacter.FaceAnimator.SetBool(pPTouchGamePositionSettings.FaceTouchBoolParam, value: true);
				}
				if (m_CurrentCharacter.FaceCamAnimator != null)
				{
					m_CurrentCharacter.FaceCamAnimator.SetBool(pPTouchGamePositionSettings.FaceTouchBoolParam, value: true);
				}
			}
			StartTouchSfx(pPTouchGamePositionSettings.TouchLoopSfx);
			Cursor.visible = false;
		}

		private void StopTouching()
		{
			if (!m_IsTouching || m_CurrentCharacter == null)
			{
				return;
			}
			m_IsTouching = false;
			StopTouchSfx();
			if (m_ActivePositionIndex >= 0)
			{
				PPTouchGamePositionSettings pPTouchGamePositionSettings = m_LevelData.Positions[m_ActivePositionIndex];
				bool flag = pPTouchGamePositionSettings.TargetPart == PPTouchGameBodyPart.Upper;
				Animator animator = (flag ? m_CurrentCharacter.UpperBodyAnimator : m_CurrentCharacter.LowerBodyAnimator);
				Animator animator2 = (flag ? m_CurrentCharacter.UpperCamAnimator : m_CurrentCharacter.LowerCamAnimator);
				CrossFadeIfNamed(animator, pPTouchGamePositionSettings.IdleAnimationName);
				CrossFadeIfNamed(animator2, pPTouchGamePositionSettings.IdleAnimationName);
				m_CurrentCharacter.SetArmTouched(touched: false);
				m_CurrentCharacter.SetTouchParam(touching: false);
				if (pPTouchGamePositionSettings.OverrideFaceAnimation && !string.IsNullOrEmpty(pPTouchGamePositionSettings.FaceTouchBoolParam))
				{
					if (m_CurrentCharacter.FaceAnimator != null)
					{
						m_CurrentCharacter.FaceAnimator.SetBool(pPTouchGamePositionSettings.FaceTouchBoolParam, value: false);
					}
					if (m_CurrentCharacter.FaceCamAnimator != null)
					{
						m_CurrentCharacter.FaceCamAnimator.SetBool(pPTouchGamePositionSettings.FaceTouchBoolParam, value: false);
					}
				}
			}
			Cursor.visible = true;
		}

		private void HandleMouseEnter()
		{
			if (m_IsGameActive)
			{
				Singleton<PPCursor>.Instance.SetCursor(m_TouchCursorType);
			}
		}

		private void HandleMouseExit()
		{
			if (m_IsTouching)
			{
				StopTouching();
			}
			if (Singleton<PPCursor>.Instance != null)
			{
				Singleton<PPCursor>.Instance.SetCursor(PeepingHG2.PPBaseCursorType.Normal);
			}
		}

		private void SelectPosition(int index)
		{
			if (index >= 0 && index < m_LevelData.Positions.Length && !(m_CurrentCharacter == null) && (!(m_LevelMechanic != null) || !m_LevelMechanic.BlocksNormalInput))
			{
				m_ActivePositionIndex = index;
				m_IsTouching = false;
				StopTouchSfx();
				PPTouchGamePositionSettings pPTouchGamePositionSettings = m_LevelData.Positions[m_ActivePositionIndex];
				bool flag = pPTouchGamePositionSettings.TargetPart == PPTouchGameBodyPart.Upper;
				Animator animator = (flag ? m_CurrentCharacter.UpperBodyAnimator : m_CurrentCharacter.LowerBodyAnimator);
				Animator animator2 = (flag ? m_CurrentCharacter.UpperCamAnimator : m_CurrentCharacter.LowerCamAnimator);
				CrossFadeIfNamed(animator, pPTouchGamePositionSettings.IdleAnimationName);
				CrossFadeIfNamed(animator2, pPTouchGamePositionSettings.IdleAnimationName);
				if (flag)
				{
					m_LastUpperPositionIndex = m_ActivePositionIndex;
				}
				else
				{
					m_LastLowerPositionIndex = m_ActivePositionIndex;
				}
				m_CurrentCharacter.SetPositionParams(m_ActivePositionIndex, m_LastUpperPositionIndex, m_LastLowerPositionIndex);
				UpdatePositionMasks();
			}
		}

		private void UpdatePositionMasks()
		{
			m_CurrentCharacter?.SetSelectedPosition(m_ActivePositionIndex);
		}

		private void Update()
		{
			if (!m_IsGameActive)
			{
				return;
			}
			if (!m_InitialParamsApplied)
			{
				m_InitialParamsApplied = true;
				ApplyInitialAnimatorParams();
			}
			float deltaTime = Time.deltaTime;
			m_LevelMechanic?.OnGameUpdate(deltaTime);
			int num;
			if (m_LevelMechanic != null)
			{
				num = (m_LevelMechanic.BlocksNormalInput ? 1 : 0);
				if (num != 0 && m_IsTouching)
				{
					StopTouching();
				}
			}
			else
			{
				num = 0;
			}
			if (num == 0 && m_IsTouching && m_ActivePositionIndex >= 0)
			{
				PPTouchGamePositionSettings pPTouchGamePositionSettings = m_LevelData.Positions[m_ActivePositionIndex];
				m_OrgasmProgress += pPTouchGamePositionSettings.OrgasmGrowthRate * deltaTime;
				m_RunawayProgress += pPTouchGamePositionSettings.RunawayGrowthRate * deltaTime;
				KeepTouchSfxLooping();
			}
			else if (!m_IsTouching)
			{
				float currentRunawayDropRate = GetCurrentRunawayDropRate();
				m_RunawayProgress -= currentRunawayDropRate * deltaTime;
			}
			m_OrgasmProgress = Mathf.Clamp(m_OrgasmProgress, 0f, 100f);
			m_RunawayProgress = Mathf.Clamp(m_RunawayProgress, 0f, 100f);
			if (num == 0)
			{
				UpdateFaceAnimation();
			}
			UpdateGauges();
			CheckGameEnd();
		}

		private void ApplyInitialAnimatorParams()
		{
			if (!(m_CurrentCharacter == null))
			{
				int hornyValue = Singleton<PPMainApplication>.Instance.GameManager.GetHornyValue(m_ActorId.Id);
				m_CurrentCharacter.SetHornyLevel(hornyValue);
				m_CurrentCharacter.SetTouchParam(touching: false);
				m_CurrentCharacter.SetPositionParams(m_ActivePositionIndex, m_LastUpperPositionIndex, m_LastLowerPositionIndex);
			}
		}

		private float GetCurrentRunawayDropRate()
		{
			int hornyValue = Singleton<PPMainApplication>.Instance.GameManager.GetHornyValue(m_ActorId.Id);
			float result = 0f;
			RunawayDropRateConfig[] dropRateConfigs = m_LevelData.DropRateConfigs;
			for (int i = 0; i < dropRateConfigs.Length; i++)
			{
				RunawayDropRateConfig runawayDropRateConfig = dropRateConfigs[i];
				if (hornyValue >= runawayDropRateConfig.HornyValueThreshold)
				{
					result = runawayDropRateConfig.DropRate;
				}
			}
			return result;
		}

		private void UpdateGauges()
		{
			if (m_OrgasmSlider != null)
			{
				m_OrgasmSlider.value = m_OrgasmProgress / 100f;
			}
			if (m_RunawaySlider != null)
			{
				m_RunawaySlider.value = m_RunawayProgress / 100f;
			}
		}

		private void UpdateHornyDisplay()
		{
			if (m_HornyValueText != null && m_ActorId != null)
			{
				int hornyValue = Singleton<PPMainApplication>.Instance.GameManager.GetHornyValue(m_ActorId.Id);
				m_HornyValueText.text = hornyValue.ToString();
			}
		}

		private void UpdateFaceAnimation()
		{
			if (m_CurrentCharacter == null || m_ActiveFaceConfig.FaceAnimations == null || m_ActiveFaceConfig.FaceAnimations.Length == 0)
			{
				return;
			}
			string text = "";
			float num = -1f;
			PPTouchGameFaceAnimationEntry[] faceAnimations = m_ActiveFaceConfig.FaceAnimations;
			for (int i = 0; i < faceAnimations.Length; i++)
			{
				PPTouchGameFaceAnimationEntry pPTouchGameFaceAnimationEntry = faceAnimations[i];
				if (m_OrgasmProgress >= pPTouchGameFaceAnimationEntry.OrgasmThreshold && pPTouchGameFaceAnimationEntry.OrgasmThreshold > num)
				{
					text = pPTouchGameFaceAnimationEntry.AnimationName;
					num = pPTouchGameFaceAnimationEntry.OrgasmThreshold;
				}
			}
			if (!string.IsNullOrEmpty(text) && !(text == m_CurrentFaceAnimName))
			{
				m_CurrentFaceAnimName = text;
				if (m_CurrentCharacter.FaceAnimator != null)
				{
					m_CurrentCharacter.FaceAnimator.Play(text);
				}
				if (m_CurrentCharacter.FaceCamAnimator != null)
				{
					m_CurrentCharacter.FaceCamAnimator.Play(text);
				}
			}
		}

		private void CheckGameEnd()
		{
			if (m_OrgasmProgress >= 100f)
			{
				EndGame(success: true).Forget();
			}
			else if (m_RunawayProgress >= 100f)
			{
				EndGame(success: false).Forget();
			}
		}

		private async UniTaskVoid EndGame(bool success)
		{
			m_IsGameActive = false;
			m_IsSettling = true;
			m_IsTouching = false;
			StopTouchSfx();
			Cursor.visible = true;
			m_LevelMechanic?.OnGameEnd(success);
			if (Singleton<PPCursor>.Instance != null)
			{
				Singleton<PPCursor>.Instance.SetCursor(PeepingHG2.PPBaseCursorType.Normal);
			}
			m_ResultPanel.SetActive(value: true);
			if (success && m_CurrentCharacter != null)
			{
				int num = m_LevelData.SuccessHornyReward;
				if (m_LevelData.TargetHornyValue > 0)
				{
					int hornyValue = Singleton<PPMainApplication>.Instance.GameManager.GetHornyValue(m_ActorId.Id);
					num = Mathf.Min(num, m_LevelData.TargetHornyValue - hornyValue);
				}
				if (num != 0)
				{
					Singleton<PPMainApplication>.Instance.GameManager.AddHornyValue(m_ActorId.Id, num);
				}
				m_ResultTitle.StringReference = m_LocString_Success;
				UpdateHornyDisplay();
				StopInstance(ref m_ClimaxSfx, FMOD.Studio.STOP_MODE.IMMEDIATE);
				m_ClimaxSfx = StartInstance(PPTouchGameHornySfxEntry.Pick(m_LevelData.ClimaxSfxTiers, m_StartHornyValue));
				if (m_LevelData.StopAmbienceOnClimax)
				{
					PPFmodOneShotOnEnable component = m_CurrentCharacter.GetComponent<PPFmodOneShotOnEnable>();
					if (component != null)
					{
						component.enabled = false;
					}
				}
				PPTouchGamePositionSettings pPTouchGamePositionSettings = ((m_ActivePositionIndex >= 0 && m_ActivePositionIndex < m_LevelData.Positions.Length) ? m_LevelData.Positions[m_ActivePositionIndex] : default(PPTouchGamePositionSettings));
				if (m_CurrentCharacter.UpperBodyAnimator != null)
				{
					m_CurrentCharacter.UpperBodyAnimator.SetTrigger(m_SuccessTriggerName);
				}
				if (m_CurrentCharacter.UpperCamAnimator != null)
				{
					if (pPTouchGamePositionSettings.OverrideClimaxCamAnimation && !string.IsNullOrEmpty(pPTouchGamePositionSettings.ClimaxCamAnimationName))
					{
						m_CurrentCharacter.UpperCamAnimator.Play(pPTouchGamePositionSettings.ClimaxCamAnimationName);
					}
					else
					{
						m_CurrentCharacter.UpperCamAnimator.SetTrigger(m_SuccessTriggerName);
					}
				}
				if (m_CurrentCharacter.LowerBodyAnimator != null)
				{
					m_CurrentCharacter.LowerBodyAnimator.SetTrigger(m_SuccessTriggerName);
				}
				if (m_CurrentCharacter.LowerCamAnimator != null)
				{
					m_CurrentCharacter.LowerCamAnimator.SetTrigger(m_SuccessTriggerName);
				}
				if (m_CurrentCharacter.FaceAnimator != null)
				{
					m_CurrentCharacter.FaceAnimator.SetTrigger(m_SuccessTriggerName);
				}
				if (m_CurrentCharacter.FaceCamAnimator != null)
				{
					m_CurrentCharacter.FaceCamAnimator.SetTrigger(m_SuccessTriggerName);
				}
				foreach (Animator vfxAnimator in m_CurrentCharacter.VfxAnimators)
				{
					if (vfxAnimator != null)
					{
						vfxAnimator.SetTrigger(m_SuccessTriggerName);
					}
				}
				foreach (Animator climaxAnimator in m_ClimaxAnimators)
				{
					if (climaxAnimator != null)
					{
						climaxAnimator.SetTrigger(m_ClimaxTriggerName);
					}
				}
				int hornyValue2 = Singleton<PPMainApplication>.Instance.GameManager.GetHornyValue(m_ActorId.Id);
				m_CurrentCharacter.PlayArmSuccess(hornyValue2, m_SuccessTriggerName);
				if (hornyValue2 >= m_LevelData.TargetHornyValue && !string.IsNullOrEmpty(m_LevelData.fullHornyConditionID))
				{
					Singleton<PPMainApplication>.Instance.StoryManager.AddCompletedConditionId(m_LevelData.fullHornyConditionID);
				}
			}
			else
			{
				m_ResultTitle.StringReference = m_LocString_Runway;
				foreach (Animator runawayAnimator in m_RunawayAnimators)
				{
					if (runawayAnimator != null)
					{
						runawayAnimator.SetTrigger(m_RunawayTriggerName);
					}
				}
			}
			await UniTask.Delay((int)(m_LevelData.PostGameDelay * 1000f));
			if (!(this == null))
			{
				Singleton<PPMainApplication>.Instance.GameTimeManager.AdvanceTime();
				m_OnComplete?.Invoke();
				m_IsSettling = false;
				base.OnCancel();
			}
		}

		private void StartTouchSfx(EventReference positionRef)
		{
			StopTouchSfx();
			m_TouchSfx = StartInstance(positionRef);
			if (m_LevelData != null)
			{
				m_TouchHoldSfx = StartInstance(PPTouchGameHornySfxEntry.Pick(m_LevelData.TouchHoldLoopSfxTiers, m_StartHornyValue));
			}
		}

		private void KeepTouchSfxLooping()
		{
			RestartIfStopped(m_TouchSfx);
			RestartIfStopped(m_TouchHoldSfx);
		}

		private void StopTouchSfx()
		{
			StopInstance(ref m_TouchSfx, FMOD.Studio.STOP_MODE.IMMEDIATE);
			StopInstance(ref m_TouchHoldSfx, FMOD.Studio.STOP_MODE.IMMEDIATE);
		}

		private static EventInstance StartInstance(EventReference eventRef)
		{
			if (eventRef.IsNull)
			{
				return default;
			}
			PPAudioManager pPAudioManager = ((Singleton<PPMainApplication>.Instance != null) ? Singleton<PPMainApplication>.Instance.AudioManager : null);
			if (pPAudioManager == null)
			{
				return default;
			}
			EventInstance result = pPAudioManager.CreateAudio(eventRef);
			if (result.isValid())
			{
				result.start();
			}
			return result;
		}

		private static void RestartIfStopped(EventInstance instance)
		{
			if (instance.isValid())
			{
				instance.getPlaybackState(out var state);
				if (state == PLAYBACK_STATE.STOPPED)
				{
					instance.start();
				}
			}
		}

		private static void StopInstance(ref EventInstance instance, FMOD.Studio.STOP_MODE mode)
		{
			if (instance.isValid())
			{
				instance.stop(mode);
				instance.release();
				instance.clearHandle();
			}
		}

		public override void OnCancel()
		{
			if (!m_IsSettling)
			{
				base.OnCancel();
			}
		}
	}
}
