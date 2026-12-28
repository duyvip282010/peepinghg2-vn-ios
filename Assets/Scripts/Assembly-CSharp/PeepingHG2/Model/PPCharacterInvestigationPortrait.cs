using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPCharacterInvestigationPortrait
	{
		[Header("需要擁有的關鍵字")]
		[Tooltip("空白＝不檢查關鍵字（只看下方 Condition）；兩者都空白則此條目永不成立。")]
		public PPKeywordId KeywordId;

		[Tooltip("需要成立的劇情 Condition，全部成立才算（AND），空白列略過。要與上方關鍵字同時成立才會使用這張頭像。\n清單中最後一筆成立的頭像勝出；關鍵字與 Condition 都空白＝永不成立（顯示 fallback 剪影）。")]
		[PPConditionIdDropdown]
		public List<string> RequiredConditionIds = new List<string>();

		[SpritePreview(64f)]
		public Sprite Portrait;

		[ParamLabel("使用一般頭像卡")]
		[Tooltip("只對身分合併後的角色有作用：勾選後，這張頭像生效時改用一般頭像卡，不用合併專用的特效頭像卡（Variant）。\n不勾＝合併角色維持特效頭像卡。")]
		public bool UseNormalPortraitItem;

		public PPCharacterInvestigationPortrait(string keywordId, Sprite portrait, IEnumerable<string> requiredConditionIds = null, bool useNormalPortraitItem = false)
		{
			KeywordId = new PPKeywordId(keywordId);
			Portrait = portrait;
			RequiredConditionIds = ((requiredConditionIds != null) ? new List<string>(requiredConditionIds) : new List<string>());
			UseNormalPortraitItem = useNormalPortraitItem;
		}
	}
}
