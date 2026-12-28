using LuXuan.SceneManagement;
using LuXuan.SceneManagement.Unity;

namespace PeepingHG2.SceneManagement
{
	public static class SceneTransitionContextConstants
	{
		public static SceneTransitionContext ChangeScene = SceneService_Unity.SceneChangeTransitionContext;

		public static SceneTransitionContext SwitchTimePeriod = new SceneTransitionContext("SwitchTimePeriod");
	}
}
