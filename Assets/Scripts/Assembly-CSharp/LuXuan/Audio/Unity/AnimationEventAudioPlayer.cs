using System;
using System.Collections.Generic;
using Common.Utilities;
using FMOD.Studio;
using FMODUnity;
using PeepingHG2.Character;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using PeepingHG2.View;
using UnityEngine;

namespace LuXuan.Audio.Unity
{
	public class AnimationEventAudioPlayer : MonoBehaviour
	{
		[Serializable]
		public class Settings
		{
			[Tooltip("設置於 Animation Event 中，供於判斷要用哪個音訊。")]
			public string ID = "";

			[Tooltip("要作用的音訊（舊系統）。有設定下面的 FMOD 音效時不會用到。")]
			[ParamLabel("舊版音訊")]
			public LAudioPool audio;

			[Tooltip("要播放的 FMOD 音效。有設定時會優先於上面的舊版音訊。")]
			[ParamLabel("FMOD 音效")]
			public EventReference SfxRef;

			[Tooltip("與上一次播放的最小間隔（秒，unscaled）。迴圈動畫或物件池重播時用來去抖，0 為不限制。")]
			[ParamLabel("最小間隔（秒）")]
			public float MinInterval = 0.05f;

			[Tooltip("還在播放就略過：上一次由這個 ID 播出的 FMOD 音效還沒播完時，這次觸發直接略過（不疊音、不打斷）。\n給「音檔比動畫一圈還長」的迴圈動畫用。只對 FMOD 音效有效。\n註：FMOD event 若有 loop region（不會自己停），勾了之後只會播第一次。")]
			[ParamLabel("還在播放就略過")]
			public bool SkipIfPlaying;

			[Tooltip("同步動畫速度：音效播放速度＝同物件 Animator 目前的實際播放速度（Animator.speed × state 速度）。\n播放中動畫變速也會即時跟上，動畫暫停（速度 0）時音效一起停住。\n音檔請照 1 倍速動畫的長度製作。用的是 FMOD pitch，像錄音帶變速一樣音高會一起變。只對 FMOD 音效有效。")]
			[ParamLabel("同步動畫速度")]
			public bool FollowAnimatorSpeed;
		}

		[Tooltip("勾選後停用這個播放器：動畫事件呼叫 PlayAudio 時直接略過，不會發出任何聲音。")]
		[ParamLabel("停用音效")]
		[SerializeField]
		protected bool disableAudio;

		[Tooltip("只在指定的空間播放（例如陽台的水管）。\n留 None 表示不限制。\n註：切換空間只是移動鏡頭，物件與動畫都還在跑，所以循環動畫的音效需要靠這個欄位擋掉。")]
		[ParamLabel("限定地點")]
		[SerializeField]
		protected PPLocationType limitedLocation;

		[Tooltip("勾選後，錨點不在主攝影機畫面內就不出聲。\n切換地點、開監視器、從別的房間偷看，都以畫面為準（比「限定地點」準：站在隔壁房間看得到也會出聲）。\nCG／HCG 開著時一律視為不在畫面中。\n播放途中離開畫面、開啟 CG、或回到電腦桌面，正在播的音效也會停掉（等下一次動畫事件才再出聲）。\n給場景裡的角色用；UI 上的（例：畫廊動圖）不受影響。")]
		[ParamLabel("只在畫面內播放")]
		[SerializeField]
		protected bool onlyWhenOnScreen;

		[Tooltip("判斷在不在畫面內用的點。留空＝這個物件自己的位置（角色通常在腳底）。")]
		[ParamLabel("畫面判斷錨點")]
		[SerializeField]
		protected Transform screenAnchor;

		[Tooltip("邊緣寬限（世界單位，32px＝1）。錨點在畫面外、但離畫面邊緣不超過這個距離，仍算在畫面內，\n避免角色露出一半卻沒聲音。")]
		[ParamLabel("邊緣寬限")]
		[SerializeField]
		protected float screenMargin = 1f;

		[Tooltip("勾選後，音量依主角到這個物件的距離淡入淡出，走近才聽得到。不勾＝原本的行為（音量固定）。\n播放中主角走動也會即時跟著變（約 0.3 秒內平滑過去）。\n開監視器時主角人在別處，改成不看距離、也不看「限定地點」——監視器拍得到（勾了「只在畫面內播放」時）就聽得到。\n只對 FMOD 音效有效。選到物件時 Scene 視窗會畫出範圍：綠圈內全音量、黃圈外無聲。")]
		[ParamLabel("依距離調整音量")]
		[SerializeField]
		protected bool fadeByDistance;

		[Tooltip("主角在這個距離內，音量 = 1（世界單位，32px＝1）。")]
		[ParamLabel("全音量距離")]
		[SerializeField]
		[Min(0f)]
		protected float fullVolumeDistance = 3f;

