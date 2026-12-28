using System.Collections.Generic;
using System.Text;
using PeepingHG2.Model;
using PeepingHG2.View;

namespace PeepingHG2.Manager
{
	public class PPTravelGateManager : PPMangerBase
	{
		private class Door
		{
			public PPLocationType Location;

			public string TriggerId;

			public PPInteractableObjViewBase View;

			public bool IsElevator;

			public bool IsCharacter;
		}

		private class Step
		{
			public PPLocationType From;

			public string DoorTriggerId;

			public PPStoryModel DoorRow;

			public string ElevatorTriggerId;

			public PPStoryModel ElevatorRow;
		}

		private class ElevatorFloor
		{
			public string TriggerId;

			public PPStoryModel Row;
		}

		private class TraverseResult
		{
			public readonly HashSet<PPLocationType> Reachable = new HashSet<PPLocationType>();

			public readonly Dictionary<PPLocationType, Step> Steps = new Dictionary<PPLocationType, Step>();

			public bool ElevatorReached;
		}

		private readonly PPSceneFinder m_SceneFinder;

		private Dictionary<PPLocationType, List<Door>> m_DoorsByLocation;

		private List<Door> m_CharacterDoors;

		public static PPTravelGateManager Create(PPSceneFinder sceneFinder)
		{
			return new PPTravelGateManager(sceneFinder);
		}

		private PPTravelGateManager(PPSceneFinder sceneFinder)
		{
			m_SceneFinder = sceneFinder;
		}

		private void EnsureDoorTable()
		{
			if (m_DoorsByLocation != null)
			{
				return;
			}
			m_DoorsByLocation = new Dictionary<PPLocationType, List<Door>>();
			m_CharacterDoors = new List<Door>();
			if (m_SceneFinder == null || m_SceneFinder.Locations == null)
			{
				return;
			}
			HashSet<string> doorTriggerIds = CollectTriggerIdsWithArrive();
			foreach (PPInteractableLocation location2 in m_SceneFinder.Locations)
			{
				PPInteractableLocation location = location2;
				if (location == null)
				{
					continue;
				}
				List<Door> doors = new List<Door>();
				HashSet<PPInteractableObjViewBase> added = new HashSet<PPInteractableObjViewBase>();
				Scan(location.InteractableObjects);
				Scan(location.WaypointInteractableObjects);
				if (doors.Count != 0)
				{
					if (m_DoorsByLocation.TryGetValue(location.LocationType, out var value))
					{
						value.AddRange(doors);
					}
					else
					{
						m_DoorsByLocation.Add(location.LocationType, doors);
					}
				}
				void Scan(List<PPInteractableObjViewBase> views)
				{
					if (views == null)
					{
						return;
					}
					foreach (PPInteractableObjViewBase view in views)
					{
						if (!(view == null) && !(view.TriggerId == null) && !string.IsNullOrEmpty(view.TriggerId.Id))
						{
							bool flag = view is PPInteractableObjView_Elevator;
							if ((flag || doorTriggerIds.Contains(view.TriggerId.Id)) && added.Add(view))
							{
								doors.Add(new Door
								{
									Location = location.LocationType,
									TriggerId = view.TriggerId.Id,
									View = view,
									IsElevator = flag
								});
							}
						}
					}
				}
			}
			m_CharacterDoors = new List<Door>();
			if (m_SceneFinder.InteractableCharacters == null)
			{
				return;
			}
			foreach (PPInteractableObjView interactableCharacter in m_SceneFinder.InteractableCharacters)
			{
				if (!(interactableCharacter == null) && !(interactableCharacter.TriggerId == null) && !string.IsNullOrEmpty(interactableCharacter.TriggerId.Id) && doorTriggerIds.Contains(interactableCharacter.TriggerId.Id))
				{
					m_CharacterDoors.Add(new Door
					{
						TriggerId = interactableCharacter.TriggerId.Id,
						View = interactableCharacter,
						IsCharacter = true
					});
				}
			}
		}

