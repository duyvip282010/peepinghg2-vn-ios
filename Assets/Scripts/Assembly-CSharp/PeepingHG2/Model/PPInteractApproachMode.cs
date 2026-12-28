using UnityEngine;

namespace PeepingHG2.Model
{
	public enum PPInteractApproachMode
	{
		[InspectorName("離主角最近的點")]
		ClosestToPlayer = 0,
		[InspectorName("離滑鼠點擊位置最近的點")]
		ClosestToMouse = 1
	}
}
