using System.Collections.Generic;

namespace PixelCrushers.QuestMachine
{
	public class Plan
	{
		public List<PlanStep> steps;

		public WorldModel worldModel;

		public Plan(Plan plan, PlanStep step, WorldModel worldModel)
		{
			steps = new List<PlanStep>();
			if (plan != null)
			{
				steps.AddRange(plan.steps);
			}
			if (step != null)
			{
				steps.Add(step);
			}
			this.worldModel = worldModel;
		}

		public override string ToString()
		{
			string text = string.Empty;
			for (int i = 0; i < steps.Count; i++)
			{
				text = text + steps[i]?.ToString() + ", ";
			}
			return text + ">";
		}
	}
}
