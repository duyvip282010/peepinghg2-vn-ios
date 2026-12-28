namespace PixelCrushers.QuestMachine
{
	public class PlayerEntityType : EntityType
	{
		public static PlayerEntityType instance;

		private void OnEnable()
		{
			instance = this;
		}
	}
}