		private List<Door> GetDoorsAt(PPLocationType location)
		{
			List<Door> list = new List<Door>();
			if (m_DoorsByLocation.TryGetValue(location, out var value))
			{
				list.AddRange(value);
			}
			foreach (Door characterDoor in m_CharacterDoors)
			{
				if (GetDoorLocation(characterDoor) == location)
				{
					list.Add(characterDoor);
				}
			}
			return list;
		}

		private PPLocationType GetDoorLocation(Door door)
		{
			if (!door.IsCharacter)
			{
				return door.Location;
			}
			PPInteractableObjModel interactableObjModel = m_InteractableManager.GetInteractableObjModel(door.TriggerId);
			if (interactableObjModel == null || !interactableObjModel.IsShow)
			{
				return PPLocationType.None;
			}
			return interactableObjModel.LocationType;
		}

		private HashSet<string> CollectTriggerIdsWithArrive()
		{
			HashSet<string> hashSet = new HashSet<string>();
			PPStoryManager storyManager = m_StoryManager;
			PPStoriesModel[] array = new PPStoriesModel[4] { storyManager.MainStoriesModel, storyManager.IoriStoriesModel, storyManager.RinStoriesModel, storyManager.HimariStoriesModel };
			foreach (PPStoriesModel pPStoriesModel in array)
			{
				if (pPStoriesModel == null || pPStoriesModel.EventStoryDic == null)
				{
					continue;
				}
				foreach (PPEventStoryModel value in pPStoriesModel.EventStoryDic.Values)
				{
					foreach (KeyValuePair<string, List<PPStoryModel>> storyModel in value.StoryModels)
					{
						if (string.IsNullOrEmpty(storyModel.Key))
						{
							continue;
						}
						foreach (PPStoryModel item in storyModel.Value)
						{
							if (item.HasArriveLocation)
							{
								hashSet.Add(storyModel.Key);
								break;
							}
						}
					}
				}
			}
			return hashSet;
		}

		public bool CanTravelTo(PPLocationType destination)
		{
			return GetReachableLocations().Contains(destination);
		}

		public HashSet<PPLocationType> GetReachableLocations()
		{
			return GetReachableLocations(m_GameManager.GameModel.CurrentLocationType);
		}

		public HashSet<PPLocationType> GetReachableLocations(PPLocationType from)
		{
			return Traverse(from, null).Reachable;
		}

		public bool HasVisited(PPLocationType location)
		{
			return m_GameManager.GameModel.HasVisited(location);
		}

		public bool CanFastTravelTo(PPLocationType destination)
		{
			if (HasVisited(destination))
			{
				return CanTravelTo(destination);
			}
			return false;
		}

		public HashSet<PPLocationType> GetFastTravelLocations()
		{
			HashSet<PPLocationType> reachableLocations = GetReachableLocations();
			reachableLocations.RemoveWhere((PPLocationType location) => !HasVisited(location));
			return reachableLocations;
		}

		public bool TryGetTravelTrigger(PPLocationType destination, out string triggerId)
		{
			triggerId = null;
			PPLocationType currentLocationType = m_GameManager.GameModel.CurrentLocationType;
			if (destination == PPLocationType.None)
			{
				return false;
			}
			if (destination == currentLocationType)
			{
				return true;
			}
			if (!HasVisited(destination))
			{
				return false;
			}
			TraverseResult traverseResult = Traverse(currentLocationType, null);
			if (!traverseResult.Reachable.Contains(destination))
			{
				return false;
			}
			if (!traverseResult.Steps.TryGetValue(destination, out var value))
			{
				return false;
			}
			triggerId = value.ElevatorTriggerId ?? value.DoorTriggerId;
			return !string.IsNullOrEmpty(triggerId);
		}

		public void LogReachability()
		{
		}

		public string DescribeReachability()
		{
			PPLocationType currentLocationType = m_GameManager.GameModel.CurrentLocationType;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine($"[TravelGate] 從 {currentLocationType} 出發：");
			TraverseResult traverseResult = Traverse(currentLocationType, stringBuilder);
			stringBuilder.Append(string.Format("[TravelGate] 可達集合（{0}）：{1}", traverseResult.Reachable.Count, string.Join(", ", traverseResult.Reachable)));
			return stringBuilder.ToString();
		}

