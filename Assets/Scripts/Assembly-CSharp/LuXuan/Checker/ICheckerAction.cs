namespace LuXuan.Checker
{
	public interface ICheckerAction
	{
		void OnMeetCondition();

		void OnNotMeetCondition();
	}
}
