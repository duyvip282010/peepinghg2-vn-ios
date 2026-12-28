using FMODUnity;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "bgm_settings", menuName = "PeepingHG2/Audio/BGM 設定")]
	public class PPBgmSettingsMeta : PPAudioTrackSettingsMetaBase
	{
		[Header("預設音樂組（依時段）")]
		[Tooltip("早上")]
		public EventReference MorningMusic;

		[Tooltip("下午")]
		public EventReference AfternoonMusic;

		[Tooltip("晚上")]
		public EventReference EveningMusic;

		[Tooltip("深夜")]
		public EventReference NightMusic;

		public EventReference GetTimePhaseMusic(PPTimeOfDay timeOfDay)
		{
			return timeOfDay switch
			{
				PPTimeOfDay.Morning => MorningMusic, 
				PPTimeOfDay.Afternoon => AfternoonMusic, 
				PPTimeOfDay.Evening => EveningMusic, 
				PPTimeOfDay.Night => NightMusic, 
				_ => default, 
			};
		}
	}
}
