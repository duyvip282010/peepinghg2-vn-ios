using System;
using System.Collections.Generic;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using FMOD.Studio;
using FMODUnity;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using Spine;
using UnityEngine;

namespace PeepingHG2.View
{
	[RequireComponent(typeof(PPSpinePlayer))]
	public class PPSpineSfxBinder : MonoBehaviour
	{
		public enum TriggerMode
		{
			SpineEvent = 0,
			AnimationTime = 1
		}

		[Serializable]
		public class SliderVariant
		{
			[Tooltip("滑桿數值 >= 這個值才算落在區間內（含）。")]
			public float RangeStart;

			[Tooltip("滑桿數值 <= 這個值才算落在區間內（含）。")]
			public float RangeEnd = 100f;

			[Tooltip("落在這個區間時改播的 FMOD 音效。留空＝這個區間沿用節拍本身的音效。")]
			public EventReference Sfx;
		}

		[Serializable]
		public class SfxBeat
		{
			[Tooltip("此節拍的觸發方式。")]
			public TriggerMode Mode;

			[Tooltip("要播放的 FMOD 音效（例如 Flesh）。\n有填「依速度滑桿換音效」時，這個是預設音效：FreeH 中滑桿沒落在任何區間、或不在 FreeH 且動畫名稱沒有 Fast／Slow 時播；留空就不播。")]
			public EventReference Sfx;

			[Tooltip("依 FreeH 速度滑桿數值換音效（例如快／中／慢各錄一聲）。由上往下找第一個符合的區間，判斷方式與體位速度區間相同（含兩端）。\n不在 FreeH 時看動畫名稱：含 Fast 播最快的區間（起點最大）、含 Slow 播最慢的區間（起點最小）。\n留空＝永遠播上面的音效。")]
			public List<SliderVariant> SliderVariants = new List<SliderVariant>();

			[Tooltip("限定只在此動畫播放時觸發（例如 slow-loop）。\nAnimationTime 模式必填；SpineEvent 模式留空代表不限定哪個動畫。")]
			public string AnimationName = "";

			[Tooltip("此節拍對應哪個 Spine track（主動畫通常是 0）。")]
			public int TrackIndex;

			[Header("SpineEvent 模式")]
			[Tooltip("要比對的 Spine event 名稱（美術在 Spine 編輯器設定的那個）。")]
			public string SpineEventName = "";

			[Header("AnimationTime 模式")]
			[Tooltip("在動畫一個 loop 內的哪些秒數播放音效（可填多拍）。")]
			public List<float> BeatTimes = new List<float>();

			public const int AnyTrack = -1;

			[Header("篩選條件")]
			[Tooltip("要檢查的 Spine track。主動畫是 0，疊加動畫照清單順序是 1、2…；-1＝任一軌道在播就算。\n下面的動畫沒選時不會用到。")]
			public int FilterTrackIndex = 1;

			[Tooltip("觸發當下，檢查軌道正在播這個動畫才播這個節拍。留空＝不篩選。\n跟「限定動畫」不同：限定動畫看的是觸發這個節拍的動畫，這裡看的是指定軌道現在播什麼。")]
			public string FilterAnimationName = "";

			[Header("共用")]
			[Tooltip("最短重觸發間隔（秒）。用來吸收 mix 過場造成的重複觸發。")]
			public float MinInterval = 0.05f;

			[Tooltip("啟用後，最短間隔會隨播放速度等比放大（速度 2 倍 → 間隔 2 倍），\n避免 FreeH 滑桿拉到高速時每秒噴出大量音效。")]
			public bool ScaleMinIntervalWithSpeed;

			[Tooltip("放大後的間隔上限（秒），避免速度極高時幾乎聽不到聲音。0 = 不設上限。")]
			public float MaxScaledMinInterval = 0.2f;

			[Tooltip("啟用後，若此節拍上一次播放的音效還沒播完，這次觸發就略過（也不重置最短間隔）。\n適合長音效綁在短 loop 上（例如 8 秒喘息綁在 3 秒 loop）。\n注意：FMOD 端有 loop region 的 event 永遠不會結束，開了會只播一次。")]
			public bool SkipIfStillPlaying;

			[Tooltip("啟用後，主對話期間這個節拍壓低音量，讓位給配音（呻吟、喘氣等人聲勾這個；摩擦、體液聲不用勾）。\n什麼時候算「對話期間」、壓到多小聲看 game_design_config 的「HCG 音效讓位給對話」。\n還在播的會淡下去、不會被切斷；期間新觸發的照常播，音量一開始就是壓低的。")]
			public bool YieldToDialogue;

