using System;
using System.Collections.Generic;
using FMODUnity;
using UnityEngine;

namespace LuXuan.Audio.Unity
{
	public abstract class UIAudio : MonoBehaviour, IDisposable
	{
		[Tooltip("（選填）當被選到時，要播放的音訊。")]
		public LAudioPool OnSelect;

		[Tooltip("（選填）當移動選擇項目時，要播放的音訊。")]
		public LAudioPool OnMove;

		[Tooltip("（選填）當游標進入時，要播放的音訊。")]
		public LAudioPool OnPointerEnter;

		[Tooltip("（選填）當按下游標時，要播放的音訊。")]
		public LAudioPool OnPointerDown;

		[Header("FMOD")]
		[Tooltip("（選填）當被選到時，要播放的 FMOD 音效。有設定時會優先於上面的 LAudioPool。")]
		public EventReference SfxRef_OnSelect;

		[Tooltip("（選填）當移動選擇項目時，要播放的 FMOD 音效。有設定時會優先於上面的 LAudioPool。")]
		public EventReference SfxRef_OnMove;

		[Tooltip("（選填）當游標進入時，要播放的 FMOD 音效。有設定時會優先於上面的 LAudioPool。")]
		public EventReference SfxRef_OnPointerEnter;

		[Tooltip("（選填）當按下游標時，要播放的 FMOD 音效。有設定時會優先於上面的 LAudioPool。")]
		public EventReference SfxRef_OnPointerDown;

		private Dictionary<string, EventReference> _fmodSfxs;

		protected LAudioPlayer AudioPlayer { get; private set; }

		public virtual void Awake()
		{
			AudioPlayer = new LAudioPlayer(CreateAudios());
			_fmodSfxs = CreateFmodSfxs();
		}

		public virtual void OnDestroy()
		{
			Dispose();
		}

		public virtual void Dispose()
		{
			AudioPlayer.Dispose();
		}

		protected virtual Dictionary<string, IAudio> CreateAudios()
		{
			return new Dictionary<string, IAudio>
			{
				{ "OnSelect", OnSelect },
				{ "OnMove", OnMove },
				{ "OnPointerEnter", OnPointerEnter },
				{ "OnPointerDown", OnPointerDown }
			};
		}

		protected virtual Dictionary<string, EventReference> CreateFmodSfxs()
		{
			return new Dictionary<string, EventReference>
			{
				{ "OnSelect", SfxRef_OnSelect },
				{ "OnMove", SfxRef_OnMove },
				{ "OnPointerEnter", SfxRef_OnPointerEnter },
				{ "OnPointerDown", SfxRef_OnPointerDown }
			};
		}

		private bool TryPlayFmodSfx(string key)
		{
			if (_fmodSfxs == null)
			{
				return false;
			}
			if (!_fmodSfxs.TryGetValue(key, out var value))
			{
				return false;
			}
			if (value.IsNull)
			{
				UISfxDefaults instance = UISfxDefaults.Instance;
				if (instance == null || !instance.TryGetSfx(key, out value))
				{
					return false;
				}
			}
			RuntimeManager.PlayOneShot(value);
			return true;
		}

		public void Play(string key)
		{
			if (!TryPlayFmodSfx(key))
			{
				AudioPlayer.Play(key);
			}
		}

		public void Stop(string key, bool release = false, AudioStopMode stopMode = AudioStopMode.FadeOut)
		{
			AudioPlayer.Stop(key, release, stopMode);
		}

		public void Pause(string key)
		{
			AudioPlayer.Pause(key);
		}

		public void Resume(string key)
		{
			AudioPlayer.Resume(key);
		}

		public void Release(string key)
		{
			AudioPlayer.Release(key);
		}
	}
}
