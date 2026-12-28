using System;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPMenuView_SkillTreeSelected : MonoBehaviour
	{
		[Header("UI")]
		[SerializeField]
		[ParamLabel("放大圖")]
		private Image m_IconImage;

		[SerializeField]
		[ParamLabel("技能名稱")]
		private LocalizeStringEvent m_NameStringEvent;

		[SerializeField]
		[ParamLabel("價格文字")]
		private TextMeshProUGUI m_PriceText;

		[SerializeField]
		[ParamLabel("說明")]
		private LocalizeStringEvent m_DescStringEvent;

		[SerializeField]
		[ParamLabel("學習鈕（反灰／按下視覺由 UITransition 管）")]
		private LButton m_LearnButton;

		[SerializeField]
		[ParamLabel("學習鈕文字（學習／已學習）")]
		private LocalizeStringEvent m_LearnButtonStringEvent;

		[Tooltip("（選填）劇情需求未達成（顯示 require_text_key）或只差前置技能（顯示 skill_require_prerequisite）時顯示")]
		[SerializeField]
		[ParamLabel("需求文字物件")]
		private GameObject m_RequireObj;

		[Tooltip("（選填）key 取設定表的 require_text_key；技能沒設 key 時維持 prefab 上的字")]
		[SerializeField]
		[ParamLabel("需求文字")]
		private LocalizeStringEvent m_RequireStringEvent;

		private PPSkillMeta m_Skill;

		private Action m_OnLearnClick;

		private LocalizedString m_DefaultRequireString;

		public void Init(Action onLearnClick)
		{
			m_OnLearnClick = onLearnClick;
			if (m_RequireStringEvent != null)
			{
				m_DefaultRequireString = m_RequireStringEvent.StringReference;
			}
			if (m_LearnButton != null)
			{
				m_LearnButton.OnClick += HandleLearnClick;
			}
		}

		private void OnDestroy()
		{
			if (m_LearnButton != null)
			{
				m_LearnButton.OnClick -= HandleLearnClick;
			}
		}

		private void HandleLearnClick()
		{
			m_OnLearnClick?.Invoke();
		}

		public void UpdateView(PPSkillMeta skill, PPSkillManager skillManager)
		{
			m_Skill = skill;
			if (skill == null)
			{
				gameObject.SetActive(value: false);
				return;
			}
			gameObject.SetActive(value: true);
			if (m_NameStringEvent != null)
			{
				m_NameStringEvent.StringReference = PPExtension.GetSkillLocalizedString(skill.SkillId);
			}
			if (m_DescStringEvent != null && !string.IsNullOrEmpty(skill.DescKey))
			{
				m_DescStringEvent.StringReference = PPExtension.GetSkillLocalizedString(skill.DescKey);
			}
			if (m_PriceText != null)
			{
				m_PriceText.text = $"${skill.Price}";
			}
			Refresh(skillManager);
		}

		public void Refresh(PPSkillManager skillManager)
		{
			if (m_Skill == null)
			{
				return;
			}
			PPSkillLearnBlockReason learnBlockReason = skillManager.GetLearnBlockReason(m_Skill.SkillId);
			bool flag = learnBlockReason == PPSkillLearnBlockReason.AlreadyLearned;
			Sprite icon = m_Skill.GetIcon(flag);
			if (m_IconImage != null && icon != null)
			{
				m_IconImage.sprite = icon;
			}
			if (m_LearnButtonStringEvent != null)
			{
				m_LearnButtonStringEvent.StringReference = PPExtension.GetSkillLocalizedString(flag ? "skill_learned" : "skill_learn");
			}
			if (m_LearnButton != null)
			{
				m_LearnButton.interactable = learnBlockReason == PPSkillLearnBlockReason.None || learnBlockReason == PPSkillLearnBlockReason.NotEnoughGold;
			}
			bool flag2 = !flag && !skillManager.IsRequireConditionMet(m_Skill.SkillId);
			bool flag3 = !flag && !flag2 && !skillManager.IsPrerequisiteMet(m_Skill.SkillId);
			if (m_RequireObj != null)
			{
				m_RequireObj.SetActive(flag2 | flag3);
			}
			if (m_RequireStringEvent != null)
			{
				if (flag3)
				{
					m_RequireStringEvent.StringReference = PPExtension.GetSkillLocalizedString("skill_require_prerequisite");
				}
				else if (!string.IsNullOrEmpty(m_Skill.RequireTextKey))
				{
					m_RequireStringEvent.StringReference = PPExtension.GetSkillLocalizedString(m_Skill.RequireTextKey);
				}
				else if (m_DefaultRequireString != null)
				{
					m_RequireStringEvent.StringReference = m_DefaultRequireString;
				}
			}
		}
	}
}
