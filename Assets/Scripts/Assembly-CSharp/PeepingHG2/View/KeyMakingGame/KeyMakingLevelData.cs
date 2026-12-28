using UnityEngine;

namespace PeepingHG2.View.KeyMakingGame
{
	[CreateAssetMenu(fileName = "KeyMakingLevelData", menuName = "PeepingHG2/遊戲設定/剪鑰匙")]
	public class KeyMakingLevelData : ScriptableObject
	{
		[Tooltip("共 5 個區域，每個區域要定義形狀和深度")]
		public KeyTargetData[] TargetData;

		[Header("對話ID")]
		[ParamLabel("成功發言")]
		public string SuccessDialogueId = "Key-making-sucess";

		[ParamLabel("失敗發言")]
		public string FailDialogueId = "Key-making-fail";

		[ParamLabel("查看發言")]
		[Tooltip("選配: 查看鑰匙時，還沒成功也還沒失敗的發言")]
		public string WorkableDialogueId;

		[Header("獎勵")]
		[ParamLabel("複製鑰匙物品 ID")]
		public string RewardItemId;
	}
}
