using System;
using System.Collections.Generic;
using System.Linq;
using PeepingHG2.Event;

namespace PeepingHG2.Model
{
	public class PPGameModel
	{
		public PPSimpleEvent OnGoldChanged;

		private readonly List<int> _requiredPerformancePerLevel;

		private readonly Dictionary<int, List<string>> _conditionIdsPerLevel;

		private readonly HashSet<PPLocationType> m_VisitedLocations = new HashSet<PPLocationType>();

		public int WorkPerformance { get; private set; }

		public int Gold { get; private set; }

		public PPWorkState WorkState { get; private set; }

		public string PlayerName { get; private set; }

		public PPLocationType CurrentLocationType { get; private set; }

		public int CurrentLocationFloor => CurrentLocationType.GetLocationFloor();

		public IReadOnlyCollection<PPLocationType> VisitedLocations => m_VisitedLocations;

		public Dictionary<string, int> CharacterHornyValues { get; private set; }

		public event PPSimpleEvent OnWorkStateChanged;

		public event PPDataEvent<PPWorkState> OnWorkStatePromoted;

		public event PPSimpleEvent OnLocationChanged;

		public event PPSimpleEvent OnHornyValueChanged;

		public event PPDataEvent<PPLocationType> OnLocationFirstVisited;

		public event PPSimpleEvent OnVisitedLocationsReloaded;

		public static PPGameModel Create(PPGameModelSettingsMeta gameModelSettingsMeta)
		{
			return new PPGameModel(gameModelSettingsMeta);
		}

		public bool HasVisited(PPLocationType locationType)
		{
			return m_VisitedLocations.Contains(locationType);
		}

		private bool MarkVisited(PPLocationType locationType)
		{
			if (locationType == PPLocationType.None || locationType == PPLocationType.FixedObject)
			{
				return false;
			}
			return m_VisitedLocations.Add(locationType);
		}

		public void SetVisitedLocations(IEnumerable<PPLocationType> locations)
		{
			m_VisitedLocations.Clear();
			if (locations != null)
			{
				foreach (PPLocationType location in locations)
				{
					MarkVisited(location);
				}
			}
			MarkVisited(CurrentLocationType);
			OnVisitedLocationsReloaded?.Invoke();
		}

		private PPGameModel(PPGameModelSettingsMeta gameModelSettingsMeta)
		{
			WorkPerformance = 0;
			Gold = 0;
			WorkState = PPWorkState.Trainee;
			CurrentLocationType = PPLocationType.F1_Hall;
			MarkVisited(CurrentLocationType);
			CharacterHornyValues = new Dictionary<string, int>();
			_requiredPerformancePerLevel = (from data in gameModelSettingsMeta.WorkStateLevels
				orderby data.workstate
				select data.performance_req).ToList();
			_conditionIdsPerLevel = new Dictionary<int, List<string>>();
			foreach (PPWorkStateLevelRawData workStateLevel in gameModelSettingsMeta.WorkStateLevels)
			{
				if (!_conditionIdsPerLevel.ContainsKey(workStateLevel.workstate))
				{
					_conditionIdsPerLevel.Add(workStateLevel.workstate, workStateLevel.next_condition_ids.ToTrimmedList());
				}
			}
		}

		public void AddWorkPerformance(int performance)
		{
			if (WorkState != PPWorkState.Boss)
			{
				WorkPerformance += performance;
				PromoteIfReached();
			}
		}

		public void ReconcileWorkPerformance(int minimum)
		{
			if (WorkState != PPWorkState.Boss)
			{
				if (WorkPerformance < minimum)
				{
					WorkPerformance = minimum;
				}
				PromoteIfReached();
			}
		}

		private void PromoteIfReached()
		{
			for (int i = (int)(WorkState + 1); i < _requiredPerformancePerLevel.Count && WorkPerformance >= _requiredPerformancePerLevel[i]; i++)
			{
				WorkState = (PPWorkState)i;
				OnWorkStatePromoted?.Invoke(WorkState);
				OnWorkStateChanged?.Invoke();
			}
		}

		public void UpdateGold(int amount)
		{
			Gold += amount;
			if (Gold <= 0)
			{
				Gold = 0;
			}
			OnGoldChanged?.Invoke();
		}

		public bool CheckEnoughGold(int amount)
		{
			return Gold >= amount;
		}

		public int GetRequiredPerformanceForState(PPWorkState state)
		{
			if (state >= PPWorkState.Trainee && (int)state < _requiredPerformancePerLevel.Count)
			{
				return _requiredPerformancePerLevel[(int)state];
			}
			return 0;
		}

		public IReadOnlyList<string> GetNextConditionIdsForState(PPWorkState state)
		{
			if (_conditionIdsPerLevel.TryGetValue((int)state, out var value))
			{
				return value;
			}
			return Array.Empty<string>();
		}

		public int GetRequiredPerformanceForNextState(PPWorkState state)
		{
			int num = (int)(state + 1);
			if (num < _requiredPerformancePerLevel.Count)
			{
				return _requiredPerformancePerLevel[num];
			}
			return _requiredPerformancePerLevel.Last();
		}

		public void UpdatePlayerName(string playerName)
		{
			PlayerName = playerName;
		}

		public void UpdateCurrentLocationType(PPLocationType locationType)
		{
			CurrentLocationType = locationType;
			bool flag = MarkVisited(locationType);
			OnLocationChanged?.Invoke();
			if (flag)
			{
				OnLocationFirstVisited?.Invoke(locationType);
			}
		}

		public void AddHornyValue(string actorId, int amount)
		{
			if (CharacterHornyValues.ContainsKey(actorId))
			{
				CharacterHornyValues[actorId] += amount;
			}
			else
			{
				CharacterHornyValues.Add(actorId, amount);
			}
			OnHornyValueChanged?.Invoke();
		}

		public int GetHornyValue(string actorId)
		{
			if (CharacterHornyValues.TryGetValue(actorId, out var value))
			{
				return value;
			}
			return 0;
		}

		public void Reload(string playerName, int gold, int workPerformance, PPWorkState workState, PPLocationType locationType, Dictionary<string, int> hornyValues = null, IEnumerable<PPLocationType> visitedLocations = null)
		{
			PlayerName = playerName;
			Gold = gold;
			WorkPerformance = workPerformance;
			WorkState = workState;
			CurrentLocationType = locationType;
			m_VisitedLocations.Clear();
			if (visitedLocations != null)
			{
				foreach (PPLocationType visitedLocation in visitedLocations)
				{
					MarkVisited(visitedLocation);
				}
			}
			MarkVisited(CurrentLocationType);
			if (hornyValues != null)
			{
				CharacterHornyValues = new Dictionary<string, int>(hornyValues);
			}
			else
			{
				CharacterHornyValues.Clear();
			}
			OnGoldChanged?.Invoke();
			OnWorkStateChanged?.Invoke();
			OnHornyValueChanged?.Invoke();
			OnVisitedLocationsReloaded?.Invoke();
		}
	}
}
