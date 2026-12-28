namespace PeepingHG2.View
{
	public interface IPPMenuView_TempBagItemSelectedDelegate
	{
		bool IsButtonActive(string itemId);

		void OnUseItem(string itemId);
	}
}
