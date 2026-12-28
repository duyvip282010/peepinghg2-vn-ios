namespace PeepingHG2.View.ScaleButtonGame
{
	public interface IPPScaleButtonDelegate
	{
		void OnButtonPressed(PPScaleButton button);

		void OnButtonReleased(PPScaleButton button);

		void OnButtonHoverEnter(PPScaleButton button);

		void OnButtonHoverExit(PPScaleButton button);
	}
}