		public string ExplainTravelTo(PPLocationType destination)
		{
			PPLocationType currentLocationType = m_GameManager.GameModel.CurrentLocationType;
			TraverseResult traverseResult = Traverse(currentLocationType, null);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine($"查詢：{currentLocationType} → {destination}");
			if (destination == currentLocationType)
			{
				stringBuilder.Append("主角現在就在這裡。");
				return stringBuilder.ToString();
			}
			bool flag = HasVisited(destination);
			stringBuilder.AppendLine(flag ? "去過：是" : "去過：否 → 快速傳送不開放（頁面上這個點與房間區塊會隱藏），要先自己走到一次");
			if (traverseResult.Reachable.Contains(destination))
			{
				AppendPath(stringBuilder, currentLocationType, destination, traverseResult);
			}
			else
			{
				AppendBlockedReason(stringBuilder, destination, traverseResult);
			}
			return stringBuilder.ToString().TrimEnd();
		}

		private TraverseResult Traverse(PPLocationType from, StringBuilder log)
		{
			EnsureDoorTable();
			TraverseResult traverseResult = new TraverseResult();
			Queue<PPLocationType> queue = new Queue<PPLocationType>();
			List<ElevatorFloor> list = null;
			if (from == PPLocationType.None)
			{
				return traverseResult;
			}
			traverseResult.Reachable.Add(from);
			queue.Enqueue(from);
			while (queue.Count > 0)
			{
				PPLocationType pPLocationType = queue.Dequeue();
				List<Door> doorsAt = GetDoorsAt(pPLocationType);
				if (doorsAt.Count == 0)
				{
					continue;
				}
				foreach (Door item in doorsAt)
				{
					if (!IsDoorUsable(item))
					{
						log?.AppendLine($"  {pPLocationType} › {item.TriggerId}：隱藏中");
						continue;
					}
					PPStoryModel pPStoryModel = m_StoryManager.TryGetStoryModelByTriggerId(item.TriggerId, verbose: false);
					if (pPStoryModel != null && pPStoryModel.HasArriveLocation)
					{
						log?.AppendLine($"  {pPLocationType} › {item.TriggerId}：開 → {pPStoryModel.ArriveLocationType}（{DescribeRow(item.TriggerId, pPStoryModel)}）");
						if (Visit(pPStoryModel.ArriveLocationType, traverseResult, queue))
						{
							traverseResult.Steps[pPStoryModel.ArriveLocationType] = new Step
							{
								From = pPLocationType,
								DoorTriggerId = item.TriggerId,
								DoorRow = pPStoryModel
							};
						}
					}
					else if (item.IsElevator)
					{
						if (pPStoryModel != null)
						{
							log?.AppendLine($"  {pPLocationType} › {item.TriggerId}：關（{DescribeRow(item.TriggerId, pPStoryModel)}）");
							continue;
						}
						if (list == null)
						{
							list = GetElevatorFloors(log);
						}
						traverseResult.ElevatorReached = true;
						log?.AppendLine($"  {pPLocationType} › {item.TriggerId}：進電梯");
						foreach (ElevatorFloor item2 in list)
						{
							if (item2.Row != null && item2.Row.HasArriveLocation && Visit(item2.Row.ArriveLocationType, traverseResult, queue))
							{
								traverseResult.Steps[item2.Row.ArriveLocationType] = new Step
								{
									From = pPLocationType,
									DoorTriggerId = item.TriggerId,
									ElevatorTriggerId = item2.TriggerId,
									ElevatorRow = item2.Row
								};
							}
						}
					}
					else
					{
						log?.AppendLine((pPStoryModel == null) ? $"  {pPLocationType} › {item.TriggerId}：關（沒有符合的列）" : $"  {pPLocationType} › {item.TriggerId}：關（{DescribeRow(item.TriggerId, pPStoryModel)}）");
					}
				}
			}
			return traverseResult;
		}

