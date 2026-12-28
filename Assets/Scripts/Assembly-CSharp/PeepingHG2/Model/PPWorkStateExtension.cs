namespace PeepingHG2.Model
{
	public static class PPWorkStateExtension
	{
		public static string ToLocalizedKey(this PPWorkState workState)
		{
			return workState switch
			{
				PPWorkState.Staff => "TaskSystem_Clerk", 
				PPWorkState.Manager => "TaskSystem_Manager", 
				PPWorkState.Boss => "TaskSystem_CEO", 
				_ => "TaskSystem_Trainee", 
			};
		}

		public static string ToLocalizedText(this PPWorkState workState)
		{
			return PPExtension.GetUILocalizedText(workState.ToLocalizedKey());
		}
	}
}
