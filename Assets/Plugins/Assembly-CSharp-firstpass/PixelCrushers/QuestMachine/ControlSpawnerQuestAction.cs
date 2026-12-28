using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class ControlSpawnerQuestAction : QuestAction
	{
		public enum ControlState
		{
			Start = 0,
			Stop = 1,
			Despawn = 2
		}

		[Tooltip("Name of spawner to control.")]
		[SerializeField]
		private StringField m_spawnerName;

		[Tooltip("New state.")]
		[SerializeField]
		private ControlState m_state;

		public StringField spawnerName
		{
			get
			{
				return m_spawnerName;
			}
			set
			{
				m_spawnerName = value;
			}
		}

		public ControlState state
		{
			get
			{
				return m_state;
			}
			set
			{
				m_state = value;
			}
		}

		public override string GetEditorName()
		{
			if (StringField.IsNullOrEmpty(spawnerName))
			{
				return "Control Spawner";
			}
			return "Control Spawner: " + state.ToString() + " " + spawnerName;
		}

		public override void Execute()
		{
			switch (state)
			{
			case ControlState.Start:
				QuestMachineMessages.StartSpawner(spawnerName);
				break;
			case ControlState.Stop:
				QuestMachineMessages.StopSpawner(spawnerName);
				break;
			case ControlState.Despawn:
				QuestMachineMessages.DespawnSpawner(spawnerName);
				break;
			}
		}
	}
}
