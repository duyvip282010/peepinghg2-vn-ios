using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public static class QuestStateSerializer
	{
		public static int version = 3;

		private const string VersionTagKey = "SerVer";

		public static byte[] Serialize(Quest quest)
		{
			if (quest == null)
			{
				return null;
			}
			using MemoryStream memoryStream = new MemoryStream();
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
			{
				WriteQuestDataToStream(binaryWriter, quest);
			}
			return memoryStream.ToArray();
		}

		public static void DeserializeInto(Quest quest, byte[] bytes, bool allowThrowExceptions = false)
		{
			if (quest == null || bytes == null)
			{
				return;
			}
			using MemoryStream input = new MemoryStream(bytes);
			using BinaryReader binaryReader = new BinaryReader(input);
			if (QuestMachine.allowExceptions)
			{
				ReadQuestDataFromStream(binaryReader, quest);
				return;
			}
			try
			{
				ReadQuestDataFromStream(binaryReader, quest);
			}
			catch (Exception ex)
			{
				if (allowThrowExceptions)
				{
					throw ex;
				}
			}
		}

		private static void WriteQuestDataToStream(BinaryWriter binaryWriter, Quest quest)
		{
			if (quest == null)
			{
				return;
			}
			QuestState state = quest.GetState();
			binaryWriter.Write((byte)state);
			quest.tagDictionary.dict["SerVer"] = version.ToString();
			WriteTagDictionaryToStream(binaryWriter, quest.tagDictionary, quest.name);
			binaryWriter.Write(StringField.GetStringValue(quest.questGiverID));
			binaryWriter.Write(quest.timesAccepted);
			quest.UpdateCooldown();
			binaryWriter.Write((double)quest.cooldownSecondsRemaining);
			binaryWriter.Write(quest.showInTrackHUD);
			WriteConditionSetDataToStream(binaryWriter, quest.autostartConditionSet);
			WriteConditionSetDataToStream(binaryWriter, quest.offerConditionSet);
			if (state != QuestState.WaitingToStart || quest.saveAllIfWaitingToStart)
			{
				binaryWriter.Write((byte)quest.counterList.Count);
				for (int i = 0; i < quest.counterList.Count; i++)
				{
					binaryWriter.Write(quest.counterList[i].currentValue);
				}
				binaryWriter.Write((byte)quest.nodeList.Count);
				for (int j = 0; j < quest.nodeList.Count; j++)
				{
					WriteQuestNodeDataToStream(binaryWriter, quest.nodeList[j]);
				}
				WriteQuestIndicatorsToStream(binaryWriter, quest.indicatorStates);
			}
		}

		private static void WriteQuestNodeDataToStream(BinaryWriter binaryWriter, QuestNode node)
		{
			if (node != null)
			{
				QuestNodeState state = node.GetState();
				binaryWriter.Write((byte)state);
				WriteConditionSetDataToStream(binaryWriter, node.conditionSet);
				WriteTagDictionaryToStream(binaryWriter, node.tagDictionary, StringField.GetStringValue(node.internalName));
			}
		}

		private static void WriteConditionSetDataToStream(BinaryWriter binaryWriter, QuestConditionSet conditionSet)
		{
			if (conditionSet == null)
			{
				return;
			}
			binaryWriter.Write((byte)conditionSet.numTrueConditions);
			binaryWriter.Write((byte)conditionSet.conditionList.Count);
			for (int i = 0; i < conditionSet.conditionList.Count; i++)
			{
				if (!(conditionSet.conditionList[i] == null))
				{
					binaryWriter.Write(conditionSet.conditionList[i].alreadyTrue);
				}
			}
		}

		private static void WriteTagDictionaryToStream(BinaryWriter binaryWriter, TagDictionary tags, string questOrNodeName)
		{
			if (tags == null)
			{
				return;
			}
			binaryWriter.Write(tags.dict.Count);
			foreach (KeyValuePair<string, string> item in tags.dict)
			{
				if (string.IsNullOrEmpty(item.Key))
				{
					if (Debug.isDebugBuild)
					{
						Debug.LogWarning("Quest Machine: While serializing quest tags, found a tag with a blank name in " + questOrNodeName + ".");
					}
				}
				else
				{
					binaryWriter.Write(item.Key);
					binaryWriter.Write(item.Value);
				}
			}
		}

		private static void WriteQuestIndicatorsToStream(BinaryWriter binaryWriter, Dictionary<string, QuestIndicatorState> indicatorRecords)
		{
			if (indicatorRecords == null)
			{
				return;
			}
			binaryWriter.Write(indicatorRecords.Count);
			foreach (KeyValuePair<string, QuestIndicatorState> indicatorRecord in indicatorRecords)
			{
				binaryWriter.Write(indicatorRecord.Key);
				binaryWriter.Write((int)indicatorRecord.Value);
			}
		}

		private static void ReadQuestDataFromStream(BinaryReader binaryReader, Quest quest)
		{
			if (!(quest == null))
			{
				QuestState questState = (QuestState)binaryReader.ReadByte();
				ReadTagDictionaryFromStream(binaryReader, quest.tagDictionary, quest.name);
				int savedVersion = GetSavedVersion(quest);
				quest.questGiverID.value = binaryReader.ReadString();
				quest.timesAccepted = binaryReader.ReadInt32();
				quest.cooldownSecondsRemaining = (float)binaryReader.ReadDouble();
				quest.showInTrackHUD = binaryReader.ReadBoolean();
				ReadConditionSetDataFromStream(binaryReader, quest.autostartConditionSet, savedVersion);
				ReadConditionSetDataFromStream(binaryReader, quest.offerConditionSet, savedVersion);
				if (questState == QuestState.WaitingToStart && !quest.saveAllIfWaitingToStart)
				{
					quest.SetState(questState, informListeners: false);
					return;
				}
				ReadCountersFromStream(binaryReader, quest, savedVersion);
				ReadQuestNodesFromStream(binaryReader, quest, savedVersion);
				ReadQuestIndicatorsFromStream(binaryReader, quest.indicatorStates);
				quest.SetRuntimeReferences();
				quest.SetState(questState, informListeners: false);
				QuestMachineMessages.QuestStateChanged(quest, quest.id, quest.GetState());
			}
		}

		private static int GetSavedVersion(Quest quest)
		{
			if (quest.tagDictionary.dict.TryGetValue("SerVer", out var value))
			{
				return SafeConvert.ToInt(value);
			}
			return 2;
		}

		private static void ReadCountersFromStream(BinaryReader binaryReader, Quest quest, int savedVersion)
		{
			int num = ((savedVersion >= 3) ? binaryReader.ReadByte() : quest.counterList.Count);
			for (int i = 0; i < num; i++)
			{
				int newValue = binaryReader.ReadInt32();
				if (i < quest.counterList.Count)
				{
					quest.counterList[i].SetValue(newValue, QuestCounterSetValueMode.DontInformListeners);
				}
			}
		}

		private static void ReadQuestNodesFromStream(BinaryReader binaryReader, Quest quest, int savedVersion)
		{
			int num = ((savedVersion >= 3) ? binaryReader.ReadByte() : quest.nodeList.Count);
			for (int i = 0; i < num; i++)
			{
				if (i < quest.nodeList.Count)
				{
					ReadQuestNodeDataFromStream(binaryReader, quest.nodeList[i], savedVersion);
				}
			}
		}

		private static void ReadQuestNodeDataFromStream(BinaryReader binaryReader, QuestNode node, int savedVersion)
		{
			QuestNodeState newState = (QuestNodeState)binaryReader.ReadByte();
			ReadConditionSetDataFromStream(binaryReader, node.conditionSet, savedVersion);
			ReadTagDictionaryFromStream(binaryReader, node.tagDictionary, StringField.GetStringValue(node.internalName));
			node.SetState(newState, informListeners: false);
		}

		private static void ReadConditionSetDataFromStream(BinaryReader binaryReader, QuestConditionSet conditionSet, int savedVersion)
		{
			conditionSet.numTrueConditions = Mathf.Clamp(binaryReader.ReadByte(), 0, conditionSet.conditionList.Count);
			int num = ((savedVersion >= 3) ? binaryReader.ReadByte() : conditionSet.conditionList.Count);
			if (savedVersion < 2)
			{
				return;
			}
			for (int i = 0; i < num; i++)
			{
				if (!(conditionSet.conditionList[i] == null) && binaryReader.BaseStream.CanRead && i < conditionSet.conditionList.Count)
				{
					conditionSet.conditionList[i].alreadyTrue = binaryReader.ReadBoolean();
				}
			}
		}

		private static void ReadTagDictionaryFromStream(BinaryReader binaryReader, TagDictionary tags, string questOrNodeName)
		{
			if (tags == null)
			{
				return;
			}
			tags.dict.Clear();
			int num = binaryReader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				string text = binaryReader.ReadString();
				string value = binaryReader.ReadString();
				if (!string.IsNullOrEmpty(text) && !tags.dict.ContainsKey(text))
				{
					tags.dict.Add(text, value);
				}
			}
		}

		private static void ReadQuestIndicatorsFromStream(BinaryReader binaryReader, Dictionary<string, QuestIndicatorState> indicatorRecords)
		{
			if (indicatorRecords != null)
			{
				indicatorRecords.Clear();
				int num = binaryReader.ReadInt32();
				for (int i = 0; i < num; i++)
				{
					string key = binaryReader.ReadString();
					int value = binaryReader.ReadInt32();
					indicatorRecords.Add(key, (QuestIndicatorState)value);
				}
			}
		}
	}
}
