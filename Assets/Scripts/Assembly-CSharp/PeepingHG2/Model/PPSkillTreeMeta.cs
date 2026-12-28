using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "skill_tree_meta", menuName = "PeepingHG2/技能樹設定")]
	public class PPSkillTreeMeta : ScriptableObject
	{
		public string SheetId;

		public string Gid;

		public List<PPSkillMeta> Skills = new List<PPSkillMeta>();
	}
}