		[Tooltip("主角超過這個距離，音量 = 0（世界單位，32px＝1）。中間是平方曲線，前段掉得快、尾段慢慢收。")]
		[ParamLabel("無聲距離")]
		[SerializeField]
		[Min(0f)]
		protected float silentDistance = 9f;

		[Tooltip("要播放的音訊設定。")]
		[SerializeField]
		protected List<Settings> settings;

		private Dictionary<string, Settings> _fmodSfxs;

		private readonly Dictionary<string, float> _lastPlayTimes = new Dictionary<string, float>();

		private readonly Dictionary<string, EventInstance> _trackedInstances = new Dictionary<string, EventInstance>();

		private readonly List<EventInstance> _speedFollowingInstances = new List<EventInstance>();

		private readonly List<EventInstance> _liveInstances = new List<EventInstance>();

		private Animator _animator;

		private const float StopExtraMargin = 2f;

		private const float DistanceVolumeSmoothTime = 0.3f;

		private float _distanceVolume = 1f;

		protected LAudioPlayer AudioPlayer { get; private set; }

		private static bool IsViewingMonitor
		{
			get
			{
				if (Singleton<PPMainApplication>.Instance != null)
				{
					return Singleton<PPMainApplication>.Instance.IsMonitorActive;
				}
				return false;
			}
		}

		protected void Awake()
		{
			AudioPlayer = new LAudioPlayer(CreateAudios());
			_fmodSfxs = CreateFmodSfxs();
		}

		protected void OnDisable()
		{
			StopLiveSfx();
		}

		protected void OnDestroy()
		{
			AudioPlayer?.Dispose();
		}

		protected virtual Dictionary<string, IAudio> CreateAudios()
		{
			Dictionary<string, IAudio> dictionary = new Dictionary<string, IAudio>();
			if (settings == null)
			{
				return dictionary;
			}
			foreach (Settings setting in settings)
			{
				dictionary.Add(setting.ID, setting.audio);
			}
			return dictionary;
		}

		private Dictionary<string, Settings> CreateFmodSfxs()
		{
			Dictionary<string, Settings> dictionary = new Dictionary<string, Settings>();
			if (settings == null)
			{
				return dictionary;
			}
			foreach (Settings setting in settings)
			{
				if (setting.ID != null)
				{
					if (dictionary.ContainsKey(setting.ID))
					{
						PPLog.Warning("[AnimationEventAudioPlayer] " + name + " 上有重複的音訊 ID「" + setting.ID + "」，只會使用第一筆。");
					}
					else
					{
						dictionary.Add(setting.ID, setting);
					}
				}
			}
			return dictionary;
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
			if (value.SfxRef.IsNull)
			{
				return false;
			}
			float unscaledTime = Time.unscaledTime;
			if (value.MinInterval > 0f && _lastPlayTimes.TryGetValue(key, out var value2) && unscaledTime - value2 < value.MinInterval)
			{
				return true;
			}
			if (value.SkipIfPlaying && IsStillPlaying(key))
			{
				return true;
			}
			_lastPlayTimes[key] = unscaledTime;
			if (!value.SkipIfPlaying && !value.FollowAnimatorSpeed && !onlyWhenOnScreen && !fadeByDistance)
			{
				RuntimeManager.PlayOneShot(value.SfxRef);
				return true;
			}
			float pitch = (value.FollowAnimatorSpeed ? GetAnimatorPlaybackSpeed() : 1f);
			EventInstance item = PlayTracked(key, value.SfxRef, pitch);
			if (value.FollowAnimatorSpeed && item.isValid())
			{
				_speedFollowingInstances.Add(item);
			}
			return true;
		}

		protected void LateUpdate()
		{
			if (_liveInstances.Count == 0)
			{
				return;
			}
			for (int num = _liveInstances.Count - 1; num >= 0; num--)
			{
				if (!_liveInstances[num].isValid())
				{
					_liveInstances.RemoveAt(num);
				}
			}
			if (_liveInstances.Count == 0)
			{
				_speedFollowingInstances.Clear();
				return;
			}
			if (!IsAudible(screenMargin + 2f))
			{
				StopLiveSfx();
				return;
			}
			if (fadeByDistance)
			{
				UpdateDistanceVolume();
			}
			if (_speedFollowingInstances.Count == 0)
			{
				return;
			}
			float animatorPlaybackSpeed = GetAnimatorPlaybackSpeed();
			for (int num2 = _speedFollowingInstances.Count - 1; num2 >= 0; num2--)
			{
				EventInstance eventInstance = _speedFollowingInstances[num2];
				if (!eventInstance.isValid())
				{
					_speedFollowingInstances.RemoveAt(num2);
				}
				else
				{
					eventInstance.setPitch(animatorPlaybackSpeed);
				}
			}
		}

