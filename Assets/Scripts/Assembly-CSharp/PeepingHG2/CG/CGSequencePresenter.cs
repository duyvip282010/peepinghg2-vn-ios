namespace PeepingHG2.CG
{
	public class CGSequencePresenter
	{
		private readonly ICGController _cgController;

		private readonly CGSequenceProvider_Mono _cgSequenceProvider;

		public CGSequencePresenter(ICGController cgController, CGSequenceProvider_Mono cgSequenceProvider)
		{
			_cgController = cgController;
			_cgSequenceProvider = cgSequenceProvider;
			_cgController.AddSequences(CGMode.Story, _cgSequenceProvider.GetStorySequences());
			_cgController.AddSequences(CGMode.Replay, _cgSequenceProvider.GetReplaySequences());
		}
	}
}
