using System;
using System.Collections.Generic;

namespace LuXuan.Audio
{
	public class LAudioPlayer : IDisposable
	{
		private readonly Dictionary<string, IAudio> _audios;

		public LAudioPlayer(Dictionary<string, IAudio> audios)
		{
			_audios = audios;
			foreach (KeyValuePair<string, IAudio> audio in audios)
			{
				audio.Value.Initialize();
			}
		}

		public void Dispose()
		{
			foreach (KeyValuePair<string, IAudio> audio in _audios)
			{
				audio.Value.Dispose();
			}
		}

		public void AddAudio(string key, IAudio value)
		{
			_audios.Add(key, value);
		}

		public void RemoveAudio(string key)
		{
			_audios.Remove(key);
		}

		public bool ContainsAudio(string key)
		{
			return _audios.ContainsKey(key);
		}

		public T GetAudio<T>(string key) where T : class, IAudio
		{
			return _audios[key] as T;
		}

		public void Play(string key, bool checkIfPlaying = true, bool releaseAfterStop = false)
		{
			if (_audios.ContainsKey(key))
			{
				_audios[key].Play(checkIfPlaying, releaseAfterStop);
			}
		}

		public void Stop(string key, bool release = false, AudioStopMode stopMode = AudioStopMode.FadeOut)
		{
			if (_audios.ContainsKey(key))
			{
				_audios[key].Stop(release, stopMode);
			}
		}

		public void StopAll(bool release = false, AudioStopMode stopMode = AudioStopMode.FadeOut)
		{
			foreach (KeyValuePair<string, IAudio> audio in _audios)
			{
				audio.Value.Stop(release, stopMode);
			}
		}

		public void Pause(string key)
		{
			if (_audios.ContainsKey(key))
			{
				_audios[key].Pause();
			}
		}

		public void Resume(string key)
		{
			if (_audios.ContainsKey(key))
			{
				_audios[key].Resume();
			}
		}

		public void Release(string key)
		{
			if (_audios.ContainsKey(key))
			{
				_audios[key].Release();
			}
		}
	}
}