		private float GetAnimatorPlaybackSpeed()
		{
			if (_animator == null)
			{
				_animator = GetComponent<Animator>();
			}
			if (_animator == null || !_animator.isInitialized)
			{
				return 1f;
			}
			AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
			return Mathf.Max(0f, _animator.speed * currentAnimatorStateInfo.speed * currentAnimatorStateInfo.speedMultiplier);
		}

		private bool IsStillPlaying(string key)
		{
			if (!_trackedInstances.TryGetValue(key, out var value))
			{
				return false;
			}
			if (!value.isValid())
			{
				return false;
			}
			value.getPlaybackState(out var state);
			return state != PLAYBACK_STATE.STOPPED;
		}

		private EventInstance PlayTracked(string key, EventReference eventRef, float pitch)
		{
			EventInstance eventInstance;
			try
			{
				eventInstance = RuntimeManager.CreateInstance(eventRef);
			}
			catch (EventNotFoundException ex)
			{
				PPLog.Warning("[AnimationEventAudioPlayer] " + name + " 找不到 FMOD event「" + key + "」：" + ex.Message);
				return default;
			}
			eventInstance.set3DAttributes(Vector3.zero.To3DAttributes());
			eventInstance.setPitch(pitch);
			if (fadeByDistance)
			{
				if (_liveInstances.Count == 0)
				{
					_distanceVolume = EvaluateDistanceVolume();
				}
				eventInstance.setVolume(_distanceVolume);
			}
			eventInstance.start();
			eventInstance.release();
			_trackedInstances[key] = eventInstance;
			_liveInstances.Add(eventInstance);
			return eventInstance;
		}

		public void StopLiveSfx()
		{
			foreach (EventInstance liveInstance in _liveInstances)
			{
				if (liveInstance.isValid())
				{
					liveInstance.stop(global::FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
				}
			}
			_liveInstances.Clear();
			_speedFollowingInstances.Clear();
			_trackedInstances.Clear();
		}

		public void PlayAudio(string key)
		{
			if (!disableAudio && Application.isPlaying && IsAudible(screenMargin) && !TryPlayFmodSfx(key))
			{
				AudioPlayer.Play(key);
			}
		}

		private bool IsAudible(float margin)
		{
			if (IsGameplayNotReady())
			{
				return false;
			}
			if (!IsInLimitedLocation())
			{
				return false;
			}
			if (onlyWhenOnScreen)
			{
				if (!PPScreenVisibility.IsWorldVisible())
				{
					return false;
				}
				if (!PPScreenVisibility.IsOnScreen((screenAnchor != null) ? screenAnchor : transform, margin))
				{
					return false;
				}
			}
			return true;
		}

		private static bool IsGameplayNotReady()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance == null)
			{
				return false;
			}
			if (instance.GameManager != null)
			{
				return instance.GameManager.GameModel == null;
			}
			return true;
		}

		private bool IsInLimitedLocation()
		{
			if (limitedLocation == PPLocationType.None)
			{
				return true;
			}
			if (fadeByDistance && IsViewingMonitor)
			{
				return true;
			}
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance == null || instance.GameManager == null || instance.GameManager.GameModel == null)
			{
				return true;
			}
			return instance.GameManager.GameModel.CurrentLocationType == limitedLocation;
		}

		private void UpdateDistanceVolume()
		{
			float num = Mathf.MoveTowards(_distanceVolume, EvaluateDistanceVolume(), Time.unscaledDeltaTime / 0.3f);
			if (Mathf.Approximately(num, _distanceVolume))
			{
				return;
			}
			_distanceVolume = num;
			foreach (EventInstance liveInstance in _liveInstances)
			{
				if (liveInstance.isValid())
				{
					liveInstance.setVolume(num);
				}
			}
		}

		private float EvaluateDistanceVolume()
		{
			if (IsViewingMonitor)
			{
				return 1f;
			}
			PPSceneFinder instance = Singleton<PPSceneFinder>.Instance;
			CharacterView_Protagonist characterView_Protagonist = ((instance != null) ? instance.PlayerView : null);
			if (characterView_Protagonist == null)
			{
				return 1f;
			}
			return DistanceToVolume(Vector2.Distance(characterView_Protagonist.transform.position, transform.position));
		}

		private float DistanceToVolume(float distance)
		{
			if (distance <= fullVolumeDistance)
			{
				return 1f;
			}
			if (distance >= silentDistance)
			{
				return 0f;
			}
			float num = 1f - Mathf.InverseLerp(fullVolumeDistance, silentDistance, distance);
			return num * num;
		}

		public void StopAudio(string key)
		{
			AudioPlayer.Stop(key);
		}

		public void StopAllAudio()
		{
			AudioPlayer.StopAll();
			StopLiveSfx();
		}

		public void PauseAudio(string key)
		{
			AudioPlayer.Pause(key);
		}

		public void ResumeAudio(string key)
		{
			AudioPlayer.Resume(key);
		}

		public void ReleaseAudio(string key)
		{
			AudioPlayer.Release(key);
		}
	}
}
