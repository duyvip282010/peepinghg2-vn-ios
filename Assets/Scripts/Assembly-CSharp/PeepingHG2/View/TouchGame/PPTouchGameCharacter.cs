using System;
using System.Collections.Generic;
using LuXuan.UI;
using UnityEngine;

namespace PeepingHG2.View.TouchGame
{
	public class PPTouchGameCharacter : MonoBehaviour
	{
		[Header("Animators")]
		public Animator UpperBodyAnimator;

		public Animator UpperCamAnimator;

		public Animator LowerBodyAnimator;

		public Animator LowerCamAnimator;

		public Animator FaceAnimator;

		public Animator FaceCamAnimator;

		[Header("Arm (選填，特定角色才有：按住 LMB 時反應)")]
		[Tooltip("手臂 Animator，留空表示此角色沒有手臂演出。狀態名稱等設定改放在 LevelData.ArmConfig。")]
		public Animator ArmAnimator;

		private PPTouchGameArmConfig m_ArmConfig;

		[Header("參數驅動 (選填，特定角色才用；留空 = 走預設的動畫名驅動)")]
		[Tooltip("按住 LMB = true、放開 = false 的 Bool 參數名。會推給所有擁有此參數的 Animator（如 Face / Arm）。")]
		[SerializeField]
		private string m_TouchBoolParam;

		[Tooltip("淫亂度分級的 Int 參數名：低於門檻 = 0(shy)、達到門檻 = 1(horny)。開場設定一次。")]
		[SerializeField]
		private string m_HornyLevelParam;

		[Tooltip("shy / horny 的分界淫亂度（>= 此值為 horny）。")]
		[SerializeField]
		private int m_HornyLevelThreshold;

		[Tooltip("當前觸摸體位 index 的 Int 參數名。")]
		[SerializeField]
		private string m_PositionParam;

		[Tooltip("Upper 目前體位 index 的 Int 參數名（給手臂判斷 A/B 用）。")]
		[SerializeField]
		private string m_UpperPositionParam;

		[Tooltip("Lower 目前體位 index 的 Int 參數名（給手臂判斷 A/B 用）。")]
		[SerializeField]
		private string m_LowerPositionParam;

		[Header("VFX")]
		public List<Animator> VfxAnimators;

		[Header("Background")]
		public Sprite BackgroundImage;

		[Header("Position Buttons")]
		[SerializeField]
		private PPTouchGamePositionButton[] m_PositionButtons;

		[SerializeField]
		private LToggleGroup m_PositionToggleGroup;

		public void SetupPositionButtons(PPTouchGamePositionSettings[] positions, int currentHorny, Action<int> onPositionSelected)
		{
			m_PositionToggleGroup.ClearToggles();
			for (int i = 0; i < m_PositionButtons.Length; i++)
			{
				bool flag = i < positions.Length;
				m_PositionButtons[i].gameObject.SetActive(flag);
				if (flag)
				{
					PPTouchGamePositionSettings pPTouchGamePositionSettings = positions[i];
					int index = i;
					m_PositionButtons[i].Setup(pPTouchGamePositionSettings.Icon, currentHorny >= pPTouchGamePositionSettings.RequiredHornyValue, () =>
					{
						onPositionSelected(index);
					});
					m_PositionToggleGroup.AddToggle(m_PositionButtons[i].Toggle);
				}
			}
			if (positions.Length != 0)
			{
				m_PositionToggleGroup.SwitchToToggle(0, ignoreSameToggle: false, notifyEvent: false, playAudio: false, instantTransition: true);
			}
		}

		public void SetSelectedPosition(int index)
		{
			m_PositionToggleGroup.SwitchToToggle(index, ignoreSameToggle: true, notifyEvent: false, playAudio: false);
		}

		public void ConfigureArm(PPTouchGameArmConfig config)
		{
			m_ArmConfig = config;
		}

		public void SetArmTouched(bool touched)
		{
			if (!(ArmAnimator == null))
			{
				string text = (touched ? m_ArmConfig.TouchedStateName : m_ArmConfig.IdleStateName);
				if (!string.IsNullOrEmpty(text))
				{
					ArmAnimator.CrossFade(text, 0.1f);
				}
			}
		}

