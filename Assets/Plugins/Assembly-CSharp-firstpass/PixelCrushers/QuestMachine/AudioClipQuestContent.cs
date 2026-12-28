using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class AudioClipQuestContent : QuestContent
	{
		[Tooltip("Audio clip to play.")]
		[SerializeField]
		private AudioClip m_audioClip;

		[Tooltip("Audio source to use.")]
		[SerializeField]
		private QuestAudioSourceIdentifier m_useAudioSourceOn = new QuestAudioSourceIdentifier();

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

		public override string GetEditorName()
		{
			if (!(audioClip == null))
			{
				return "Audio Clip: " + audioClip.name;
			}
			return "Audio Clip";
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
