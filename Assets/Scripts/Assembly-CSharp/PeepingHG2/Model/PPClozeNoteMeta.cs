using System.Collections.Generic;
using System.Linq;
using NodeCanvas.DialogueTrees;
using NodeCanvas.Framework;
using PeepingHG2.DialogueSystem.NodeCanvas;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "cloze_note_settings", menuName = "PeepingHG2/填充筆記資料")]
	public class PPClozeNoteMeta : ScriptableObject
	{
		[Header("Google Sheet Settings")]
		public string SheetId;

		public string Gid;

		[Header("Cloze Data")]
		public List<PPClozeNoteEntry> Entries = new List<PPClozeNoteEntry>();

		[Header("好感度獎勵對話（手動設定，Sync 不會更動）")]
		[Tooltip("每提升一級好感度（每完成一個條目）依序播放的對話樹。Element 0 = 好感度到 1 時播放，Element 1 = 到 2 時，依此類推。長度通常等於條目數。")]
		public List<DialogueTree> EntryRewardDialogues = new List<DialogueTree>();

		public DialogueTree GetRewardDialogueForLevel(int favorabilityLevel)
		{
			int num = favorabilityLevel - 1;
			if (num < 0 || num >= EntryRewardDialogues.Count)
			{
				return null;
			}
			return EntryRewardDialogues[num];
		}

		public static bool IsEntryCompleted(PPClozeNoteEntry entry)
		{
			if (entry == null || entry.Questions == null || entry.Questions.Count == 0)
			{
				return false;
			}
			return entry.Questions.All((PPClozeQuestionMeta q) => q != null && PPClozeNoteProgress.IsQuestionCompleted(q.SentenceKey));
		}

		public int CountCompletedEntries()
		{
			return Enumerable.Count(Entries, IsEntryCompleted);
		}

		public List<string> GetEarnedGalleryIds()
		{
			List<string> list = new List<string>();
			int num = CountCompletedEntries();
			for (int i = 1; i <= num; i++)
			{
				DialogueTree rewardDialogueForLevel = GetRewardDialogueForLevel(i);
				if (rewardDialogueForLevel == null)
				{
					continue;
				}
				foreach (Node allNode in rewardDialogueForLevel.allNodes)
				{
					if (allNode is PPNode_UnlockGallery pPNode_UnlockGallery)
					{
						list.Add(pPNode_UnlockGallery.GalleryId);
					}
				}
			}
			return list;
		}

		public IReadOnlyList<PPClozeNoteEntry> GetEntries()
		{
			foreach (PPClozeNoteEntry entry in Entries)
			{
				if (entry == null)
				{
					continue;
				}
				int num = 1;
				foreach (PPClozeQuestionMeta question in entry.Questions)
				{
					if (question != null)
					{
						question.Ordinal = num++;
					}
				}
			}
			return Entries;
		}
	}
}
