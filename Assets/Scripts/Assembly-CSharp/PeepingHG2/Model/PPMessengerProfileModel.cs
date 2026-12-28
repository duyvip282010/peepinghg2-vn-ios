using PeepingHG2.Event;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.Model
{
	public class PPMessengerProfileModel
	{
		public string DisplayName;

		public string StatusMessage;

		public string PortraitId;

		public PPSimpleEvent OnDisplayedNameChanged;

		public PPSimpleEvent OnStatusMessageChanged;

		public PPSimpleEvent OnPortraitIdChanged;

		public PPPortraitDatabase PortraitDatabase;

		public static PPMessengerProfileModel Create(PPPortraitDatabase portraitData, PPMainApplication mainApp)
		{
			return new PPMessengerProfileModel(portraitData, mainApp);
		}

		private PPMessengerProfileModel(PPPortraitDatabase portraitData, PPMainApplication mainApp)
		{
			DisplayName = mainApp.GameManager.GameModel.PlayerName;
			StatusMessage = "Hello!";
			PortraitId = "Default";
			PortraitDatabase = portraitData;
		}

		public void UpdateDisplayName(string newName)
		{
			DisplayName = newName;
			OnDisplayedNameChanged?.Invoke();
		}

		public void UpdateStatusMessage(string newStatusMessage)
		{
			StatusMessage = newStatusMessage;
			OnStatusMessageChanged?.Invoke();
		}

		public void UpdatePortraitId(string newPortraitId)
		{
			PortraitId = newPortraitId;
			OnPortraitIdChanged?.Invoke();
		}

		public void Reload(string displayName, string statusMessage, string portraitId)
		{
			DisplayName = displayName;
			StatusMessage = statusMessage;
			PortraitId = portraitId;
			OnDisplayedNameChanged?.Invoke();
			OnStatusMessageChanged?.Invoke();
			OnPortraitIdChanged?.Invoke();
		}

		public Sprite GetPortraitSprite()
		{
			return PortraitDatabase.GetSpriteById(PortraitId);
		}
	}
}
