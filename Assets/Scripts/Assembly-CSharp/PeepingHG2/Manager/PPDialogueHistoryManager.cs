using System.Collections.Generic;
using LuXuan.DialogueSystem;
using LuXuan.Localization;

namespace PeepingHG2.Manager
{
	public class PPDialogueHistoryManager : PPMangerBase
	{
		private readonly List<DialogueHistoryEntry> m_History = new List<DialogueHistoryEntry>();

		public static PPDialogueHistoryManager Create()
		{
			return new PPDialogueHistoryManager();
		}

		private PPDialogueHistoryManager()
		{
		}

		public void Append(DialogueActorId actorId, LocalizationKey localeId)
		{
			m_History.Add(new DialogueHistoryEntry(actorId, localeId));
		}

		public void Clear()
		{
			m_History.Clear();
		}

		public IReadOnlyList<DialogueHistoryEntry> GetHistory()
		{
			return m_History;
		}
	}
}
