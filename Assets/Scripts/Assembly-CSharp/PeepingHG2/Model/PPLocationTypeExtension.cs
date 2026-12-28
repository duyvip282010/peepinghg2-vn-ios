namespace PeepingHG2.Model
{
	public static class PPLocationTypeExtension
	{
		public static bool IsShow(this PPLocationType locationType)
		{
			return locationType != PPLocationType.None;
		}

		public static int GetLocationFloor(this PPLocationType locationType)
		{
			switch (locationType)
			{
			case PPLocationType.F1_Hall:
				return 1;
			case PPLocationType.F2_Restaurant:
			case PPLocationType.F2_Lab:
			case PPLocationType.Party_Restaurant:
				return 2;
			case PPLocationType.F3_Office:
			case PPLocationType.F3_Toilet:
			case PPLocationType.F3_Club:
			case PPLocationType.F3_MeetingRoom:
			case PPLocationType.F3_ManagerRoom:
			case PPLocationType.F3_TeaRoom:
			case PPLocationType.F3_Balcony:
			case PPLocationType.F3_Stairs:
			case PPLocationType.F3_Printer:
			case PPLocationType.Party_MeetingRoom:
			case PPLocationType.Party_Office:
				return 3;
			case PPLocationType.F4_Corridor:
			case PPLocationType.F4_Room_Protagonist:
			case PPLocationType.F4_Room_Rin:
			case PPLocationType.F4_Room_Manager:
			case PPLocationType.F4_Room_Iori:
			case PPLocationType.F4_Room_Ann:
			case PPLocationType.F4_secret_tunnel:
				return 4;
			case PPLocationType.F5_BossRoom:
				return 5;
			default:
				return 0;
			}
		}

		public static PPLocationType GetElevatorLandingLocation(this PPLocationType locationType)
		{
			switch (locationType)
			{
			case PPLocationType.B1_Laundry:
				return PPLocationType.B1_Laundry;
			case PPLocationType.Other_Church:
			case PPLocationType.Other_ChurchCorridor:
				return PPLocationType.Other_ChurchCorridor;
			default:
				return locationType.GetLocationFloor() switch
				{
					1 => PPLocationType.F1_Hall, 
					2 => PPLocationType.F2_Restaurant, 
					3 => PPLocationType.F3_Office, 
					4 => PPLocationType.F4_Corridor, 
					5 => PPLocationType.F5_BossRoom, 
					_ => PPLocationType.None, 
				};
			}
		}
	}
}
