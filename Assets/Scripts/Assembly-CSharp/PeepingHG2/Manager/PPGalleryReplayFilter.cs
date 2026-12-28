using System;
using System.Collections.Generic;
using Common.Utilities;
using NodeCanvas.DialogueTrees;
using NodeCanvas.Framework;
using PeepingHG2.DialogueSystem.NodeCanvas;

namespace PeepingHG2.Manager
{
	public class PPGalleryReplayFilter : IDialogueNodeExecuteInterceptor
	{
		private readonly string m_GalleryId;

		private readonly Action<HashSet<string>> m_OnEnterRange;

		private bool m_HasEnteredRange;

		public PPGalleryReplayFilter(string galleryId, Action<HashSet<string>> onEnterRange)
		{
			m_GalleryId = galleryId;
			m_OnEnterRange = onEnterRange;
		}

		public bool TryIntercept(ActionBasedDTNode node)
		{
			if (Singleton<PPMainApplication>.Instance != null)
			{
				return false;
			}
			if (!(node.graph is DialogueTree dialogueTree))
			{
				return false;
			}
			DialogueTree dialogueTree2 = dialogueTree.rootGraph as DialogueTree;
			if (!m_HasEnteredRange)
			{
				if (dialogueTree2 != null && dialogueTree != dialogueTree2)
				{
					dialogueTree.Stop();
					return true;
				}
				m_HasEnteredRange = true;
				PPNode_GalleryReplayStart pPNode_GalleryReplayStart = FindMarker<PPNode_GalleryReplayStart>(dialogueTree, m_GalleryId);
				if (pPNode_GalleryReplayStart == null)
				{
					PPLog.Error("[PPGalleryReplayFilter] 對話樹 " + dialogueTree.name + " 找不到畫廊ID " + m_GalleryId + " 的「畫廊回放：開始」標記（標記要放在主樹，不能放在子對話樹裡），回放中止");
					dialogueTree.Stop(success: false);
					return true;
				}
				m_OnEnterRange?.Invoke(CollectAudioConditionsBefore(dialogueTree, pPNode_GalleryReplayStart));
				if (node == pPNode_GalleryReplayStart)
				{
					return false;
				}
				dialogueTree.EnterNode(pPNode_GalleryReplayStart);
				return true;
			}
			if (node is PPNode_GalleryReplayEnd pPNode_GalleryReplayEnd && pPNode_GalleryReplayEnd.GalleryId == m_GalleryId)
			{
				if (dialogueTree2 != null && dialogueTree != dialogueTree2)
				{
					PPLog.Error("[PPGalleryReplayFilter] 子對話樹 " + dialogueTree.name + " 裡有「畫廊回放：結束 " + m_GalleryId + "」標記，標記要放在主樹 " + dialogueTree2.name + "；回放直接結束");
				}
				(dialogueTree2 ?? dialogueTree).Stop();
				return true;
			}
			switch (PPGalleryReplayNodePolicy.GetMode(node.GetType()))
			{
			case PPGalleryReplayNodeMode.Run:
				return false;
			case PPGalleryReplayNodeMode.Unsupported:
				PPLog.Error("[PPGalleryReplayFilter] " + dialogueTree.name + "：回放範圍內有畫廊不支援的節點 " + node.GetType().Name + "（" + node.name + "），已跳過");
				break;
			case PPGalleryReplayNodeMode.Unclassified:
				PPLog.Warning("[PPGalleryReplayFilter] " + dialogueTree.name + "：節點 " + node.GetType().Name + " 沒有回放分類，已跳過；請補進 PPGalleryReplayNodePolicy");
				break;
			}
			dialogueTree.Continue();
			return true;
		}

		public static T FindMarker<T>(Graph tree, string galleryId) where T : PPNode_GalleryReplayMarkerBase
		{
			foreach (Node allNode in tree.allNodes)
			{
				if (allNode is T val && val.GalleryId == galleryId)
				{
					return val;
				}
			}
			return null;
		}

		public static List<Node> FindPathTo(Graph tree, Node target)
		{
			List<Node> list = new List<Node>();
			HashSet<Node> visited = new HashSet<Node>();
			if (tree.primeNode == null || !Search(tree.primeNode, target, list, visited))
			{
				return null;
			}
			return list;
		}

		private static bool Search(Node current, Node target, List<Node> path, HashSet<Node> visited)
		{
			if (current == target)
			{
				return true;
			}
			if (!visited.Add(current))
			{
				return false;
			}
			path.Add(current);
			foreach (Connection outConnection in current.outConnections)
			{
				if (Search(outConnection.targetNode, target, path, visited))
				{
					return true;
				}
			}
			path.RemoveAt(path.Count - 1);
			return false;
		}

		public static HashSet<string> CollectAudioConditionsBefore(Graph tree, Node start)
		{
			HashSet<string> hashSet = new HashSet<string>();
			List<Node> list = FindPathTo(tree, start);
			if (list == null)
			{
				return hashSet;
			}
			foreach (Node item in list)
			{
				if (!(item is PPNode_AddCondition pPNode_AddCondition))
				{
					if (!(item is PPNode_RemoveCondition pPNode_RemoveCondition))
					{
						if (!(item is PPNode_JumpToTime pPNode_JumpToTime))
						{
							continue;
						}
						bool flag = pPNode_JumpToTime.Mode == PPJumpTimeMode.AdvanceWeekday || (pPNode_JumpToTime.Mode == PPJumpTimeMode.JumpTo && !pPNode_JumpToTime.IsSameWeekday);
						if ((pPNode_JumpToTime.Mode == PPJumpTimeMode.AdvanceTimeOfDay || (pPNode_JumpToTime.Mode == PPJumpTimeMode.JumpTo && !pPNode_JumpToTime.IsSameTimeOfDay)) | flag)
						{
							hashSet.RemoveWhere((string id) => id.StartsWith("scenario_"));
						}
						if (flag)
						{
							hashSet.RemoveWhere((string id) => id.StartsWith("weekly_"));
						}
					}
					else
					{
						hashSet.Remove(pPNode_RemoveCondition.ConditionId);
					}
				}
				else if (PPAudioTrackManagerBase.IsAudioOnlyCondition(pPNode_AddCondition.ConditionId))
				{
					hashSet.Add(pPNode_AddCondition.ConditionId);
				}
			}
			return hashSet;
		}
	}
}
