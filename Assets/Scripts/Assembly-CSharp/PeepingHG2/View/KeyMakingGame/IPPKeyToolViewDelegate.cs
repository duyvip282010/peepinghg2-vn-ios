namespace PeepingHG2.View.KeyMakingGame
{
	public interface IPPKeyToolViewDelegate
	{
		void OnToolClicked(KeyToolView tool);

		void OnToolHoverEnter(KeyToolView tool);

		void OnToolHoverExit(KeyToolView tool);
	}
}