		private static bool Visit(PPLocationType destination, TraverseResult result, Queue<PPLocationType> queue)
		{
			if (destination == PPLocationType.None)
			{
				return false;
			}
			if (!result.Reachable.Add(destination))
			{
				return false;
			}
			queue.Enqueue(destination);
			return true;
		}

		private List<ElevatorFloor> GetElevatorFloors(StringBuilder log)
		{
			List<ElevatorFloor> list = new List<ElevatorFloor>();
			string[] elevatorPageTriggerIds = PPConst.ElevatorPageTriggerIds;
			foreach (string text in elevatorPageTriggerIds)
			{
				PPStoryModel pPStoryModel = m_StoryManager.TryGetStoryModelByTriggerId(text, verbose: false);
				list.Add(new ElevatorFloor
				{
					TriggerId = text,
					Row = pPStoryModel
				});
				if (pPStoryModel != null && pPStoryModel.HasArriveLocation)
				{
					log?.AppendLine($"  電梯 › {text}：開 → {pPStoryModel.ArriveLocationType}（{DescribeRow(text, pPStoryModel)}）");
					continue;
				}
				log?.AppendLine((pPStoryModel == null) ? ("  電梯 › " + text + "：關（沒有符合的列）") : ("  電梯 › " + text + "：關（" + DescribeRow(text, pPStoryModel) + "）"));
			}
			return list;
		}

		private bool IsDoorUsable(Door door)
		{
			if (door.View == null || !door.View.gameObject.activeInHierarchy)
			{
				return false;
			}
			PPInteractableObjModel interactableObjModel = m_InteractableManager.GetInteractableObjModel(door.TriggerId);
			if (interactableObjModel != null && interactableObjModel.IsHiddenBySetting)
			{
				return false;
			}
			return true;
		}

		private void AppendPath(StringBuilder sb, PPLocationType from, PPLocationType destination, TraverseResult result)
		{
			List<KeyValuePair<PPLocationType, Step>> list = new List<KeyValuePair<PPLocationType, Step>>();
			PPLocationType pPLocationType = destination;
			Step value;
			while (pPLocationType != from && result.Steps.TryGetValue(pPLocationType, out value))
			{
				list.Add(new KeyValuePair<PPLocationType, Step>(pPLocationType, value));
				pPLocationType = value.From;
			}
			list.Reverse();
			sb.AppendLine($"可達，共 {list.Count} 步：");
			for (int i = 0; i < list.Count; i++)
			{
				PPLocationType key = list[i].Key;
				Step value2 = list[i].Value;
				if (value2.ElevatorTriggerId != null)
				{
					sb.AppendLine($"  {i + 1}. {value2.From} ─ {value2.DoorTriggerId}（進電梯）─ {value2.ElevatorTriggerId}（{DescribeRow(value2.ElevatorTriggerId, value2.ElevatorRow)}）→ {key}");
				}
				else
				{
					sb.AppendLine($"  {i + 1}. {value2.From} ─ {value2.DoorTriggerId}（{DescribeRow(value2.DoorTriggerId, value2.DoorRow)}）→ {key}");
				}
			}
			if (list.Count > 0)
			{
				Step value3 = list[list.Count - 1].Value;
				sb.AppendLine("快速傳送時要觸發的是最後一扇門：" + (value3.ElevatorTriggerId ?? value3.DoorTriggerId));
			}
		}

