namespace PeepingHG2.Model
{
	public class PPAchievementModel
	{
		public string Id { get; private set; }

		public bool IsUnlocked { get; private set; }

		public static PPAchievementModel Create(string id)
		{
			return new PPAchievementModel(id);
		}

		private PPAchievementModel(string id)
		{
			Id = id;
			IsUnlocked = false;
		}

		public void Unlock()
		{
			IsUnlocked = true;
		}
	}
}
