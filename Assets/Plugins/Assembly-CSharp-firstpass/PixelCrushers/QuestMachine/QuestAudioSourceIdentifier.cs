using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestAudioSourceIdentifier
	{
		[Tooltip("How to identify the audio source.")]
		[SerializeField]
		private QuestAudioSourceIdentifierType m_type;

		[Tooltip("Tag or GameObject name.")]
		[SerializeField]
		private string m_id = string.Empty;

		public QuestAudioSourceIdentifierType type
		{
			get
			{
				return m_type;
			}
			set
			{
				m_type = value;
			}
		}

		public string id
		{
			get
			{
				return m_id;
			}
			set
			{
				m_id = value;
			}
		}

		public void PlayOneShot(AudioClip audioClip)
		{
			AudioSource audioSource = FindAudioSource();
			if (!(audioSource == null))
			{
				audioSource.PlayOneShot(audioClip);
			}
		}

		public void Play(AudioClip audioClip)
		{
			AudioSource audioSource = FindAudioSource();
			if (!(audioSource == null))
			{
				audioSource.clip = audioClip;
				audioSource.Play();
			}
		}

		public AudioSource FindAudioSource()
		{
			GameObject gameObject = FindAudioSourceGameObject();
			if (gameObject == null)
			{
				return null;
			}
			AudioSource audioSource = gameObject.GetComponent<AudioSource>();
			if (audioSource == null)
			{
				audioSource = gameObject.AddComponent<AudioSource>();
				audioSource.playOnAwake = false;
				audioSource.loop = false;
			}
			return audioSource;
		}

		private GameObject FindAudioSourceGameObject()
		{
			switch (type)
			{
			default:
				if (!(Camera.main != null))
				{
					return null;
				}
				return Camera.main.gameObject;
			case QuestAudioSourceIdentifierType.QuestMachine:
				if (!(QuestMachineConfiguration.instance != null))
				{
					return null;
				}
				return QuestMachineConfiguration.instance.gameObject;
			case QuestAudioSourceIdentifierType.GameObjectWithTag:
				return GameObject.FindGameObjectWithTag(id);
			case QuestAudioSourceIdentifierType.GameObjectWithName:
				return GameObject.Find(id);
			}
		}
	}
}
