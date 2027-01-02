using FMODUnity;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.Serialization;

namespace PeepingHG2.View
{
	public class PPSceneMusicView : MonoBehaviour
	{
		[FormerlySerializedAs("m_TitleMusic")]
		[SerializeField]
		private EventReference m_Music;

		[SerializeField]
		private float m_FadeOutDuration = 0.5f;

		private PPAudioManager m_AudioManager;

		private void Start()
		{
			if (StudioListener.ListenerCount <= 0 && UnityEngine.Camera.main != null && UnityEngine.Camera.main.GetComponent<StudioListener>() == null)
			{
				UnityEngine.Camera.main.gameObject.AddComponent<StudioListener>();
				Debug.Log("[FMOD-IOS] Added StudioListener to Camera.main in " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
			}
			if (!m_Music.IsNull)
			{
				Debug.Log("[FMOD-IOS] PPSceneMusicView.Start guid=" + m_Music.Guid);
				m_AudioManager = PPAudioManager.Create();
				m_AudioManager.PlayMusic(m_Music);
			}
			else
			{
				Debug.LogError("[FMOD-IOS] PPSceneMusicView.Start: m_Music.IsNull!");
			}
		}

		private void OnDestroy()
		{
			m_AudioManager?.StopMusic(m_FadeOutDuration);
			m_AudioManager = null;
		}
	}
}
