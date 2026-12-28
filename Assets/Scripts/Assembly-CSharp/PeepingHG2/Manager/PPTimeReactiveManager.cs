using PeepingHG2.Event;
using PeepingHG2.SaveSystem;
using PeepingHG2.View;

namespace PeepingHG2.Manager
{
	public class PPTimeReactiveManager : PPMangerBase
	{
		private PPSceneFinder _sceneFinder;

		public static PPTimeReactiveManager Create(PPSceneFinder sceneFinder)
		{
			return new PPTimeReactiveManager(sceneFinder);
		}

		private PPTimeReactiveManager(PPSceneFinder sceneFinder)
		{
			_sceneFinder = sceneFinder;
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			if (_sceneFinder.TimeReactiveLocations != null)
			{
				foreach (PPTimeReactiveLocation timeReactiveLocation in _sceneFinder.TimeReactiveLocations)
				{
					timeReactiveLocation.Init();
				}
			}
			finish?.Invoke();
		}
	}
}
