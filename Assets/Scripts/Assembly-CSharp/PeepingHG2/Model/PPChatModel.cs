using System;
using System.Collections.Generic;
using System.Linq;
using PeepingHG2.Event;
using PeepingHG2.Messenger;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPChatModel
	{
		private readonly Dictionary<PPMsgUnit, string> _segmentIdOfMsg = new Dictionary<PPMsgUnit, string>();

		private int _readIndex;

		public PPSimpleEvent OnUnlockStateChanged;

		public PPSimpleEvent OnReadStatusChanged;

		public string GroupName { get; private set; }

		public List<PPMsgUnit> Msg { get; private set; }

		public List<string> Members { get; private set; }

		public string IconTableReference { get; private set; }

		public string IconEntryKey { get; private set; }

		public List<PPMsgUnit> UnlockedMessages { get; private set; } = new List<PPMsgUnit>();

		public HashSet<string> IgnoredOptionKeys { get; private set; } = new HashSet<string>();

		public HashSet<string> DeletedMessageKeys { get; private set; } = new HashSet<string>();

		public List<string> SegmentUnlockOrder { get; private set; } = new List<string>();

		public int ReadIndex
		{
			get
			{
				return _readIndex;
			}
			set
			{
				if (_readIndex != value)
				{
					_readIndex = value;
					OnReadStatusChanged?.Invoke();
				}
			}
		}

		public bool HasUnreadMsg => ReadIndex < UnlockedMessages.Count - 1;

		public bool IsMessageDeleted(PPMsgUnit msg)
		{
			if (msg != null)
			{
				return DeletedMessageKeys.Contains(msg.Content.TableEntryReference.Key);
			}
			return false;
		}

		public PPChatModel(PPChatGroupMeta meta)
		{
			GroupName = meta.GroupName;
			Members = new List<string>(meta.Members);
			Msg = meta.Messages.Select((PPMsgUnitMeta m) => new PPMsgUnit(m)).ToList();
			IconTableReference = meta.IconTableReference;
			IconEntryKey = meta.IconEntryKey;
			ReadIndex = -1;
			BuildSegments();
		}

		private void BuildSegments()
		{
			_segmentIdOfMsg.Clear();
			HashSet<string> hashSet = new HashSet<string>();
			string text = null;
			foreach (PPMsgUnit item in Msg)
			{
				if (text == null)
				{
					string text2 = item.Content.TableEntryReference.Key ?? string.Empty;
					text = text2;
					int num = 2;
					while (!hashSet.Add(text))
					{
						text = $"{text2}#{num}";
						num++;
					}
				}
				_segmentIdOfMsg[item] = text;
				if (item.Type == PPMsgUnit.MessageType.End)
				{
					text = null;
				}
			}
		}

		private string GetSegmentId(PPMsgUnit msg)
		{
			if (!_segmentIdOfMsg.TryGetValue(msg, out var value))
			{
				return msg.Content.TableEntryReference.Key;
			}
			return value;
		}

		public void SetUnlockedMessages(List<PPMsgUnit> newUnlockedMessages)
		{
			List<PPMsgUnit> list = OrderBySegmentUnlock(newUnlockedMessages);
			if (list.Count == UnlockedMessages.Count && list.SequenceEqual(UnlockedMessages))
			{
				return;
			}
			int readIndex = ReadIndex;
			if (ReadIndex >= 0 && ReadIndex < UnlockedMessages.Count)
			{
				int num = list.IndexOf(UnlockedMessages[ReadIndex]);
				if (num >= 0)
				{
					readIndex = num;
				}
			}
			UnlockedMessages = list;
			ReadIndex = readIndex;
			OnUnlockStateChanged?.Invoke();
		}

		private List<PPMsgUnit> OrderBySegmentUnlock(List<PPMsgUnit> sheetOrdered)
		{
			Dictionary<string, List<PPMsgUnit>> dictionary = new Dictionary<string, List<PPMsgUnit>>();
			foreach (PPMsgUnit item in sheetOrdered)
			{
				string segmentId = GetSegmentId(item);
				if (!dictionary.TryGetValue(segmentId, out var value))
				{
					value = (dictionary[segmentId] = new List<PPMsgUnit>());
					if (!SegmentUnlockOrder.Contains(segmentId))
					{
						SegmentUnlockOrder.Add(segmentId);
					}
				}
				value.Add(item);
			}
			List<PPMsgUnit> list2 = new List<PPMsgUnit>(sheetOrdered.Count);
			foreach (string item2 in SegmentUnlockOrder)
			{
				if (dictionary.TryGetValue(item2, out var value2))
				{
					list2.AddRange(value2);
				}
			}
			return list2;
		}

		public List<PPMsgUnit> GetCurrentOptionGroup(int fromIndex)
		{
			if (fromIndex < 0 || fromIndex >= UnlockedMessages.Count)
			{
				return new List<PPMsgUnit>();
			}
			string currentGroup = UnlockedMessages[fromIndex].OptionGroup;
			return UnlockedMessages.Skip(fromIndex).TakeWhile((PPMsgUnit m) => m.Type == PPMsgUnit.MessageType.PlayerOption && m.OptionGroup == currentGroup).ToList();
		}

		public HashSet<string> GetBlockSelectedOptionKeys(int index, ICollection<string> selectedOptionKeys)
		{
			HashSet<string> hashSet = new HashSet<string>();
			if (selectedOptionKeys == null || selectedOptionKeys.Count == 0)
			{
				return hashSet;
			}
			bool flag = false;
			for (int num = Mathf.Min(index, UnlockedMessages.Count) - 1; num >= 0; num--)
			{
				PPMsgUnit pPMsgUnit = UnlockedMessages[num];
				if (selectedOptionKeys.Contains(pPMsgUnit.Content.TableEntryReference.Key))
				{
					hashSet.Add(pPMsgUnit.Content.TableEntryReference.Key);
					flag = true;
				}
				else if (pPMsgUnit.Type != PPMsgUnit.MessageType.AddCondition && flag)
				{
					break;
				}
			}
			return hashSet;
		}

		public void SelectPlayerOption(PPMsgUnit selectedOption)
		{
			int num = ReadIndex + 1;
			List<PPMsgUnit> currentOptionGroup = GetCurrentOptionGroup(num);
			if (!currentOptionGroup.Contains(selectedOption))
			{
				return;
			}
			foreach (PPMsgUnit item in currentOptionGroup)
			{
				if (item != selectedOption)
				{
					IgnoredOptionKeys.Add(item.Content.TableEntryReference.Key);
				}
				UnlockedMessages.Remove(item);
			}
			selectedOption.Type = PPMsgUnit.MessageType.Regular;
			UnlockedMessages.Insert(num, selectedOption);
			OnUnlockStateChanged?.Invoke();
		}

		public void Reload(int readIndex, IEnumerable<string> ignoredOptionKeys, IEnumerable<string> deletedMessageKeys, IEnumerable<string> segmentUnlockOrder)
		{
			UnlockedMessages = new List<PPMsgUnit>();
			SegmentUnlockOrder = new List<string>(segmentUnlockOrder ?? Enumerable.Empty<string>());
			ReadIndex = readIndex;
			IgnoredOptionKeys = new HashSet<string>(ignoredOptionKeys ?? Enumerable.Empty<string>());
			DeletedMessageKeys = new HashSet<string>(deletedMessageKeys ?? Enumerable.Empty<string>());
			OnUnlockStateChanged?.Invoke();
		}
	}
}
