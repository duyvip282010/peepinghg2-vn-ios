using System;
using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;

namespace PeepingHG2.Manager
{
	public class PPSkillManager : PPMangerBase
	{
		private readonly PPSkillTreeMeta m_Meta;

		private readonly Dictionary<string, PPSkillMeta> m_SkillDic = new Dictionary<string, PPSkillMeta>();

		private readonly HashSet<string> m_LearnedSkillIds = new HashSet<string>();

		private static readonly List<PPSkillMeta> s_EmptySkills = new List<PPSkillMeta>();

		public IReadOnlyList<PPSkillMeta> Skills
		{
			get
			{
				if (!(m_Meta != null) || m_Meta.Skills == null)
				{
					return s_EmptySkills;
				}
				return m_Meta.Skills;
			}
		}

		public IReadOnlyCollection<string> LearnedSkillIds => m_LearnedSkillIds;

		public static string AllSkillsLearnedConditionId
		{
			get
			{
				PPGameDesignConfig pPGameDesignConfig = ((Singleton<PPSceneFinder>.Instance != null) ? Singleton<PPSceneFinder>.Instance.DesignConfig : null);
				if (!(pPGameDesignConfig != null))
				{
					return null;
				}
				return pPGameDesignConfig.AllSkillsLearnedConditionId;
			}
		}

		public event PPSimpleEvent OnLearnedSkillsUpdated;

		public event Action<string> OnSkillLearned;

		public static PPSkillManager Create(PPSkillTreeMeta meta)
		{
			return new PPSkillManager(meta);
		}

		private PPSkillManager(PPSkillTreeMeta meta)
		{
			m_Meta = meta;
			if (m_Meta == null)
			{
				PPLog.Warning("[PPSkillManager] 沒有指定 skill_tree_meta（PPSceneFinder.SkillTreeMeta），技能樹會是空的");
				return;
			}
			foreach (PPSkillMeta skill in Skills)
			{
				if (skill != null && !string.IsNullOrEmpty(skill.SkillId))
				{
					if (m_SkillDic.ContainsKey(skill.SkillId))
					{
						PPLog.Error("[PPSkillManager] 技能 id 重複：" + skill.SkillId + "，只保留第一筆");
					}
					else
					{
						m_SkillDic.Add(skill.SkillId, skill);
					}
				}
			}
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			m_LearnedSkillIds.Clear();
			if (data != null && data.LearnedSkillIds != null)
			{
				foreach (string learnedSkillId in data.LearnedSkillIds)
				{
					if (!string.IsNullOrEmpty(learnedSkillId))
					{
						m_LearnedSkillIds.Add(learnedSkillId);
					}
				}
			}
			List<string> list = new List<string>();
			foreach (string learnedSkillId2 in m_LearnedSkillIds)
			{
				if (m_SkillDic.TryGetValue(learnedSkillId2, out var value) && !string.IsNullOrEmpty(value.ConditionId))
				{
					list.Add(value.ConditionId);
				}
			}
			string allSkillsLearnedConditionId = AllSkillsLearnedConditionId;
			if (!string.IsNullOrEmpty(allSkillsLearnedConditionId) && AreAllSkillsLearned())
			{
				list.Add(allSkillsLearnedConditionId);
			}
			if (list.Count > 0)
			{
				m_StoryManager.SeedCompletedConditionIds(list);
			}
			base.Reload(data, finish);
		}

		public bool HasSkill(string skillId)
		{
			if (!string.IsNullOrEmpty(skillId))
			{
				return m_SkillDic.ContainsKey(skillId);
			}
			return false;
		}

		public PPSkillMeta GetSkill(string skillId)
		{
			if (string.IsNullOrEmpty(skillId))
			{
				return null;
			}
			m_SkillDic.TryGetValue(skillId, out var value);
			return value;
		}

		public bool IsLearned(string skillId)
		{
			if (!string.IsNullOrEmpty(skillId))
			{
				return m_LearnedSkillIds.Contains(skillId);
			}
			return false;
		}

		public bool AreAllSkillsLearned()
		{
			if (m_SkillDic.Count == 0)
			{
				return false;
			}
			foreach (string key in m_SkillDic.Keys)
			{
				if (!m_LearnedSkillIds.Contains(key))
				{
					return false;
				}
			}
			return true;
		}

