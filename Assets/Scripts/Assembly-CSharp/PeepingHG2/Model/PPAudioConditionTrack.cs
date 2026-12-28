using System;
using FMODUnity;
using UnityEngine;
using UnityEngine.Serialization;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPAudioConditionTrack
	{
		[Tooltip("開始 condition：此 condition 完成後音軌生效。\n命名必須帶 bgm_ 或 amb_ 段（如 bgm_xxx、scenario_amb_xxx），系統以此辨識「純音訊條件」，收到時只切音軌、不重算角色擺位也不觸發劇情，劇情中途插入才不會有副作用。\nscenario_ / weekly_ 前綴的 condition 會在時間/星期推進時被自動移除，適合「播到本時段/本週結束」的音軌")]
		public string StartConditionId;

		[Tooltip("結束 condition（選填）：此 condition 完成後音軌失效。\n留空 = 只看 StartConditionId 是否存在（配合劇情用 移除條件 node 收掉）")]
		public string EndConditionId;

		[Tooltip("特殊事件音軌。留空 = 此期間刻意靜音")]
		[FormerlySerializedAs("Music")]
		public EventReference Audio;

		[Tooltip("淡入秒數。0 = 全音量直接進場（舊行為）。\n淡入與「上一支的淡出」是同時進行的 crossfade")]
		public float FadeInDuration = 1f;
	}
}
