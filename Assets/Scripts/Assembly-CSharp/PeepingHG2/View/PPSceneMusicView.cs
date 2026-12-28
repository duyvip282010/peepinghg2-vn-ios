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
			if (!m_Music.IsNull)
			{
				m_AudioManager = PPAudioManager.Create();
				m_AudioManager.PlayMusic(m_Music);
			}
		}

		private void OnDestroy()
		{
			m_AudioManager?.StopMusic(m_FadeOutDuration);
			m_AudioManager = null;
		}
	}
}