			[Tooltip("啟用後，同一個 CG 上有勾「播放時壓掉其他」的節拍開播時，這個節拍還在播的音效會被立刻停掉（不淡出）；\n而且只要那個壓制音效還在播，這個節拍的觸發一律不發聲。\n若這個節拍自己也勾了「播放時壓掉其他」，則以新的壓舊的為主：輪到它播時不會被擋，反而會把還在播的舊壓制音效停掉。")]
			public bool CanBeCulled;

			[Tooltip("啟用後，這個節拍開播時，同一個 CG 上其他勾了「可被壓掉」的節拍正在播的音效會立刻停掉（不淡出），\n在這個音效播完之前它們都不會發聲。\n只影響同一個 PPSpineSfxBinder；這次被「音效還在播就略過」擋掉、沒真的播出去時，不會壓別人。\n「讓路給對話」把它壓到完全聽不到（音量 0）時，不會壓沒勾讓路的節拍。\n注意：FMOD 端有 loop region 的 event 永遠不會結束，會一直壓著。")]
			public bool CullOthersOnPlay;
		}

		[SerializeField]
		private PPSpinePlayer m_Player;

		[SerializeField]
		private List<SfxBeat> m_Beats = new List<SfxBeat>();

		private readonly Dictionary<SfxBeat, float> m_LastSampleTime = new Dictionary<SfxBeat, float>();

		private readonly Dictionary<SfxBeat, float> m_LastPlayTime = new Dictionary<SfxBeat, float>();

		private readonly Dictionary<SfxBeat, List<EventInstance>> m_LiveInstances = new Dictionary<SfxBeat, List<EventInstance>>();

		private float m_YieldVolume = 1f;

		private float m_YieldHoldRemaining;

		private float? m_ScreenShareVolume;

		public float? SpeedSliderValue { get; set; }

		public void SetScreenShareVolume(float volume)
		{
			volume = Mathf.Clamp01(volume);
			if (m_ScreenShareVolume == volume)
			{
				return;
			}
			m_ScreenShareVolume = volume;
			foreach (KeyValuePair<SfxBeat, List<EventInstance>> liveInstance in m_LiveInstances)
			{
				ApplyVolume(liveInstance.Key, liveInstance.Value);
			}
		}

		private void Reset()
		{
			m_Player = GetComponent<PPSpinePlayer>();
		}

		private void Awake()
		{
			if (m_Player == null)
			{
				m_Player = GetComponent<PPSpinePlayer>();
			}
		}

		private void OnEnable()
		{
			if (m_Player != null)
			{
				m_Player.OnSpineEvent += HandleSpineEvent;
			}
			m_YieldHoldRemaining = 0f;
			m_YieldVolume = (IsYieldingToDialogue() ? GetYieldTargetVolume(GetDesignConfig()) : 1f);
		}

		private void OnDisable()
		{
			if (m_Player != null)
			{
				m_Player.OnSpineEvent -= HandleSpineEvent;
			}
			StopLiveSfxOnSwap();
			m_LiveInstances.Clear();
		}

		public void FadeOutAllSfx()
		{
			List<(EventInstance, float)> list = new List<(EventInstance, float)>();
			foreach (KeyValuePair<SfxBeat, List<EventInstance>> liveInstance in m_LiveInstances)
			{
				float beatVolume = GetBeatVolume(liveInstance.Key);
				foreach (EventInstance item in liveInstance.Value)
				{
					if (IsAlive(item))
					{
						list.Add((item, beatVolume));
					}
				}
			}
			m_LiveInstances.Clear();
			if (list.Count != 0)
			{
				PPGameDesignConfig designConfig = GetDesignConfig();
				float seconds = ((designConfig != null) ? designConfig.HcgSfxCloseFadeOutSeconds : 0.5f);
				FadeOutAndStop(list, seconds).Forget();
			}
		}

		private static async UniTaskVoid FadeOutAndStop(List<(EventInstance Instance, float Volume)> fading, float seconds)
		{
			for (float timer = 0f; timer < seconds; timer += Time.unscaledDeltaTime)
			{
				float num = 1f - timer / seconds;
				foreach (var (eventInstance, num2) in fading)
				{
					if (eventInstance.isValid())
					{
						eventInstance.setVolume(num2 * num);
					}
				}
				await UniTask.Yield();
			}
			foreach (var item2 in fading)
			{
				EventInstance item = item2.Instance;
				if (item.isValid())
				{
					item.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
				}
			}
		}