		public bool IsPrerequisiteMet(string skillId)
		{
			PPSkillMeta skill = GetSkill(skillId);
			if (skill == null)
			{
				return false;
			}
			if (skill.PrerequisiteSkillIds == null)
			{
				return true;
			}
			foreach (string prerequisiteSkillId in skill.PrerequisiteSkillIds)
			{
				if (!string.IsNullOrEmpty(prerequisiteSkillId))
				{
					if (!m_SkillDic.ContainsKey(prerequisiteSkillId))
					{
						PPLog.Warning("[PPSkillManager] 技能 " + skillId + " 的前置技能 " + prerequisiteSkillId + " 不存在於 skill_tree_meta，視為未達成");
						return false;
					}
					if (!m_LearnedSkillIds.Contains(prerequisiteSkillId))
					{
						return false;
					}
				}
			}
			return true;
		}

		public bool IsRequireConditionMet(string skillId)
		{
			PPSkillMeta skill = GetSkill(skillId);
			if (skill == null)
			{
				return false;
			}
			return m_StoryManager.AreAllConditionsMet(skill.RequireConditionIds);
		}

		public bool CanAfford(string skillId)
		{
			PPSkillMeta skill = GetSkill(skillId);
			if (skill == null)
			{
				return false;
			}
			return m_GameManager.CurrentGold >= skill.Price;
		}

		public PPSkillLearnBlockReason GetLearnBlockReason(string skillId)
		{
			if (!HasSkill(skillId))
			{
				return PPSkillLearnBlockReason.UnknownSkill;
			}
			if (IsLearned(skillId))
			{
				return PPSkillLearnBlockReason.AlreadyLearned;
			}
			if (!IsPrerequisiteMet(skillId))
			{
				return PPSkillLearnBlockReason.PrerequisiteNotMet;
			}
			if (!IsRequireConditionMet(skillId))
			{
				return PPSkillLearnBlockReason.ConditionNotMet;
			}
			if (!CanAfford(skillId))
			{
				return PPSkillLearnBlockReason.NotEnoughGold;
			}
			return PPSkillLearnBlockReason.None;
		}

		public bool CanLearn(string skillId)
		{
			return GetLearnBlockReason(skillId) == PPSkillLearnBlockReason.None;
		}

		public bool Learn(string skillId)
		{
			PPSkillLearnBlockReason learnBlockReason = GetLearnBlockReason(skillId);
			if (learnBlockReason != PPSkillLearnBlockReason.None)
			{
				PPLog.Warning($"[PPSkillManager] 不能學習 {skillId}：{learnBlockReason}");
				return false;
			}
			PPSkillMeta pPSkillMeta = m_SkillDic[skillId];
			m_GameManager.UpdateGold(-pPSkillMeta.Price);
			m_LearnedSkillIds.Add(skillId);
			OnSkillLearned?.Invoke(skillId);
			OnLearnedSkillsUpdated?.Invoke();
			if (!string.IsNullOrEmpty(pPSkillMeta.ConditionId))
			{
				m_StoryManager.AddCompletedConditionId(pPSkillMeta.ConditionId);
			}
			string allSkillsLearnedConditionId = AllSkillsLearnedConditionId;
			if (!string.IsNullOrEmpty(allSkillsLearnedConditionId) && AreAllSkillsLearned())
			{
				m_StoryManager.AddCompletedConditionId(allSkillsLearnedConditionId);
				UnlockAllSkillsLearnedGalleries();
			}
			return true;
		}

		public void UnlockAllSkillsLearnedGalleries()
		{
			string allSkillsLearnedConditionId = AllSkillsLearnedConditionId;
			if (!string.IsNullOrEmpty(allSkillsLearnedConditionId) && m_StoryManager.HasCompletedConditionId(allSkillsLearnedConditionId) && !(Singleton<PPNodeAction>.Instance == null))
			{
				Singleton<PPNodeAction>.Instance.UnlockGalleries(Singleton<PPSceneFinder>.Instance.DesignConfig.AllSkillsLearnedGalleryIds);
			}
		}

		public void ResetAllLearnedSkills()
		{
			if (m_LearnedSkillIds.Count != 0)
			{
				m_LearnedSkillIds.Clear();
				OnLearnedSkillsUpdated?.Invoke();
			}
		}
	}
}
