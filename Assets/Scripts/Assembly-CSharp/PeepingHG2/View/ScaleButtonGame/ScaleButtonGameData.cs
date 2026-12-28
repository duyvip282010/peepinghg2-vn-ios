using UnityEngine;

namespace PeepingHG2.View.ScaleButtonGame
{
	[CreateAssetMenu(fileName = "ScaleButtonGameData", menuName = "PeepingHG2/遊戲設定/按鈕音階遊戲")]
	public class ScaleButtonGameData : ScriptableObject
	{
		[Header("Sequence")]
		[Tooltip("正確解答音階序列，數字為 1~4")]
		public int[] TargetSequence = new int[6] { 3, 3, 4, 3, 2, 1 };

		[Header("Dialogues")]
		public string SuccessDialogueId;

		[Header("Reward")]
		public string RewardItemId;
	}
}
