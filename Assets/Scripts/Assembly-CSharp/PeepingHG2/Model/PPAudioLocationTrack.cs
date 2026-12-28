using System;
using FMODUnity;
using UnityEngine;
using UnityEngine.Serialization;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPAudioLocationTrack
	{
		[Tooltip("場地")]
		public PPLocationType LocationType;

		[Tooltip("場地專屬音軌。留空 = 在此場地刻意靜音；想 fallback 到下一層就不要列這個場地")]
		[FormerlySerializedAs("Music")]
		public EventReference Audio;

		[Tooltip("淡入秒數。0 = 全音量直接進場（舊行為）。\n淡入與「上一支的淡出」是同時進行的 crossfade")]
		public float FadeInDuration = 1f;

		[Header("生效時段")]
		[Tooltip("只有勾選的時段這條才成立；沒勾的時段視同沒列這個場地（fallback 到下一層）。\n同一場地可列多條、各勾不同時段（例如白天/夜晚不同曲），由上往下取第一條成立者。預設全勾 = 舊行為")]
		public bool Morning = true;

		[Tooltip("下午")]
		public bool Afternoon = true;

		[Tooltip("晚上")]
		public bool Evening = true;

		[Tooltip("深夜")]
		public bool Night = true;

		public bool IsActiveAt(PPTimeOfDay timeOfDay)
		{
			switch (timeOfDay)
			{
			case PPTimeOfDay.Morning:
				return Morning;
			case PPTimeOfDay.Afternoon:
				return Afternoon;
			case PPTimeOfDay.Evening:
				return Evening;
			case PPTimeOfDay.Night:
				return Night;
			default:
				if (!Morning && !Afternoon && !Evening)
				{
					return Night;
				}
				return true;
			}
		}
	}
}