		private void AppendBlockedReason(StringBuilder sb, PPLocationType destination, TraverseResult result)
		{
			sb.AppendLine("不可達。通往這裡的門：");
			int num = 0;
			List<Door> list = new List<Door>();
			foreach (KeyValuePair<PPLocationType, List<Door>> item in m_DoorsByLocation)
			{
				list.AddRange(item.Value);
			}
			list.AddRange(m_CharacterDoors);
			foreach (Door item2 in list)
			{
				if (!item2.IsElevator && HasRowArrivingAt(item2.TriggerId, destination))
				{
					num++;
					PPLocationType doorLocation = GetDoorLocation(item2);
					if (item2.IsCharacter)
					{
						sb.AppendLine((doorLocation == PPLocationType.None) ? ("● NPC " + item2.TriggerId + "（現在沒出現在任何地方）") : $"● NPC {item2.TriggerId}（現在在 {doorLocation}）");
					}
					else
					{
						sb.AppendLine($"● {item2.TriggerId}（門在 {doorLocation}）");
					}
					if (doorLocation != PPLocationType.None && !result.Reachable.Contains(doorLocation))
					{
						sb.AppendLine(string.Format("    {0}所在的 {1} 本身就不可達，可以再查詢 {2}。", item2.IsCharacter ? "NPC" : "門", doorLocation, doorLocation));
					}
					if (!item2.IsCharacter && !IsDoorUsable(item2))
					{
						sb.AppendLine("    門目前隱藏中（物件沒啟用，或被作息／事件設定藏起來）。");
					}
					AppendTriggerDiagnosis(sb, item2.TriggerId, destination);
				}
			}
			string[] elevatorPageTriggerIds = PPConst.ElevatorPageTriggerIds;
			foreach (string text in elevatorPageTriggerIds)
			{
				if (HasRowArrivingAt(text, destination))
				{
					num++;
					sb.AppendLine("● 電梯 › " + text);
					if (!result.ElevatorReached)
					{
						sb.AppendLine("    可達範圍內進不了電梯：");
						AppendElevatorEntranceDiagnosis(sb, result);
					}
					AppendTriggerDiagnosis(sb, text, destination);
				}
			}
			if (num == 0)
			{
				sb.AppendLine($"  四條線「目前事件」的劇情表裡，沒有任何一列的 arrive_location_id 是 {destination}。");
				sb.AppendLine("  可能是這個地點本來就沒有門（只靠劇情傳送），或該列在別的事件／還沒填 arrive_location_id。");
			}
		}

		private void AppendTriggerDiagnosis(StringBuilder sb, string triggerId, PPLocationType destination)
		{
			PPStoryModel pPStoryModel = m_StoryManager.TryGetStoryModelByTriggerId(triggerId, verbose: false);
			if (pPStoryModel != null)
			{
				if (pPStoryModel.HasArriveLocation && pPStoryModel.ArriveLocationType == destination)
				{
					sb.AppendLine("    這扇門本身是開的：" + DescribeRow(triggerId, pPStoryModel));
					return;
				}
				string text = (pPStoryModel.HasArriveLocation ? $"這一列通到的是 {pPStoryModel.ArriveLocationType}" : "阻擋列");
				sb.AppendLine("    被 " + DescribeRow(triggerId, pPStoryModel) + " 擋住（" + text + "）");
				sb.AppendLine("    它成立是因為：" + DescribeNeed(pPStoryModel.NeedModel));
				return;
			}
			List<PPStoryModel> storyModelsByTriggerId = m_StoryManager.GetStoryModelsByTriggerId(triggerId);
			for (int num = storyModelsByTriggerId.Count - 1; num >= 0; num--)
			{
				PPStoryModel pPStoryModel2 = storyModelsByTriggerId[num];
				if (pPStoryModel2.HasArriveLocation && pPStoryModel2.ArriveLocationType == destination)
				{
					List<string> list = new List<string>();
					m_StoryManager.CanTriggerStory(pPStoryModel2.NeedModel, triggerId, pPStoryModel2.GetStoryId(triggerTimesPlus: false), pPStoryModel2.Id, verbose: false, list);
					sb.AppendLine("    沒有任何一列成立。優先度最高的放行列 " + DescribeRow(triggerId, pPStoryModel2) + " 不成立：" + ExtractReason(list));
					break;
				}
			}
		}

