using Common.Utilities;
using FMOD.Studio;
using FMODUnity;
using PeepingHG2.Character;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPFmodOneShotOnEnable : MonoBehaviour
	{
		[SerializeField]
		private EventReference m_EventRef;

		[Tooltip("勾選後為循環模式：OnEnable 開始播放、OnDisable 停止（FMOD event 本身需為 loop）")]
		[SerializeField]
		private bool m_IsLoop;

		[Tooltip("只在玩家位於此地點時出聲。None = 不限制。\n同一個 scene 裡其他地點的環境 prefab 仍是 active 的，靠這個閘門避免人不在陽台卻聽到噴灑聲。\nLoop 模式：不在該地點時 setPaused，回來時接著播；一次性：不在該地點就不播。")]
		[SerializeField]
		private PPLocationType m_LimitedLocation;

		[Tooltip("勾選後，錨點不在主攝影機畫面內就不出聲（切地點、監視器、從別的房間偷看都以畫面為準）。CG／HCG 開著時一律視為不在畫面中。\nLoop 模式：每幀檢查，離開畫面 setPaused、回到畫面接著播；一次性：不在畫面內就不播。\n可以和「限定地點」一起用，兩個都成立才出聲。")]
		[SerializeField]
		private bool m_OnlyWhenOnScreen;

		[Tooltip("判斷在不在畫面內用的點。留空＝這個物件自己的位置。")]
		[SerializeField]
		private Transform m_ScreenAnchor;

		[Tooltip("邊緣寬限（世界單位，32px＝1）。錨點在畫面外、但離畫面邊緣不超過這個距離，仍算在畫面內。")]
		[SerializeField]
		private float m_ScreenMargin = 1f;

		[Header("距離衰減（選填，只對 Loop 模式有效）")]
		[Tooltip("勾選後，音量依主角到這個物件的距離淡入淡出，走近才聽得到（例：睡覺的呼吸聲）。\n開監視器時主角人在別處，改成不看距離、也不看「限定地點」，只看「只在畫面內播放」——監視器拍得到就聽得到。")]
		[SerializeField]
		private bool m_FadeByDistance;

		[Tooltip("主角在這個距離內，音量 = 1（世界單位，32px＝1）")]
		[SerializeField]
		[Min(0f)]
		private float m_FullVolumeDistance = 3f;

		[Tooltip("主角超過這個距離，音量 = 0")]
		[SerializeField]
		[Min(0f)]
		private float m_SilentDistance = 9f;

		private const float k_VolumeSmoothTime = 0.3f;

		private EventInstance m_Instance;

		private float m_Volume = 1f;

		private bool m_IsPaused;

		private PPGameModel m_SubscribedGameModel;

		private PPAudioManager AudioManager
		{
			get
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
		}

		private PPGameModel GameModel
		{
			get
			{
				PPMainApplication instance = Singleton<PPMainApplication>.Instance;
				if (instance == null || instance.GameManager == null)
				{
					return null;
				}
				return instance.GameManager.GameModel;
			}
		}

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

		private void OnEnable()
		{
			if (m_EventRef.IsNull)
			{
				return;
			}
			PPAudioManager audioManager = AudioManager;
			if (audioManager == null)
			{
				return;
			}
			if (m_IsLoop)
			{
				m_Instance = audioManager.CreateAudio(m_EventRef);
				if (m_Instance.isValid())
				{
					m_IsPaused = !ShouldBeAudible();
					m_Instance.setPaused(m_IsPaused);
					if (m_FadeByDistance)
					{
						m_Volume = EvaluateDistanceVolume();
						m_Instance.setVolume(m_Volume);
					}
					m_Instance.start();
					SubscribeLocationChanged();
				}
			}
			else if (ShouldBeAudible())
			{
				audioManager.PlayOneShot(m_EventRef);
			}
		}

		private void Update()
		{
			if (m_IsLoop && m_Instance.isValid())
			{
				if (m_OnlyWhenOnScreen || m_FadeByDistance)
				{
					UpdatePaused();
				}
				if (m_FadeByDistance)
				{
					UpdateDistanceVolume();
				}
			}
		}

		private void OnDisable()
		{
			UnsubscribeLocationChanged();
			if (m_Instance.isValid())
			{
				m_Instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
				m_Instance.release();
				m_Instance.clearHandle();
			}
		}

		public void PlayOneShot()
		{
			if (!m_EventRef.IsNull && ShouldBeAudible())
			{
				AudioManager?.PlayOneShot(m_EventRef);
			}
		}

		private void SubscribeLocationChanged()
		{
			if (m_LimitedLocation != PPLocationType.None)
			{
				PPGameModel gameModel = GameModel;
				if (gameModel != null)
				{
					m_SubscribedGameModel = gameModel;
					m_SubscribedGameModel.OnLocationChanged += HandleLocationChanged;
				}
			}
		}

		private void UnsubscribeLocationChanged()
		{
			if (m_SubscribedGameModel != null)
			{
				m_SubscribedGameModel.OnLocationChanged -= HandleLocationChanged;
				m_SubscribedGameModel = null;
			}
		}

		private void HandleLocationChanged()
		{
			if (m_Instance.isValid())
			{
				UpdatePaused();
			}
		}

		private void UpdatePaused()
		{
			bool flag = !ShouldBeAudible();
			if (flag != m_IsPaused)
			{
				m_IsPaused = flag;
				m_Instance.setPaused(flag);
			}
		}

		private bool ShouldBeAudible()
		{
			if (!IsInLimitedLocation())
			{
				return false;
			}
			if (m_OnlyWhenOnScreen && !PPScreenVisibility.IsOnScreen((m_ScreenAnchor != null) ? m_ScreenAnchor : transform, m_ScreenMargin))
			{
				return false;
			}
			return true;
		}

		private bool IsInLimitedLocation()
		{
			if (m_LimitedLocation == PPLocationType.None)
			{
				return true;
			}
			if (m_FadeByDistance && IsViewingMonitor)
			{
				return true;
			}
			PPGameModel gameModel = GameModel;
			if (gameModel == null)
			{
				return true;
			}
			return gameModel.CurrentLocationType == m_LimitedLocation;
		}

		private void UpdateDistanceVolume()
		{
			float num = Mathf.MoveTowards(m_Volume, EvaluateDistanceVolume(), Time.unscaledDeltaTime / 0.3f);
			if (!Mathf.Approximately(num, m_Volume))
			{
				m_Volume = num;
				m_Instance.setVolume(num);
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
			if (distance <= m_FullVolumeDistance)
			{
				return 1f;
			}
			if (distance >= m_SilentDistance)
			{
				return 0f;
			}
			float num = 1f - Mathf.InverseLerp(m_FullVolumeDistance, m_SilentDistance, distance);
			return num * num;
		}
	}
}
