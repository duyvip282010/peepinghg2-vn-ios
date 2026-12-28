using Common.Utilities;
using PeepingHG2.Manager;

namespace PeepingHG2.Model
{
	public static class PPConditionEvaluator
	{
		public static bool IsSatisfied(PPConditionToken token)
		{
			if (token == null)
			{
				return true;
			}
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance == null)
			{
				return true;
			}
			PPGameManager gameManager = instance.GameManager;
			PPStoryManager storyManager = instance.StoryManager;
			PPGameTimeManager gameTimeManager = instance.GameTimeManager;
			switch (token.TokenType)
			{
			case PPConditionType.Item:
				return gameManager.BagItemDic.ContainsKey(token.ID);
			case PPConditionType.EventID_MainStory:
				return storyManager.MainStoryModel.EventId == token.ID;
			case PPConditionType.EventID_Iori:
				return storyManager.IoriStoryModel.EventId == token.ID;
			case PPConditionType.EventID_Rin:
				return true;
			case PPConditionType.EventID_Himaru:
				return true;
			case PPConditionType.TimePhase:
			{
				PPGameTimeModel gameTime = gameTimeManager.GameTime;
				bool num = token.Weekday == PPWeekday.Any || token.Weekday == gameTime.WeekDay;
				bool flag = token.TimeOfDay == PPTimeOfDay.Any || token.TimeOfDay == gameTime.TimeOfDay;
				return num & flag;
			}
			case PPConditionType.ConditionID:
				return storyManager.HasCompletedConditionId(token.ID);
			default:
				return false;
			}
		}
	}
}
