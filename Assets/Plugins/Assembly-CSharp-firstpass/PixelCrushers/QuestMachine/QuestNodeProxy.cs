using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestNodeProxy
	{
		public string id;

		public string intName;

		public QuestNodeType type;

		public bool optional;

		public QuestNodeState state;

		public string speaker;

		public QuestStateInfoProxy[] states;

		public QuestConditionSetProxy conds;

		public TagDictionary tags;

		public int[] childIdx;

		public string r;

		public QuestNodeProxy()
		{
		}

		public QuestNodeProxy(QuestNode node)
		{
			CopyFrom(node);
		}

		public void CopyFrom(QuestNode node)
		{
			if (node == null)
			{
				Debug.LogWarning("Quest Machine: QuestNodeProxy.CopyFrom source is null.");
				return;
			}
			id = StringField.GetStringValue(node.id);
			intName = StringField.GetStringValue(node.internalName);
			type = node.nodeType;
			optional = node.isOptional;
			state = node.GetState();
			speaker = StringField.GetStringValue(node.speaker);
			states = QuestStateInfoProxy.NewArray(node.stateInfoList);
			conds = new QuestConditionSetProxy(node.conditionSet);
			tags = new TagDictionary(node.tagDictionary);
			childIdx = node.childIndexList.ToArray();
			r = (QuestProxy.includeCanvasRect ? ((int)node.canvasRect.x + ";" + (int)node.canvasRect.y + ";" + (int)node.canvasRect.width + ";" + (int)node.canvasRect.height) : string.Empty);
		}

		public void CopyTo(QuestNode node)
		{
			if (node == null)
			{
				Debug.LogWarning("Quest Machine: QuestNodeProxy.CopyTo destination is null.");
				return;
			}
			node.id = new StringField(id);
			node.internalName = new StringField(intName);
			node.nodeType = type;
			node.isOptional = optional;
			node.speaker = new StringField(speaker);
			node.stateInfoList = QuestStateInfoProxy.CreateList(states);
			node.conditionSet = conds.CreateConditionSet();
			node.tagDictionary = new TagDictionary(tags);
			node.childIndexList = new List<int>(childIdx);
			if (QuestProxy.includeCanvasRect && !string.IsNullOrEmpty(r))
			{
				string[] array = r.Split(';');
				if (array.Length == 4)
				{
					node.canvasRect = new Rect(SafeConvert.ToFloat(array[0]), SafeConvert.ToFloat(array[1]), SafeConvert.ToFloat(array[2]), SafeConvert.ToFloat(array[3]));
				}
			}
		}

		public static QuestNodeProxy[] NewArray(List<QuestNode> nodes)
		{
			if (nodes == null)
			{
				Debug.LogWarning("Quest Machine: QuestNodeProxy.NewArray source is null.");
				return new QuestNodeProxy[0];
			}
			QuestNodeProxy[] array = new QuestNodeProxy[nodes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new QuestNodeProxy(nodes[i]);
			}
			return array;
		}

		public static List<QuestNode> CreateList(QuestNodeProxy[] nodesProxy)
		{
			List<QuestNode> list = new List<QuestNode>();
			if (nodesProxy == null)
			{
				Debug.LogWarning("Quest Machine: QuestNodeProxy.CreateList source is null.");
				return list;
			}
			for (int i = 0; i < nodesProxy.Length; i++)
			{
				QuestNode questNode = new QuestNode();
				nodesProxy[i].CopyTo(questNode);
				list.Add(questNode);
			}
			return list;
		}

		public static void CopyStatesTo(QuestNodeProxy[] nodesProxy, Quest quest)
		{
			if (nodesProxy != null && !(quest == null) && quest.nodeList != null)
			{
				for (int i = 0; i < Mathf.Min(nodesProxy.Length, quest.nodeList.Count); i++)
				{
					quest.nodeList[i].SetState(nodesProxy[i].state, informListeners: false);
				}
			}
		}
	}
}
