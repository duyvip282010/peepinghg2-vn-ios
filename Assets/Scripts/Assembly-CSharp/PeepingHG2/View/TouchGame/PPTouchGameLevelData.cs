using LuXuan.DialogueSystem;
using UnityEngine;

namespace PeepingHG2.View.TouchGame
{
	[CreateAssetMenu(fileName = "TouchGameData", menuName = "PeepingHG2/遊戲設定/毛手毛腳")]
	public class PPTouchGameLevelData : ScriptableObject
	{
		public DialogueActorId ActorId;

		[Header("模型設定")]
		public PPTouchGameCharacter CharacterPrefab;

		[Header("姿勢")]
		public PPTouchGamePositionSettings[] Positions;

		[Header("表情演出")]
		public PPTouchGameFaceConfig[] FaceConfigs;

		[Header("手臂演出 (選填，特定角色才有)")]
		[Tooltip("手臂的待機/觸摸狀態名稱與成功動畫設定。Animator 本體仍掛在角色 Prefab 上。")]
		public PPTouchGameArmConfig ArmConfig;

		[Header("角色音效 (選填，依淫亂度分級)")]
		[Tooltip("按住 LMB 期間持續播放（Loop），不分體位；和體位自己的「按住音效」同時播。放開、換體位、遊戲結束立刻切斷。\n依「開局時的淫亂度」取門檻 <= 淫亂度之中最高的一筆（對齊 shy/horny 等分級動畫）。\nFMOD event 有 loop region 最順；沒有的話播完會由程式重新 start。清單空、或選到的那筆音效留空＝不播。")]
		public PPTouchGameHornySfxEntry[] TouchHoldLoopSfxTiers;

		[Tooltip("高潮（遊戲成功）時播放一次（不 Loop）。頁面關閉時若還沒播完會淡出停止。\n依「開局時的淫亂度」取門檻 <= 淫亂度之中最高的一筆（成功獎勵加上去之前的值，與高潮動畫的分級一致）。\n清單空、或選到的那筆音效留空＝不播。")]
		public PPTouchGameHornySfxEntry[] ClimaxSfxTiers;

		[Tooltip("勾選後，高潮（遊戲成功）時停掉 puppet 根物件上的背景環境音（PPFmodOneShotOnEnable，走它的 OnDisable：ALLOWFADEOUT）。逃跑不停。")]
		public bool StopAmbienceOnClimax;

		[Header("逃跑設定")]
		[Tooltip("根據淫亂度決定的 Runaway 掉落速率 (Horny越高掉越快/慢)")]
		public RunawayDropRateConfig[] DropRateConfigs;

		[Header("獎勵")]
		public int SuccessHornyReward = 10;

		[Tooltip("遊戲結束後的停頓時間 (秒)")]
		public float PostGameDelay = 3f;

		[Tooltip("目標淫亂度。當達成此數值時，將會啟動 fullHornyConditionID 所指定的條件。")]
		public int TargetHornyValue;

		[Tooltip("當淫亂度達到目標後，會啟動的劇情條件 ID。")]
		public string fullHornyConditionID;
	}
}