		private void AppendElevatorEntranceDiagnosis(StringBuilder sb, TraverseResult result)
		{
			int num = 0;
			foreach (PPLocationType item in result.Reachable)
			{
				if (!m_DoorsByLocation.TryGetValue(item, out var value))
				{
					continue;
				}
				foreach (Door item2 in value)
				{
					if (!item2.IsElevator)
					{
						continue;
					}
					num++;
					if (!IsDoorUsable(item2))
					{
						sb.AppendLine($"      {item2.TriggerId}（{item}）：隱藏中");
						continue;
					}
					PPStoryModel pPStoryModel = m_StoryManager.TryGetStoryModelByTriggerId(item2.TriggerId, verbose: false);
					if (pPStoryModel != null)
					{
						sb.AppendLine($"      {item2.TriggerId}（{item}）：被 {DescribeRow(item2.TriggerId, pPStoryModel)} 擋住");
						sb.AppendLine("        成立條件：" + DescribeNeed(pPStoryModel.NeedModel));
					}
				}
			}
			if (num == 0)
			{
				sb.AppendLine("      可達的房間裡沒有電梯。");
			}
		}

		private bool HasRowArrivingAt(string triggerId, PPLocationType destination)
		{
			foreach (PPStoryModel item in m_StoryManager.GetStoryModelsByTriggerId(triggerId))
			{
				if (item.HasArriveLocation && item.ArriveLocationType == destination)
				{
					return true;
				}
			}
			return false;
		}

		private string DescribeRow(string triggerId, PPStoryModel row)
		{
			if (row == null)
			{
				return "沒有列";
			}
			return $"{GetSheetName(triggerId, row)} 列 {row.Id} {row.GetStoryId(triggerTimesPlus: false)}";
		}

		private string GetSheetName(string triggerId, PPStoryModel row)
		{
			if (Contains(m_StoryManager.MainStoryModel, triggerId, row))
			{
				return "main-story";
			}
			if (Contains(m_StoryManager.IoriStoryModel, triggerId, row))
			{
				return "iori-story";
			}
			if (Contains(m_StoryManager.RinStoryModel, triggerId, row))
			{
				return "rin-story";
			}
			if (Contains(m_StoryManager.HimariStoryModel, triggerId, row))
			{
				return "himari-story";
			}
			return "?";
		}

		private static bool Contains(PPCurrentStoryModel current, string triggerId, PPStoryModel row)
		{
			if (current == null || current.EventStoryModel == null)
			{
				return false;
			}
			if (current.EventStoryModel.StoryModels.TryGetValue(triggerId, out var value))
			{
				return value.Contains(row);
			}
			return false;
		}

		private static string DescribeNeed(PPStoryNeedModel need)
		{
			List<string> list = new List<string>();
			if (need.EventIds.Count > 0)
			{
				list.Add("需事件 [" + string.Join(", ", need.EventIds) + "]");
			}
			if (need.ConditionIds.Count > 0)
			{
				list.Add("需條件 [" + string.Join(", ", need.ConditionIds) + "]");
			}
			if (need.ItemIds.Count > 0)
			{
				list.Add("需道具 [" + string.Join(", ", need.ItemIds) + "]");
			}
			if (need.KeyIds.Count > 0)
			{
				list.Add("需關鍵字 [" + string.Join(", ", need.KeyIds) + "]");
			}
			if (need.SkipConditions.Count > 0)
			{
				list.Add("未全滿足 [" + string.Join(", ", need.SkipConditions) + "]");
			}
			if (need.SkipItemIds.Count > 0)
			{
				list.Add("未全持有 [" + string.Join(", ", need.SkipItemIds) + "]");
			}
			if (need.HasWeekday)
			{
				list.Add("星期 [" + string.Join(", ", need.Weekdays) + "]");
			}
			if (need.HasTimeOfDay)
			{
				list.Add("時段 [" + string.Join(", ", need.TimeOfDays) + "]");
			}
			if (need.HasLocationType)
			{
				list.Add($"地點 {need.LocationType}");
			}
			if (need.IsMonitor)
			{
				list.Add("監視中");
			}
			if (list.Count != 0)
			{
				return string.Join("、", list);
			}
			return "無條件（預設列）";
		}

		private static string ExtractReason(List<string> reasons)
		{
			if (reasons == null || reasons.Count == 0)
			{
				return "條件不成立";
			}
			string text = reasons[0];
			int num = text.IndexOf("不符:");
			if (num < 0)
			{
				return text;
			}
			return text.Substring(num + "不符:".Length).Trim();
		}
	}
}
