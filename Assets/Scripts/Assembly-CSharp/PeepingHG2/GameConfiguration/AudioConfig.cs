using System;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using LuXuan.Audio;
using LuXuan.SaveSystem;

namespace PeepingHG2.GameConfiguration
{
	public class AudioConfig
	{
		private class MixerTarget
		{
			private readonly string _label;

			private readonly string[] _candidatePaths;

			private Bus _bus;

			private VCA _vca;

			private bool _isResolved;

			private bool _hasLoggedMissing;

			private float _volume = 1f;

			private bool _isMuted;

			public MixerTarget(string label, params string[] candidatePaths)
			{
				_label = label;
				_candidatePaths = candidatePaths;
			}

			public void SetVolume(float value)
			{
				_volume = value;
				if (Resolve())
				{
					if (_vca.isValid())
					{
						_vca.setVolume(_isMuted ? 0f : value);
					}
					else if (_bus.isValid())
					{
						_bus.setVolume(value);
					}
				}
			}

			public void SetMute(bool mute)
			{
				_isMuted = mute;
				if (Resolve())
				{
					if (_bus.isValid())
					{
						_bus.setMute(mute);
					}
					else if (_vca.isValid())
					{
						_vca.setVolume(mute ? 0f : _volume);
					}
				}
			}

			private bool Resolve()
			{
				if (_isResolved)
				{
					return true;
				}
				if (!RuntimeManager.IsInitialized)
				{
					return false;
				}
				string[] candidatePaths = _candidatePaths;
				foreach (string text in candidatePaths)
				{
					Bus bus;
					if (text.StartsWith("vca:/"))
					{
						if (RuntimeManager.StudioSystem.getVCA(text, out var vca) == RESULT.OK && vca.isValid())
						{
							_vca = vca;
							_isResolved = true;
							return true;
						}
					}
					else if (RuntimeManager.StudioSystem.getBus(text, out bus) == RESULT.OK && bus.isValid())
					{
						_bus = bus;
						_isResolved = true;
						return true;
					}
				}
				if (!_hasLoggedMissing)
				{
					PPLog.Warning("[AudioConfig] 找不到「" + _label + "」的套用目標（試過：" + string.Join(" / ", _candidatePaths) + "）。 請在 FMOD Studio 建立對應的 VCA 或 bus 並重新 build bank；在那之前這個設定不會有作用。");
					_hasLoggedMissing = true;
				}
				return false;
			}
		}

		[Serializable]
		public class SavedData : ISavedData
		{
			public bool? Mute;

			public float? MasterVolume;

			public float? MusicVolume;

			public float? SfxVolume;

			public float? VoiceVolume;

			public SavedData()
			{
				Mute = false;
				MasterVolume = 0.7f;
				MusicVolume = 1f;
				SfxVolume = 1f;
				VoiceVolume = 1f;
			}

			public SavedData(AudioConfig audioOptions)
			{
				Mute = audioOptions.Mute;
				MasterVolume = audioOptions.MasterVolume;
				MusicVolume = audioOptions.MusicVolume;
				SfxVolume = audioOptions.SfxVolume;
				VoiceVolume = audioOptions.VoiceVolume;
			}

			public bool IsEmpty()
			{
				if (!Mute.HasValue && !MasterVolume.HasValue && !MusicVolume.HasValue && !SfxVolume.HasValue)
				{
					return !VoiceVolume.HasValue;
				}
				return false;
			}
		}

		private readonly ILAudioBankManager _audioBankManager;

		private readonly MixerTarget _masterTarget = new MixerTarget("主音量", "bus:/");

		private readonly MixerTarget _musicTarget = new MixerTarget("音樂音量", "vca:/BGM", "vca:/Music", "bus:/BGM", "bus:/Music");

		private readonly MixerTarget _sfxTarget = new MixerTarget("音效音量", "vca:/SFX", "bus:/SFX");

		private readonly MixerTarget _voiceTarget = new MixerTarget("配音音量", "vca:/Voice", "vca:/Dialogue", "bus:/Voice", "bus:/Dialogue");

		private bool _mute;

		private float _masterVolume;

		private float _musicVolume;

		private float _sfxVolume;

		private float _voiceVolume;

		public bool Mute
		{
			get
			{
				return _mute;
			}
			set
			{
				_mute = value;
				SetMute(_mute);
			}
		}

		public float MasterVolume
		{
			get
			{
				return _masterVolume;
			}
			set
			{
				_masterVolume = value;
				SetMasterVolume(_masterVolume);
			}
		}

		public float MusicVolume
		{
			get
			{
				return _musicVolume;
			}
			set
			{
				_musicVolume = value;
				SetMusicVolume(_musicVolume);
			}
		}

		public float SfxVolume
		{
			get
			{
				return _sfxVolume;
			}
			set
			{
				_sfxVolume = value;
				SetSfxVolume(_sfxVolume);
			}
		}

		public float VoiceVolume
		{
			get
			{
				return _voiceVolume;
			}
			set
			{
				_voiceVolume = value;
				SetVoiceVolume(_voiceVolume);
			}
		}

		public AudioConfig(ILAudioBankManager audioBankManager)
		{
			_audioBankManager = audioBankManager;
			_mute = false;
			_masterVolume = 0.7f;
			_musicVolume = 1f;
			_sfxVolume = 1f;
			_voiceVolume = 1f;
			Initialize();
		}

		public AudioConfig(ILAudioBankManager audioBankManager, bool mute, float masterVolume, float musicVolume, float sfxVolume, float voiceVolume)
		{
			_audioBankManager = audioBankManager;
			_mute = mute;
			_masterVolume = masterVolume;
			_musicVolume = musicVolume;
			_sfxVolume = sfxVolume;
			_voiceVolume = voiceVolume;
			Initialize();
		}

		public void Initialize()
		{
			if (!_audioBankManager.IsInitialized)
			{
				throw new InvalidOperationException("[AudioOptions.Initialize] 需要 ILAudioManager 先初始化完成。");
			}
			Mute = _mute;
			MasterVolume = _masterVolume;
			MusicVolume = _musicVolume;
			SfxVolume = _sfxVolume;
			VoiceVolume = _voiceVolume;
		}

		private void SetMute(bool value)
		{
			_masterTarget.SetMute(value);
		}

		private void SetMasterVolume(float value)
		{
			_masterTarget.SetVolume(value);
		}

		private void SetMusicVolume(float value)
		{
			_musicTarget.SetVolume(value);
		}

		private void SetSfxVolume(float value)
		{
			_sfxTarget.SetVolume(value);
		}

		private void SetVoiceVolume(float value)
		{
			_voiceTarget.SetVolume(value);
		}

		public SavedData GetSaveData()
		{
			return new SavedData(this);
		}

		public void ApplySaveData(SavedData data)
		{
			if (data == null)
			{
				data = new SavedData();
			}
			Mute = data.Mute.Value;
			MasterVolume = data.MasterVolume.Value;
			MusicVolume = data.MusicVolume.Value;
			SfxVolume = data.SfxVolume.Value;
			VoiceVolume = data.VoiceVolume.Value;
		}
	}
}
