using System;

namespace PixelCrushers.QuestMachine.Demo
{
	public class DemoItemCountQuestCondition : QuestCondition
	{
		[HelpBox("This custom condition is for the Demo scene. You can delete the DemoItemCountQuestCondition script when you're done experimenting with the Demo.", HelpBoxMessageType.Info)]
		public DemoInventory.ItemType itemType;

		public CounterValueConditionMode comparison;

		public QuestNumber requiredValue = new QuestNumber();

		public override string GetEditorName()
		{
			return "DemoInventory has " + comparison.ToString() + " " + requiredValue.GetValue(quest) + " " + itemType;
		}

		public override void StartChecking(System.Action trueAction)
		{
			base.StartChecking(trueAction);
			if (IsTrue())
			{
				SetTrue();
			}
		}

		private bool IsTrue()
		{
			DemoInventory demoInventory = GameObjectUtility.FindFirstObjectByType<DemoInventory>();
			if (demoInventory != null)
			{
				int itemCount = demoInventory.GetItemCount((int)itemType);
				switch (comparison)
				{
				case CounterValueConditionMode.AtLeast:
					if (itemCount >= requiredValue.GetValue(quest))
					{
						return true;
					}
					break;
				case CounterValueConditionMode.AtMost:
					if (itemCount <= requiredValue.GetValue(quest))
					{
						return true;
					}
					break;
				}
			}
			return false;
		}
	}
}
