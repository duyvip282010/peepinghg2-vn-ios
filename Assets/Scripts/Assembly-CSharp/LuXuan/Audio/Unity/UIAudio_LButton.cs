using System.Collections.Generic;
using FMODUnity;
using UnityEngine;

namespace LuXuan.Audio.Unity
{
	public class UIAudio_LButton : UIAudio
	{
		[Tooltip("（選填）當按鈕被按下時，要播放的音訊。")]
		public LAudioPool OnPress;

		[Header("FMOD")]
		[Tooltip("（選填）當按鈕被按下時，要播放的 FMOD 音效。有設定時會優先於上面的 LAudioPool。")]
		public EventReference SfxRef_OnPress;

		protected override Dictionary<string, IAudio> CreateAudios()
		{
			Dictionary<string, IAudio> dictionary = base.CreateAudios();
			dictionary.Add("OnPress", OnPress);
			return dictionary;
		}

		protected override Dictionary<string, EventReference> CreateFmodSfxs()
		{
			Dictionary<string, EventReference> dictionary = base.CreateFmodSfxs();
			dictionary.Add("OnPress", SfxRef_OnPress);
			return dictionary;
		}
	}
}
