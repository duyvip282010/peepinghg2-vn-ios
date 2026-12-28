using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPSkillMeta
	{
		[Tooltip("技能 id，也是技能名稱在 Skill 字表的 key；prefab 上的節點用這個 id 綁定")]
		public string SkillId;

		[Tooltip("企劃看的中文名（只給 Editor 顯示用，遊戲內文字走 Skill 字表）")]
		public string SkillName;

		[Tooltip("學習所需金幣")]
		public int Price;

		[Tooltip("說明文字在 Skill 字表的 key")]
		public string DescKey;

		[Tooltip("學會後要發的劇情條件 id（PPStoryManager.AddCompletedConditionId）。不要用 scenario_／weekly_ 前綴，會被時間推進清掉")]
		public string ConditionId;

		[Tooltip("前置技能 id，全部學會才能學這個（樹上的連線）")]
		public List<string> PrerequisiteSkillIds;

		[Tooltip("劇情需求條件 id，全部達成才能學（例：Full_Horny_Iori）；未達成時節點照常可見、只是不能學")]
		public List<string> RequireConditionIds;

		[Tooltip("（選填）劇情需求未達成時顯示的「需求：…」文字在 Skill 字表的 key")]
		public string RequireTextKey;

		[Tooltip("排序（目前只給 Editor 清單與預設選取順序用，畫面位置由 prefab 決定）")]
		public int Sort;

		[Tooltip("尚未學習時顯示的 icon（Unity 內手拉，同步時依 SkillId 就地更新保留）")]
		[FormerlySerializedAs("Icon")]
		public Sprite UnlearnedIcon;

		[Tooltip("已學習時顯示的 icon（Unity 內手拉，同步時依 SkillId 就地更新保留）")]
		public Sprite LearnedIcon;

		public Sprite GetIcon(bool isLearned)
		{
			Sprite sprite = (isLearned ? LearnedIcon : UnlearnedIcon);
			if (sprite != null)
			{
				return sprite;
			}
			if (!isLearned)
			{
				return LearnedIcon;
			}
			return UnlearnedIcon;
		}

		public PPSkillMeta(PPSkillRawData rawData)
		{
			SkillId = rawData.skill_id;
			UpdateFrom(rawData);
		}

		public void UpdateFrom(PPSkillRawData rawData)
		{
			SkillName = rawData.skill_name;
			Price = rawData.price;
			DescKey = rawData.desc_key;
			ConditionId = ((rawData.condition_id != null) ? rawData.condition_id.Trim() : string.Empty);
			PrerequisiteSkillIds = rawData.prerequisite_skill_ids.ToTrimmedList();
			RequireConditionIds = rawData.require_condition_ids.ToTrimmedList();
			RequireTextKey = rawData.require_text_key;
			Sort = rawData.sort;
		}
	}
}
