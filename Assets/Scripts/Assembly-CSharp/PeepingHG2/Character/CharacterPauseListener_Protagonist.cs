using LuXuan.Pause;
using PeepingHG2.Pause;

namespace PeepingHG2.Character
{
	public class CharacterPauseListener_Protagonist : IPauseListener
	{
		private readonly CharacterView_Protagonist _view;

		public CharacterPauseListener_Protagonist(CharacterView_Protagonist view)
		{
			_view = view;
		}

		public void OnPause(PauseDetails details)
		{
			_view.SetControllable(controllable: false);
		}

		public void OnResume(PauseDetails details)
		{
			_view.SetControllable(controllable: true);
			_view.MoveWithInputAction();
		}

		public void OnPauseLayer(PauseLayer layer)
		{
			if (!(layer == PauseLayerConstants.None) && !(layer == PauseLayerConstants.Teleport))
			{
				_view.Movement.StopMove();
				_view.MoveAI.StopSearchPath();
			}
		}

		public void OnResumeLayer(PauseLayer layer)
		{
		}
	}
}
