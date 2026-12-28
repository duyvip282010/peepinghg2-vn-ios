using LuXuan.Pause;

namespace PeepingHG2.CG
{
	public class CGPauseCondition : IPauseCondition
	{
		private readonly ICGService _cgService;

		public CGPauseCondition(ICGService cgService)
		{
			_cgService = cgService;
		}

		public bool CanPause()
		{
			return !_cgService.IsPlaying;
		}
	}
}