		private void HandleSpineEvent(TrackEntry entry, Spine.Event e)
		{
			string text = e?.Data?.Name;
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string text2 = entry?.Animation?.Name;
			foreach (SfxBeat beat in m_Beats)
			{
				if (beat.Mode == TriggerMode.SpineEvent && !(beat.SpineEventName != text) && (string.IsNullOrEmpty(beat.AnimationName) || !(beat.AnimationName != text2)))
				{
					TryPlay(beat, text2);
				}
			}
		}

		private void Update()
		{
			UpdateDialogueYield();
			if (m_Player == null)
			{
				return;
			}
			foreach (SfxBeat beat in m_Beats)
			{
				if (beat.Mode != TriggerMode.AnimationTime || beat.BeatTimes == null || beat.BeatTimes.Count == 0)
				{
					continue;
				}
				if (!m_Player.TryGetTrackPlayback(beat.TrackIndex, out var animationTime, out var duration) || duration <= 0f)
				{
					m_LastSampleTime[beat] = -1f;
					continue;
				}
				if (!string.IsNullOrEmpty(beat.AnimationName) && m_Player.GetAnimationNameOnTrack(beat.TrackIndex) != beat.AnimationName)
				{
					m_LastSampleTime[beat] = -1f;
					continue;
				}
				float num = (m_LastSampleTime.TryGetValue(beat, out var value) ? value : (-1f));
				if (num >= 0f)
				{
					foreach (float beatTime in beat.BeatTimes)
					{
						if (CrossedBeat(num, animationTime, beatTime))
						{
							TryPlay(beat, m_Player.GetAnimationNameOnTrack(beat.TrackIndex));
							break;
						}
					}
				}
				m_LastSampleTime[beat] = animationTime;
			}
		}

		private static bool CrossedBeat(float last, float now, float beat)
		{
			if (now >= last)
			{
				if (beat > last)
				{
					return beat <= now;
				}
				return false;
			}
			if (!(beat > last))
			{
				return beat <= now;
			}
			return true;
		}

		private void TryPlay(SfxBeat beat, string animName)
		{
			if (!PassesFilter(beat))
			{
				return;
			}
			EventReference eventReference = ResolveSfx(beat, animName);
			if (eventReference.IsNull || (beat.SkipIfStillPlaying && IsStillPlaying(beat)) || IsBlockedByCuller(beat))
			{
				return;
			}
			float unscaledTime = Time.unscaledTime;
			if (m_LastPlayTime.TryGetValue(beat, out var value) && unscaledTime - value < GetMinInterval(beat))
			{
				return;
			}
			m_LastPlayTime[beat] = unscaledTime;
			PPAudioManager audioManager = GetAudioManager();
			if (audioManager == null)
			{
				return;
			}
			try
			{
				EventInstance instance = audioManager.CreateAudio(eventReference);
				if (instance.isValid())
				{
					instance.setVolume(GetBeatVolume(beat));
					instance.start();
					instance.release();
					TrackInstance(beat, instance);
					if (beat.CullOthersOnPlay)
					{
						CullOthers(beat);
					}
				}
			}
			catch (EventNotFoundException)
			{
				PPLog.Warning($"[PPSpineSfxBinder] {name} 找不到 FMOD event（{eventReference}），這次不播。" + " 請確認對應的 bank 已載入、且 FMOD Studio 有 build 過。", this);
			}
		}

		private bool PassesFilter(SfxBeat beat)
		{
			if (string.IsNullOrEmpty(beat.FilterAnimationName))
			{
				return true;
			}
			if (m_Player == null)
			{
				return false;
			}
			if (beat.FilterTrackIndex != -1)
			{
				if (beat.FilterTrackIndex >= 0)
				{
					return m_Player.GetAnimationNameOnTrack(beat.FilterTrackIndex) == beat.FilterAnimationName;
				}
				return false;
			}
			for (int i = 0; i < m_Player.TrackCount; i++)
			{
				if (m_Player.GetAnimationNameOnTrack(i) == beat.FilterAnimationName)
				{
					return true;
				}
			}
			return false;
		}

