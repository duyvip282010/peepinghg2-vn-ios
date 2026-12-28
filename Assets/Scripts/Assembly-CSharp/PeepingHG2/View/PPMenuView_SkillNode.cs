using System;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPMenuView_SkillNode : MonoBehaviour
	{
		[SerializeField]
		[ParamLabel("技能 id")]
		private PPSkillId m_SkillId;

		[Header("UI")]
		[SerializeField]
		[ParamLabel("切換鈕（選中／停留視覺由 LToggleTransition 管）")]
		private LToggle m_Toggle;

		[SerializeField]
		[ParamLabel("未學習時顯示的層")]
		private GameObject m_UnlearnedRoot;

		[SerializeField]
		[ParamLabel("已學習時顯示的層")]
		private GameObject m_LearnedRoot;

		[Tooltip("（選填）Refresh 時依學習狀態填入設定表的未學習／已學習 icon，prefab 上原本的圖會被蓋掉；兩張都沒拉才維持 prefab 上的圖")]
		[SerializeField]
		[ParamLabel("技能 icon")]
		private Image[] m_IconImages;

		[Tooltip("（選填）key 用技能 id 查 Skill 字表")]
		[SerializeField]
		[ParamLabel("技能名稱")]
		private LocalizeStringEvent[] m_NameStringEvents;

		private IPPMenuView_SkillNodeDelegate m_Delegate;

		private Action<bool> m_SwitchHandler;

		public PPSkillMeta Skill { get; private set; }

		public string SkillId => m_SkillId;

		public LToggle Toggle => m_Toggle;

		public bool IsBound => Skill != null;

		public bool IsSelectable
		{
			get
			{
				if (IsBound && gameObject.activeInHierarchy)
				{
					return m_Toggle != null;
				}
				return false;
			}
		}

		public void Init(IPPMenuView_SkillNodeDelegate d, PPSkillMeta skill)
		{
			m_Delegate = d;
			Skill = skill;
			if (skill == null)
			{
				if (!PPSkillId.IsNullOrEmpty(m_SkillId))
				{
					PPLog.Warning($"[PPMenuView_SkillNode] {name} 綁定的技能 {m_SkillId} 不存在於 skill_tree_meta，已隱藏");
				}
				gameObject.SetActive(value: false);
				return;
			}
			if (m_NameStringEvents != null)
			{
				LocalizeStringEvent[] nameStringEvents = m_NameStringEvents;
				foreach (LocalizeStringEvent localizeStringEvent in nameStringEvents)
				{
					if (localizeStringEvent != null)
					{
						localizeStringEvent.StringReference = PPExtension.GetSkillLocalizedString(skill.SkillId);
					}
				}
			}
			if (!(m_Toggle != null))
			{
				return;
			}
			m_SwitchHandler = (bool isOn) =>
			{
				if (isOn)
				{
					m_Delegate?.OnSkillNodeSelected(this);
				}
			};
			LToggle toggle = m_Toggle;
			toggle.OnSwitch = (Action<bool>)Delegate.Combine(toggle.OnSwitch, m_SwitchHandler);
		}

		private void OnDestroy()
		{
			if (m_Toggle != null && m_SwitchHandler != null)
			{
				LToggle toggle = m_Toggle;
				toggle.OnSwitch = (Action<bool>)Delegate.Remove(toggle.OnSwitch, m_SwitchHandler);
			}
		}

		public void Refresh(PPSkillManager skillManager)
		{
			if (!IsBound)
			{
				return;
			}
			bool flag = skillManager.IsLearned(Skill.SkillId);
			if (m_UnlearnedRoot != null)
			{
				m_UnlearnedRoot.SetActive(!flag);
			}
			if (m_LearnedRoot != null)
			{
				m_LearnedRoot.SetActive(flag);
			}
			Sprite icon = Skill.GetIcon(flag);
			if (m_IconImages == null || !(icon != null))
			{
				return;
			}
			Image[] iconImages = m_IconImages;
			foreach (Image image in iconImages)
			{
				if (image != null)
				{
					image.sprite = icon;
				}
			}
		}
	}
}
