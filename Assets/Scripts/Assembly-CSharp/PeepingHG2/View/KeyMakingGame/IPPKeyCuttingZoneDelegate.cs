using UnityEngine;

namespace PeepingHG2.View.KeyMakingGame
{
	public interface IPPKeyCuttingZoneDelegate
	{
		void OnZoneHoverEnter(int section, int depth, RectTransform zoneRect, float snapYOffset);

		void OnZoneHoverExit();

		void OnZoneClick(int section, int depth);
	}
}