		private EventReference ResolveSfx(SfxBeat beat, string animName)
		{
			if (beat.SliderVariants == null || beat.SliderVariants.Count == 0)
			{
				return beat.Sfx;
			}
			if (!SpeedSliderValue.HasValue)
			{
				return ResolveSfxByAnimationName(beat, animName);
			}
			float value = SpeedSliderValue.Value;
			foreach (SliderVariant sliderVariant in beat.SliderVariants)
			{
				if (sliderVariant != null && !sliderVariant.Sfx.IsNull && value >= sliderVariant.RangeStart && value <= sliderVariant.RangeEnd)
				{
					return sliderVariant.Sfx;
				}
			}
			return beat.Sfx;
		}

		private static EventReference ResolveSfxByAnimationName(SfxBeat beat, string animName)
		{
			if (string.IsNullOrEmpty(animName))
			{
				return beat.Sfx;
			}
			bool flag = animName.IndexOf("Fast", StringComparison.OrdinalIgnoreCase) >= 0;
			bool flag2 = animName.IndexOf("Slow", StringComparison.OrdinalIgnoreCase) >= 0;
			if (flag == flag2)
			{
				return beat.Sfx;
			}
			SliderVariant sliderVariant = null;
			foreach (SliderVariant sliderVariant2 in beat.SliderVariants)
			{
				if (sliderVariant2 != null && (sliderVariant == null || (flag ? (sliderVariant2.RangeStart > sliderVariant.RangeStart) : (sliderVariant2.RangeStart < sliderVariant.RangeStart))))
				{
					sliderVariant = sliderVariant2;
				}
			}
			if (sliderVariant != null && !sliderVariant.Sfx.IsNull)
			{
				return sliderVariant.Sfx;
			}
			return beat.Sfx;
		}

		private static bool StopsOnSwap(SfxBeat beat)
		{
			if (!beat.SkipIfStillPlaying && !beat.YieldToDialogue && !beat.CanBeCulled)
			{
				return beat.CullOthersOnPlay;
			}
			return true;
		}

		private void TrackInstance(SfxBeat beat, EventInstance instance)
		{
			if (!m_LiveInstances.TryGetValue(beat, out var value))
			{
				value = new List<EventInstance>();
				m_LiveInstances[beat] = value;
			}
			for (int num = value.Count - 1; num >= 0; num--)
			{
				if (!IsAlive(value[num]))
				{
					value.RemoveAt(num);
				}
			}
			value.Add(instance);
		}

		private bool IsStillPlaying(SfxBeat beat)
		{
			if (!m_LiveInstances.TryGetValue(beat, out var value))
			{
				return false;
			}
			foreach (EventInstance item in value)
			{
				if (IsAlive(item))
				{
					return true;
				}
			}
			return false;
		}

		private static bool IsAlive(EventInstance instance)
		{
			if (!instance.isValid())
			{
				return false;
			}
			instance.getPlaybackState(out var state);
			return state != PLAYBACK_STATE.STOPPED;
		}

		private bool IsBlockedByCuller(SfxBeat beat)
		{
			if (!beat.CanBeCulled)
			{
				return false;
			}
			foreach (SfxBeat beat2 in m_Beats)
			{
				if (beat2 != beat && beat2.CullOthersOnPlay && (!beat.CullOthersOnPlay || !beat2.CanBeCulled) && !IsTooQuietToCull(beat2, beat) && IsStillPlaying(beat2))
				{
					return true;
				}
			}
			return false;
		}

		private bool IsTooQuietToCull(SfxBeat culler, SfxBeat target)
		{
			if (culler.YieldToDialogue && !target.YieldToDialogue)
			{
				return m_YieldVolume <= 0f;
			}
			return false;
		}

		private void CullOthers(SfxBeat culler)
		{
			foreach (SfxBeat beat in m_Beats)
			{
				if (beat == culler || !beat.CanBeCulled || IsTooQuietToCull(culler, beat) || !m_LiveInstances.TryGetValue(beat, out var value))
				{
					continue;
				}
				foreach (EventInstance item in value)
				{
					if (item.isValid())
					{
						item.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
					}
				}
				value.Clear();
			}
		}

