namespace PixelCrushers.QuestMachine.Demo
{
	public class DemoUpdateItemCounterQuestAction : QuestAction
	{
		[HelpBox("This custom action is for the Demo scene. You can delete the DemoUpdateItemCounterQuestAction script when you're done experimenting with the Demo.", HelpBoxMessageType.Info)]
		public DemoInventory.ItemType itemType;

		public override string GetEditorName()
		{
			return "Update " + itemType.ToString().ToLower() + "s counter with current value in DemoInventory";
		}

		public override void Execute()
		{
			base.Execute();
			QuestCounter questCounter = null;
			switch (itemType)
			{
			case DemoInventory.ItemType.Carrot:
				questCounter = quest.GetCounter("carrots");
				if (questCounter != null)
				{
					questCounter.currentValue = GameObjectUtility.FindFirstObjectByType<DemoInventory>().GetItemCount((int)itemType);
				}
				break;
			case DemoInventory.ItemType.Coin:
				questCounter = quest.GetCounter("coins");
				if (questCounter != null)
				{
					questCounter.currentValue = GameObjectUtility.FindFirstObjectByType<DemoInventory>().GetItemCount((int)itemType);
				}
				break;
			}
		}
	}
}
