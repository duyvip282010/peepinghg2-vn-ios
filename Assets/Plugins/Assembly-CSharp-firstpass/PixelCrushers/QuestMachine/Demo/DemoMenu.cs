using UnityEngine;

namespace PixelCrushers.QuestMachine.Demo
{
	public class DemoMenu : MonoBehaviour
	{
		public void Awake()
		{
			SaveSystem.sceneLoaded += OnSceneLoaded;
		}

		public void ToggleMenu()
		{
			if (gameObject.activeInHierarchy || (!QuestMachine.defaultQuestJournalUI.isVisible && !QuestMachine.defaultQuestDialogueUI.isVisible))
			{
				GetComponent<UIPanel>().Toggle();
			}
		}

		public void SaveGame()
		{
			SaveSystem.SaveToSlot(1);
			QuestMachine.defaultQuestAlertUI.ShowAlert("Game saved.");
		}

		public void LoadGame()
		{
			QuestMachine.defaultQuestAlertUI.ShowAlert("Loading game.");
			SaveSystem.LoadFromSlot(1);
		}

		private void OnSceneLoaded(string sceneName, int sceneIndex)
		{
			QuestMachineMessages.RefreshUIs(this);
		}

		public void QuitGame()
		{
			Application.Quit();
		}
	}
}
