using UnityEngine;

namespace PeepingHG2.View.TouchGame
{
	public abstract class PPTouchGameLevelMechanic : MonoBehaviour
	{
		public virtual bool BlocksNormalInput => false;

		public virtual void OnGameStart(RectTransform touchZoneRect)
		{
		}

		public virtual void OnTouchDown(int positionIndex)
		{
		}

		public virtual void OnTouchUp(int positionIndex)
		{
		}

		public virtual void OnGameUpdate(float deltaTime)
		{
		}

		public virtual void OnGameEnd(bool success)
		{
		}
	}
}
