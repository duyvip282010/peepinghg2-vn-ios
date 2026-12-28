using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class AlertQuestAction : QuestAction
	{
		[SerializeField]
		private List<QuestContent> m_contentList = new List<QuestContent>();

		[SerializeField]
		private QuestContentProxy[] m_contentListSerializationProxy;

		public List<QuestContent> contentList
		{
			get
			{
				return m_contentList;
			}
			set
			{
				m_contentList = value;
			}
		}

		public override string GetEditorName()
		{
			if (contentList == null || contentList.Count <= 0 || !(contentList[0] != null))
			{
				return "Alert";
			}
			string editorName = contentList[0].GetEditorName();
			return "Alert: " + editorName + ((contentList.Count > 1) ? "..." : string.Empty);
		}

		public override void SetRuntimeReferences(Quest quest, QuestNode questNode)
		{
			base.SetRuntimeReferences(quest, questNode);
			for (int i = 0; i < contentList.Count; i++)
			{
				if (contentList[i] != null)
				{
					contentList[i].SetRuntimeReferences(quest, questNode);
				}
			}
		}

		public override void Execute()
		{
			if (quest != null)
			{
				if (contentList.Count == 0)
				{
					Debug.LogWarning($"Quest Machine: Alert Text is empty in {quest.id}");
				}
				QuestMachineMessages.QuestAlert(quest, quest.id, contentList);
			}
			else
			{
				if (contentList.Count == 0)
				{
					Debug.LogWarning("Quest Machine: Alert Text is empty.");
				}
				QuestMachineMessages.QuestAlert(null, StringField.empty, contentList);
			}
		}

		public override Sprite[] GetImages()
		{
			List<Sprite> list = new List<Sprite>();
			for (int i = 0; i < contentList.Count; i++)
			{
				if (!(contentList[i] == null))
				{
					Sprite[] images = contentList[i].GetImages();
					if (images != null)
					{
						list.AddRange(images);
					}
				}
			}
			return list.ToArray();
		}

		public override AudioClip[] GetAudioClips()
		{
			List<AudioClip> list = new List<AudioClip>();
			for (int i = 0; i < contentList.Count; i++)
			{
				if (!(contentList[i] == null))
				{
					AudioClip[] audioClips = contentList[i].GetAudioClips();
					if (audioClips != null)
					{
						list.AddRange(audioClips);
					}
				}
			}
			return list.ToArray();
		}

		public override void OnBeforeProxySerialization()
		{
			base.OnBeforeProxySerialization();
			m_contentListSerializationProxy = QuestContentProxy.NewArray(contentList);
		}

		public override void OnAfterProxyDeserialization()
		{
			base.OnAfterProxyDeserialization();
			contentList = QuestContentProxy.CreateList(m_contentListSerializationProxy);
			m_contentListSerializationProxy = null;
		}

		public override void CloneSubassetsInto(QuestSubasset copy)
		{
			base.CloneSubassetsInto(copy);
			AlertQuestAction alertQuestAction = copy as AlertQuestAction;
			if (!(alertQuestAction == null))
			{
				alertQuestAction.contentList = QuestSubasset.CloneList(contentList, quest);
			}
		}

		public override void DestroySubassets()
		{
			base.DestroySubassets();
			QuestSubasset.DestroyList(contentList);
		}
	}
}