		public void PlayArmSuccess(int currentHorny, string successTrigger = null)
		{
			if (ArmAnimator == null)
			{
				return;
			}
			if (HasParameter(ArmAnimator, successTrigger))
			{
				ArmAnimator.SetTrigger(successTrigger);
			}
			else
			{
				if (m_ArmConfig.SuccessAnimations == null)
				{
					return;
				}
				string text = null;
				int num = int.MinValue;
				PPTouchGameArmSuccessEntry[] successAnimations = m_ArmConfig.SuccessAnimations;
				for (int i = 0; i < successAnimations.Length; i++)
				{
					PPTouchGameArmSuccessEntry pPTouchGameArmSuccessEntry = successAnimations[i];
					if (currentHorny >= pPTouchGameArmSuccessEntry.RequiredHornyValue && pPTouchGameArmSuccessEntry.RequiredHornyValue > num)
					{
						num = pPTouchGameArmSuccessEntry.RequiredHornyValue;
						text = pPTouchGameArmSuccessEntry.AnimationStateName;
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					ArmAnimator.CrossFade(text, 0.1f);
				}
			}
		}

		public void SetHornyLevel(int currentHorny)
		{
			if (!string.IsNullOrEmpty(m_HornyLevelParam))
			{
				int value = ((currentHorny >= m_HornyLevelThreshold) ? 1 : 0);
				LogSetInt("UpperBodyAnimator", UpperBodyAnimator, m_HornyLevelParam, value);
				LogSetInt("UpperCamAnimator", UpperCamAnimator, m_HornyLevelParam, value);
				LogSetInt("LowerBodyAnimator", LowerBodyAnimator, m_HornyLevelParam, value);
				LogSetInt("LowerCamAnimator", LowerCamAnimator, m_HornyLevelParam, value);
				LogSetInt("FaceAnimator", FaceAnimator, m_HornyLevelParam, value);
				LogSetInt("FaceCamAnimator", FaceCamAnimator, m_HornyLevelParam, value);
				LogSetInt("ArmAnimator", ArmAnimator, m_HornyLevelParam, value);
			}
		}

		private static void LogSetInt(string label, Animator anim, string param, int value)
		{
			if (anim == null)
			{
				return;
			}
			if (anim.runtimeAnimatorController != null)
			{
				_ = anim.runtimeAnimatorController.name;
			}
			AnimatorControllerParameterType? parameterType = GetParameterType(anim, param);
			if (parameterType.HasValue)
			{
				if (parameterType != AnimatorControllerParameterType.Int)
				{
					PPLog.Warning($"[TouchGame][HornyLevel] {label} 的參數 '{param}' 型別是 {parameterType}，不是 Int！SetInteger 不會生效");
				}
				else
				{
					anim.SetInteger(param, value);
				}
			}
		}

		private static AnimatorControllerParameterType? GetParameterType(Animator anim, string param)
		{
			if (anim == null || string.IsNullOrEmpty(param))
			{
				return null;
			}
			AnimatorControllerParameter[] parameters = anim.parameters;
			for (int i = 0; i < parameters.Length; i++)
			{
				if (parameters[i].name == param)
				{
					return parameters[i].type;
				}
			}
			return null;
		}

		public void SetTouchParam(bool touching)
		{
			PushBool(m_TouchBoolParam, touching);
		}

		public void SetPositionParams(int activePositionIndex, int upperPositionIndex, int lowerPositionIndex)
		{
			PushInt(m_PositionParam, activePositionIndex);
			PushInt(m_UpperPositionParam, upperPositionIndex);
			PushInt(m_LowerPositionParam, lowerPositionIndex);
		}

		private void PushBool(string param, bool value)
		{
			if (!string.IsNullOrEmpty(param))
			{
				SetBoolIfExists(UpperBodyAnimator, param, value);
				SetBoolIfExists(UpperCamAnimator, param, value);
				SetBoolIfExists(LowerBodyAnimator, param, value);
				SetBoolIfExists(LowerCamAnimator, param, value);
				SetBoolIfExists(FaceAnimator, param, value);
				SetBoolIfExists(FaceCamAnimator, param, value);
				SetBoolIfExists(ArmAnimator, param, value);
			}
		}

		private void PushInt(string param, int value)
		{
			if (!string.IsNullOrEmpty(param))
			{
				SetIntIfExists(UpperBodyAnimator, param, value);
				SetIntIfExists(UpperCamAnimator, param, value);
				SetIntIfExists(LowerBodyAnimator, param, value);
				SetIntIfExists(LowerCamAnimator, param, value);
				SetIntIfExists(FaceAnimator, param, value);
				SetIntIfExists(FaceCamAnimator, param, value);
				SetIntIfExists(ArmAnimator, param, value);
			}
		}

		private static void SetBoolIfExists(Animator anim, string param, bool value)
		{
			if (HasParameter(anim, param))
			{
				anim.SetBool(param, value);
			}
		}

		private static void SetIntIfExists(Animator anim, string param, int value)
		{
			if (HasParameter(anim, param))
			{
				anim.SetInteger(param, value);
			}
		}

		private static bool HasParameter(Animator anim, string param)
		{
			if (anim == null || string.IsNullOrEmpty(param))
			{
				return false;
			}
			AnimatorControllerParameter[] parameters = anim.parameters;
			for (int i = 0; i < parameters.Length; i++)
			{
				if (parameters[i].name == param)
				{
					return true;
				}
			}
			return false;
		}
	}
}
