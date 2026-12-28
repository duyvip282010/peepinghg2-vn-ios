using System.Collections.Generic;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.ScriptableObjects
{
	[CreateAssetMenu(fileName = "NewDialogueBubbleConfig", menuName = "PeepingHG2/對話/對話泡泡設定")]
	public class DialogueBubbleConfig : ScriptableObject
	{
		[Header("觸發條件（全部成立才顯示）")]
		[Tooltip("需要成立的 Condition，全部成立才會顯示泡泡（AND），空白列略過，清單留空＝不檢查。\n只在觸發當下判斷一次：條件之後才成立不會自動補顯示，已顯示的泡泡也不會因條件消失而收起。")]
		[PPConditionIdDropdown]
		public List<string> RequiredConditionIds = new List<string>();

		[Header("生命週期")]
		[ParamLabel("持續時間")]
		[Tooltip("持續時間到後，泡泡會退場，但如果有設定 EndDialogueId 持續時間就會被忽略")]
		public float LifeTime = 5f;

		[ParamLabel("退場故事 ID")]
		[Tooltip("當設定的故事 ID開始之後，泡泡就會退場。故事 ID 一旦設定了，持續時間就會被忽略")]
		public string EndDialogueId;

		[Header("顯示行為")]
		[ParamLabel("重複播放")]
		[Tooltip("如果勾選，會重複播放清單中的顯示行為")]
		public bool IsRepeating;

		public List<BubbleBehaviorStep> Behaviors = new List<BubbleBehaviorStep>();

		public bool HasRequiredConditions
		{
			get
			{
				if (RequiredConditionIds == null)
				{
					return false;
				}
				foreach (string requiredConditionId in RequiredConditionIds)
				{
					if (!string.IsNullOrWhiteSpace(requiredConditionId))
					{
						return true;
					}
				}
				return false;
			}
		}
	}
}
