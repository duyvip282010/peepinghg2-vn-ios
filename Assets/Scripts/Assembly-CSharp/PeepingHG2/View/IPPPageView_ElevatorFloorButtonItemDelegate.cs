using PeepingHG2.Model;

namespace PeepingHG2.View
{
	public interface IPPPageView_ElevatorFloorButtonItemDelegate
	{
		void OnFloorButtonClick(PPLocationType locationType, string triggerId);
	}
}
