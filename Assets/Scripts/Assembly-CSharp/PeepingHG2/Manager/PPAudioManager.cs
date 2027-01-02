using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using AOT;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using LuXuan.Localization;
using PeepingHG2.GameConfiguration;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace PeepingHG2.Manager
{
	public class PPAudioManager : PPMangerBase
	{
		private class LoopTrack
		{
			public EventInstance Instance;

			public EventReference Reference;

			public CancellationTokenSource FadeInCts;
		}

		public const string TrackId_Bgm = "bgm";

		public const string TrackId_Ambience = "ambience";

		private readonly Dictionary<string, LoopTrack> _loopTracks = new Dictionary<string, LoopTrack>();

		private const string DialogueEventPath = "event:/Dialogue";

		private static readonly EVENT_CALLBACK _dialogueCallback = DialogueProgrammerCallback;

		private static bool _hasLoggedMissingDialogueEvent = false;

		private EventInstance _currentVoice;

		private float _currentVoiceStartTime;

		private int _currentVoiceLengthMs;

		private bool _isCurrentLineVoiced;

		private const float BubbleVoiceFadeOutDuration = 0.1f;

		public bool IsCurrentLineVoiced
		{
			get
			{
				if (_isCurrentLineVoiced && _currentVoice.isValid())
				{
					return _currentVoiceLengthMs > 0;
				}
				return false;
			}
		}

		public bool IsDialogueVoicePlaying => GetCurrentVoiceRemainingMs() > 0;

		public static PPAudioManager Create()
		{
			return new PPAudioManager();
		}

		private PPAudioManager()
		{
		}

		public void PlayOneShot(EventReference eventRef, Vector3 position = default(Vector3))
		{
			if (!eventRef.IsNull)
			{
				RuntimeManager.PlayOneShot(eventRef, position);
			}
		}

		public EventInstance CreateAudio(EventReference eventRef)
		{
			if (eventRef.IsNull)
			{
				return default;
			}
			return RuntimeManager.CreateInstance(eventRef);
		}

		public void PlayLoop(string trackId, EventReference eventRef, float fadeOutPreviousDuration = 0.5f, float fadeInDuration = 0f)
		{
			if (string.IsNullOrEmpty(trackId))
			{
				return;
			}
			if (eventRef.IsNull)
			{
				StopLoop(trackId, fadeOutPreviousDuration);
				return;
			}
			if (_loopTracks.TryGetValue(trackId, out var value) && value.Instance.isValid())
			{
				value.Instance.getPlaybackState(out var state);
				if (state != PLAYBACK_STATE.STOPPED && value.Reference.Guid == eventRef.Guid)
				{
					return;
				}
				StopLoop(trackId, fadeOutPreviousDuration);
			}
			EventInstance instance;
			try
			{
				instance = CreateAudio(eventRef);
			}
			catch (EventNotFoundException)
			{
				UnityEngine.Debug.LogError($"[FMOD-IOS] PlayLoop '{trackId}' EventNotFound guid={eventRef.Guid}");
				PPLog.Warning($"[PPAudioManager] 軌道 {trackId} 找不到 event（guid: {eventRef.Guid}），這次不播。" + " 請確認對應的 bank 已載入、且 FMOD Studio 有 build 過。");
				return;
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError($"[FMOD-IOS] PlayLoop '{trackId}' CreateAudio failed: {ex.Message}");
				return;
			}
			if (instance.isValid())
			{
				LoopTrack loopTrack = new LoopTrack
				{
					Instance = instance,
					Reference = eventRef
				};
				if (fadeInDuration > 0f)
				{
					instance.setVolume(0f);
					loopTrack.FadeInCts = new CancellationTokenSource();
				}
				RESULT startRes = instance.start();
				UnityEngine.Debug.Log($"[FMOD-IOS] PlayLoop '{trackId}' guid={eventRef.Guid} startRes={startRes}");
				if (startRes != RESULT.OK)
				{
					UnityEngine.Debug.LogError($"[FMOD-IOS] PlayLoop '{trackId}' start FAILED: {startRes}");
				}
				_loopTracks[trackId] = loopTrack;
				if (loopTrack.FadeInCts != null)
				{
					FadeInVolume(instance, fadeInDuration, loopTrack.FadeInCts.Token).Forget();
				}
			}
		}

		public void StopLoop(string trackId, float fadeOutDuration)
		{
			if (!_loopTracks.TryGetValue(trackId, out var value))
			{
				return;
			}
			_loopTracks.Remove(trackId);
			if (value.FadeInCts != null)
			{
				value.FadeInCts.Cancel();
				value.FadeInCts.Dispose();
				value.FadeInCts = null;
			}
			if (value.Instance.isValid())
			{
				if (fadeOutDuration > 0f)
				{
					FadeOutVolumeAndStop(value.Instance, fadeOutDuration).Forget();
					return;
				}
				value.Instance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
				value.Instance.release();
			}
		}

		public void StopAllLoops(float fadeOutDuration)
		{
			foreach (string item in new List<string>(_loopTracks.Keys))
			{
				StopLoop(item, fadeOutDuration);
			}
		}

		public void PlayMusic(EventReference musicRef, float fadeOutPreviousDuration = 0.5f, float fadeInDuration = 0f)
		{
			PlayLoop("bgm", musicRef, fadeOutPreviousDuration, fadeInDuration);
		}

		public void StopMusic(float fadeOutDuration)
		{
			StopLoop("bgm", fadeOutDuration);
		}

		private async UniTaskVoid FadeInVolume(EventInstance instance, float duration, CancellationToken token)
		{
			float timer = 0f;
			while (timer < duration)
			{
				if (token.IsCancellationRequested || !instance.isValid())
				{
					return;
				}
				timer += Time.deltaTime;
				instance.setVolume(Mathf.Clamp01(timer / duration));
				await UniTask.Yield();
			}
			if (!token.IsCancellationRequested && instance.isValid())
			{
				instance.setVolume(1f);
			}
		}

		private async UniTaskVoid FadeOutVolumeAndStop(EventInstance instance, float duration)
		{
			if (instance.isValid())
			{
				instance.getVolume(out var startVolume);
				float timer = 0f;
				while (timer < duration && instance.isValid())
				{
					timer += Time.deltaTime;
					float t = timer / duration;
					float volume = Mathf.Lerp(startVolume, 0f, t);
					instance.setVolume(volume);
					await UniTask.Yield();
				}
				if (instance.isValid())
				{
					instance.setVolume(0f);
					instance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
					instance.release();
				}
			}
		}

		public void PlayVoice(EventReference voiceRef)
		{
			if (voiceRef.IsNull)
			{
				StopVoice();
				return;
			}
			StopVoice();
			_currentVoice = CreateAudio(voiceRef);
			if (_currentVoice.isValid())
			{
				_currentVoice.start();
			}
		}

		public void StopVoice()
		{
			_currentVoiceLengthMs = 0;
			_currentVoiceStartTime = 0f;
			_isCurrentLineVoiced = false;
			if (_currentVoice.isValid())
			{
				_currentVoice.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
				_currentVoice.release();
				_currentVoice = default;
			}
		}

		public int GetCurrentVoiceRemainingMs()
		{
			if (!_currentVoice.isValid() || _currentVoiceLengthMs <= 0)
			{
				return 0;
			}
			int num = (int)((Time.time - _currentVoiceStartTime) * 1000f);
			int num2 = _currentVoiceLengthMs - num;
			if (num2 <= 0)
			{
				return 0;
			}
			return num2;
		}

		public void PlayVoiceByDialogueKey(LocalizationKey key)
		{
			_isCurrentLineVoiced = false;
			string text = ResolveLocalizationKeyName(key);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			EnsureVoiceBankLoaded();
			if (RuntimeManager.StudioSystem.getSoundInfo(text, out var _) == RESULT.OK)
			{
				StopVoice();
				_isCurrentLineVoiced = true;
				_currentVoiceLengthMs = QueryVoiceLengthMs(text);
				_currentVoiceStartTime = Time.time;
				_currentVoice = CreateProgrammerVoice(text, logMissingEvent: true);
				if (_currentVoice.isValid())
				{
					_currentVoice.start();
				}
			}
		}

		internal static EventInstance PlayTimelineVoice(string keyName)
		{
			if (string.IsNullOrWhiteSpace(keyName))
			{
				return default;
			}
			keyName = keyName.Trim();
			EnsureVoiceBankLoaded();
			if (RuntimeManager.StudioSystem.getSoundInfo(keyName, out var _) != RESULT.OK)
			{
				if (Application.isEditor || UnityEngine.Debug.isDebugBuild)
				{
					PPLog.Warning("[Timeline Voice] " + GetCurrentVoiceLocaleSafe() + " 缺少配音 key '" + keyName + "'。");
				}
				return default;
			}
			EventInstance result = CreateProgrammerVoice(keyName, logMissingEvent: true);
			if (!result.isValid())
			{
				return default;
			}
			if (result.start() == RESULT.OK)
			{
				return result;
			}
			result.release();
			return default;
		}

		private static EventInstance CreateProgrammerVoice(string keyName, bool logMissingEvent)
		{
			EventInstance result;
			try
			{
				result = RuntimeManager.CreateInstance("event:/Dialogue");
			}
			catch (EventNotFoundException)
			{
				if (logMissingEvent && !_hasLoggedMissingDialogueEvent)
				{
					PPLog.Warning("[PPAudioManager] event:/Dialogue 不存在；配音功能停用直到 fspro 整合進專案。 詳見 voice-fmod.md。");
					_hasLoggedMissingDialogueEvent = true;
				}
				return default;
			}
			if (!result.isValid())
			{
				return default;
			}
			GCHandle value = GCHandle.Alloc(keyName);
			if (result.setUserData(GCHandle.ToIntPtr(value)) == RESULT.OK && result.setCallback(_dialogueCallback, EVENT_CALLBACK_TYPE.DESTROYED | EVENT_CALLBACK_TYPE.CREATE_PROGRAMMER_SOUND | EVENT_CALLBACK_TYPE.DESTROY_PROGRAMMER_SOUND) == RESULT.OK)
			{
				return result;
			}
			result.setUserData(IntPtr.Zero);
			value.Free();
			result.release();
			return default;
		}

		[MonoPInvokeCallback(typeof(EVENT_CALLBACK))]
		private static RESULT DialogueProgrammerCallback(EVENT_CALLBACK_TYPE type, IntPtr instancePtr, IntPtr parameterPtr)
		{
			new EventInstance(instancePtr).getUserData(out var userdata);
			if (userdata == IntPtr.Zero)
			{
				return RESULT.OK;
			}
			GCHandle gCHandle = GCHandle.FromIntPtr(userdata);
			switch (type)
			{
			case EVENT_CALLBACK_TYPE.CREATE_PROGRAMMER_SOUND:
			{
				string text = gCHandle.Target as string;
				if (string.IsNullOrEmpty(text))
				{
					break;
				}
				PROGRAMMER_SOUND_PROPERTIES structure = (PROGRAMMER_SOUND_PROPERTIES)Marshal.PtrToStructure(parameterPtr, typeof(PROGRAMMER_SOUND_PROPERTIES));
				if (RuntimeManager.StudioSystem.getSoundInfo(text, out var info) == RESULT.OK)
				{
					MODE mode = MODE.LOOP_OFF | MODE.CREATESTREAM | MODE.NONBLOCKING | info.mode;
					if (RuntimeManager.CoreSystem.createSound(info.name_or_data, mode, ref info.exinfo, out var sound2) != RESULT.OK)
					{
						PPLog.Warning("[Voice] createSound failed for " + GetCurrentVoiceLocaleSafe() + "/" + text);
						break;
					}
					structure.sound = sound2.handle;
					structure.subsoundIndex = info.subsoundindex;
					Marshal.StructureToPtr(structure, parameterPtr, fDeleteOld: false);
				}
				break;
			}
			case EVENT_CALLBACK_TYPE.DESTROY_PROGRAMMER_SOUND:
			{
				PROGRAMMER_SOUND_PROPERTIES pROGRAMMER_SOUND_PROPERTIES = (PROGRAMMER_SOUND_PROPERTIES)Marshal.PtrToStructure(parameterPtr, typeof(PROGRAMMER_SOUND_PROPERTIES));
				if (pROGRAMMER_SOUND_PROPERTIES.sound != IntPtr.Zero)
				{
					Sound sound = new Sound
					{
						handle = pROGRAMMER_SOUND_PROPERTIES.sound
					};
					sound.release();
				}
				break;
			}
			case EVENT_CALLBACK_TYPE.DESTROYED:
				gCHandle.Free();
				break;
			}
			return RESULT.OK;
		}

		private static int QueryVoiceLengthMs(string keyName)
		{
			if (RuntimeManager.StudioSystem.getSoundInfo(keyName, out var info) != RESULT.OK)
			{
				return 0;
			}
			MODE mODE = (info.mode & ~MODE.NONBLOCKING) | MODE.LOOP_OFF | MODE.ACCURATETIME;
			RESULT rESULT = RuntimeManager.CoreSystem.createSound(info.name_or_data, mODE, ref info.exinfo, out var sound);
			if (rESULT != RESULT.OK)
			{
				PPLog.Warning($"[QueryVoiceLengthMs] createSound('{keyName}') failed: {rESULT} (info.mode={info.mode}, applied mode={mODE})");
				return 0;
			}
			sound.getNumSubSounds(out var numsubsounds);
			Sound sound2 = sound;
			if (numsubsounds > 0 && info.subsoundindex >= 0 && info.subsoundindex < numsubsounds && sound.getSubSound(info.subsoundindex, out var subsound) == RESULT.OK)
			{
				sound2 = subsound;
			}
			RESULT length = sound2.getLength(out var length2, TIMEUNIT.MS);
			sound.release();
			if (length != RESULT.OK)
			{
				PPLog.Warning($"[QueryVoiceLengthMs] getLength('{keyName}') failed: {length}");
				return 0;
			}
			if (length2 == 0)
			{
				PPLog.Warning($"[QueryVoiceLengthMs] getLength('{keyName}') succeeded but length=0 (numSubsounds={numsubsounds}, subsoundindex={info.subsoundindex}, info.mode={info.mode})");
			}
			return (int)length2;
		}

		public EventInstance PlayBubbleVoice(LocalizedString text, out float lengthSeconds)
		{
			lengthSeconds = 0f;
			if (IsDialogueVoicePlaying)
			{
				return default;
			}
			string text2 = ResolveLocalizedStringKeyName(text);
			if (string.IsNullOrEmpty(text2))
			{
				return default;
			}
			EnsureVoiceBankLoaded();
			if (RuntimeManager.StudioSystem.getSoundInfo(text2, out var _) != RESULT.OK)
			{
				return default;
			}
			EventInstance result = CreateProgrammerVoice(text2, logMissingEvent: false);
			if (!result.isValid())
			{
				return default;
			}
			lengthSeconds = (float)QueryVoiceLengthMs(text2) / 1000f;
			result.start();
			return result;
		}

		public void StopBubbleVoice(EventInstance voice)
		{
			if (voice.isValid())
			{
				FadeOutVolumeAndStop(voice, 0.1f).Forget();
			}
		}

		private static string ResolveLocalizedStringKeyName(LocalizedString text)
		{
			if (text == null || text.IsEmpty)
			{
				return string.Empty;
			}
			TableEntryReference tableEntryReference = text.TableEntryReference;
			if (!string.IsNullOrEmpty(tableEntryReference.Key))
			{
				return tableEntryReference.Key;
			}
			StringTable table = LocalizationSettings.StringDatabase.GetTable(text.TableReference);
			if (table == null || table.SharedData == null)
			{
				return string.Empty;
			}
			return table.SharedData.GetKey(tableEntryReference.KeyId) ?? string.Empty;
		}

		private static void EnsureVoiceBankLoaded()
		{
			foreach (string availableVoiceLocaleCode in GameLocaleConfig.AvailableVoiceLocaleCodes)
			{
				if (RuntimeManager.HasBankLoaded("Voice_" + availableVoiceLocaleCode))
				{
					return;
				}
			}
			string text = GetCurrentVoiceLocaleSafe();
			if (text == "?" || string.IsNullOrEmpty(text))
			{
				text = GameLocaleConfig.EnabledVoiceLocaleCodes[0];
			}
			try
			{
				RuntimeManager.LoadBank("Voice_" + text, loadSamples: true);
				PPLog.Warning("[PPAudioManager] EnsureVoiceBankLoaded: forced LoadBank Voice_" + text);
			}
			catch (BankLoadException ex)
			{
				PPLog.Warning("[PPAudioManager] EnsureVoiceBankLoaded failed for Voice_" + text + ": " + ex.Message);
			}
		}

		private static string ResolveLocalizationKeyName(LocalizationKey key)
		{
			if (!string.IsNullOrEmpty(key.TableEntry.Key))
			{
				return key.TableEntry.Key;
			}
			StringTable table = LocalizationSettings.StringDatabase.GetTable(key.Table);
			if (table == null)
			{
				return string.Empty;
			}
			StringTableEntry entry = table.GetEntry(key.TableEntry.KeyId);
			if (entry == null)
			{
				return string.Empty;
			}
			return entry.Key;
		}

		private static string GetCurrentVoiceLocaleSafe()
		{
			PPRootApplication instance = Singleton<PPRootApplication>.Instance;
			if (instance == null || instance.GameConfig == null || instance.GameConfig.Locale == null)
			{
				return "?";
			}
			string voiceLocaleIdentifier = instance.GameConfig.Locale.VoiceLocaleIdentifier;
			if (!string.IsNullOrEmpty(voiceLocaleIdentifier))
			{
				return voiceLocaleIdentifier;
			}
			return "?";
		}
	}
}
