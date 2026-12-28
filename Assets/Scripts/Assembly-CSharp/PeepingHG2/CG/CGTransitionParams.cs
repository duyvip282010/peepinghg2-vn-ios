using System;

namespace PeepingHG2.CG
{
	[Serializable]
	public struct CGTransitionParams
	{
		public bool DontPlayLeaveTransition_OnStart;

		public bool DontPlayEnterTransition_OnStart;

		public bool DontPlayLeaveTransition_OnFinish;

		public bool DontPlayEnterTransition_OnFinish;

		public CGTransitionParams(bool dontPlayLeaveTransition_OnStart, bool dontPlayEnterTransition_OnStart, bool dontPlayLeaveTransition_OnFinish, bool dontPlayEnterTransition_OnFinish)
		{
			DontPlayLeaveTransition_OnStart = dontPlayLeaveTransition_OnStart;
			DontPlayEnterTransition_OnStart = dontPlayEnterTransition_OnStart;
			DontPlayLeaveTransition_OnFinish = dontPlayLeaveTransition_OnFinish;
			DontPlayEnterTransition_OnFinish = dontPlayEnterTransition_OnFinish;
		}
	}
}
