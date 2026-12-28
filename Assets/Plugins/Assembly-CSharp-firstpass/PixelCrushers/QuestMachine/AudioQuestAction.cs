using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class AudioQuestAction : QuestAction
	{
		[Tooltip("Audio clip to play.")]
		[SerializeField]
		private AudioClip m_audioClip;

		[Tooltip("Audio source to use.")]
		[SerializeField]
		private QuestAudioSourceIdentifier m_useAudioSourceOn = new QuestAudioSourceIdentifier();

		[Tooltip("If an audio clip is currently-playing on audio source, interrupt it. Otherwise play in addition.")]
		[SerializeField]
		private bool m_interruptPreviousClip;

		[HideInInspector]
		[SerializeField]
		private string m_audioNameProxy;

		public AudioClip audioClip
		{
			get
			{
				return m_audioClip;
			}
			set
			{
				m_audioClip = value;
			}
		}

		public QuestAudioSourceIdentifier useAudioSourceOn
		{
			get
			{
				return m_useAudioSourceOn;
			}
			set
			{
				m_useAudioSourceOn = value;
			}
		}

		public bool interruptPreviousClip
		{
			get
			{
				return m_interruptPreviousClip;
			}
			set
			{
				m_interruptPreviousClip = value;
			}
		}

		public override string GetEditorName()
		{
			if (!(m_audioClip == null))
			{
				return "Audio: " + audioClip.name;
			}
			return "Audio";
		}

		public override void Execute()
		{
			if (!(audioClip == null) && useAudioSourceOn != null)
			{
				if (interruptPreviousClip)
				{
					useAudioSourceOn.Play(audioClip);
				}
				else
				{
					useAudioSourceOn.PlayOneShot(audioClip);
				}
			}
		}

		public override void OnBeforeProxySerialization()
		{
			base.OnBeforeProxySerialization();
			m_audioNameProxy = QuestMachine.GetAudioClipPath(m_audioClip);
		}

		public override void OnAfterProxyDeserialization()
		{
			base.OnAfterProxyDeserialization();
			m_audioClip = QuestMachine.GetAudioClip(m_audioNameProxy);
			m_audioNameProxy = null;
		}

		public override AudioClip[] GetAudioClips()
		{
			return new AudioClip[1] { audioClip };
		}
	}
}
