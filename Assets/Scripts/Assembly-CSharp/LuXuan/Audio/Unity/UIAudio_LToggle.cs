using System.Collections.Generic;
using FMODUnity;
using UnityEngine;

namespace LuXuan.Audio.Unity
{
	public class UIAudio_LToggle : UIAudio
	{
		[Tooltip("（選填）當切換器啟用時，要播放的音訊。")]
		public LAudioPool OnSwitch;

		[Tooltip("（選填）當切換器停用時，要播放的音訊。")]
		public LAudioPool OffSwitch;

		[Header("FMOD")]
		[Tooltip("（選填）當切換器啟用時，要播放的 FMOD 音效。有設定時會優先於上面的 LAudioPool。")]
		public EventReference SfxRef_OnSwitch;

		[Tooltip("（選填）當切換器停用時，要播放的 FMOD 音效。有設定時會優先於上面的 LAudioPool。")]
		public EventReference SfxRef_OffSwitch;

		protected override Dictionary<string, IAudio> CreateAudios()
		{
			Dictionary<string, IAudio> dictionary = base.CreateAudios();
			dictionary.Add("OnSwitch", OnSwitch);
			dictionary.Add("OffSwitch", OffSwitch);
			return dictionary;
		}

		protected override Dictionary<string, EventReference> CreateFmodSfxs()
		{
			Dictionary<string, EventReference> dictionary = base.CreateFmodSfxs();
			dictionary.Add("OnSwitch", SfxRef_OnSwitch);
			dictionary.Add("OffSwitch", SfxRef_OffSwitch);
			return dictionary;
		}
	}
}