		private void UpdateDialogueYield()
		{
			PPGameDesignConfig designConfig = GetDesignConfig();
			float yieldTargetVolume = GetYieldTargetVolume(designConfig);
			float num = yieldTargetVolume;
			if (IsYieldingToDialogue())
			{
				m_YieldHoldRemaining = ((designConfig != null) ? designConfig.HcgSfxDialogueHoldSeconds : 0.3f);
			}
			else if (m_YieldHoldRemaining > 0f)
			{
				m_YieldHoldRemaining -= Time.unscaledDeltaTime;
			}
			else
			{
				num = 1f;
			}
			if (m_YieldVolume != num)
			{
				float num2;
				if (num < m_YieldVolume)
				{
					num2 = ((designConfig != null) ? designConfig.HcgSfxDialogueFadeOutSeconds : 0.15f);
				}
				else
				{
					num2 = ((designConfig != null) ? designConfig.HcgSfxDialogueFadeInSeconds : 0.6f);
				}
				float num3 = 1f - yieldTargetVolume;
				m_YieldVolume = ((num2 <= 0f || num3 <= 0f) ? num : Mathf.MoveTowards(m_YieldVolume, num, num3 * Time.unscaledDeltaTime / num2));
				ApplyYieldVolume();
			}
		}

		private void ApplyYieldVolume()
		{
			foreach (KeyValuePair<SfxBeat, List<EventInstance>> liveInstance in m_LiveInstances)
			{
				if (liveInstance.Key.YieldToDialogue)
				{
					ApplyVolume(liveInstance.Key, liveInstance.Value);
				}
			}
		}

		private float GetBeatVolume(SfxBeat beat)
		{
			return (m_ScreenShareVolume ?? 1f) * (beat.YieldToDialogue ? m_YieldVolume : 1f);
		}

		private void ApplyVolume(SfxBeat beat, List<EventInstance> instances)
		{
			float beatVolume = GetBeatVolume(beat);
			foreach (EventInstance instance in instances)
			{
				if (instance.isValid())
				{
					instance.setVolume(beatVolume);
				}
			}
		}

		private void StopLiveSfxOnSwap()
		{
			foreach (KeyValuePair<SfxBeat, List<EventInstance>> liveInstance in m_LiveInstances)
			{
				if (!StopsOnSwap(liveInstance.Key))
				{
					continue;
				}
				foreach (EventInstance item in liveInstance.Value)
				{
					if (item.isValid())
					{
						item.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
					}
				}
			}
		}

		private static float GetYieldTargetVolume(PPGameDesignConfig config)
		{
			return Mathf.Clamp01(((config != null) ? config.HcgSfxDialogueVolumePercent : 25f) / 100f);
		}

		private static bool IsYieldingToDialogue()
		{
			PPGameDesignConfig designConfig = GetDesignConfig();
			return ((!(designConfig != null)) ? PPHcgSfxDialogueMuteMode.WhileDialogueUIShown : designConfig.HcgSfxDialogueMuteMode) switch
			{
				PPHcgSfxDialogueMuteMode.WhileDialogueUIShown => ((Singleton<PPCoreApplication>.Instance != null) ? Singleton<PPCoreApplication>.Instance.DialogueService : null)?.IsShowingDialogueUI() ?? false, 
				PPHcgSfxDialogueMuteMode.WhileVoicePlaying => GetAudioManager()?.IsDialogueVoicePlaying ?? false, 
				_ => false, 
			};
		}

		private static PPGameDesignConfig GetDesignConfig()
		{
			if (Singleton<PPSceneFinder>.Instance != null)
			{
				return Singleton<PPSceneFinder>.Instance.DesignConfig;
			}
			if (Singleton<PPGalleryApplication>.Instance != null)
			{
				return Singleton<PPGalleryApplication>.Instance.DesignConfig;
			}
			return null;
		}

		private static PPAudioManager GetAudioManager()
		{
			if (Singleton<PPMainApplication>.Instance != null)
			{
				return Singleton<PPMainApplication>.Instance.AudioManager;
			}
			if (Singleton<PPGalleryApplication>.Instance != null)
			{
				return Singleton<PPGalleryApplication>.Instance.AudioManager;
			}
			return null;
		}

		private float GetMinInterval(SfxBeat beat)
		{
			if (!beat.ScaleMinIntervalWithSpeed || beat.MinInterval <= 0f)
			{
				return beat.MinInterval;
			}
			float num = ((m_Player != null) ? m_Player.GetTrackSpeed(beat.TrackIndex) : 1f);
			if (num <= 1f)
			{
				return beat.MinInterval;
			}
			float num2 = beat.MinInterval * num;
			if (beat.MaxScaledMinInterval > 0f)
			{
				num2 = Mathf.Min(num2, beat.MaxScaledMinInterval);
			}
			return num2;
		}
	}
}
