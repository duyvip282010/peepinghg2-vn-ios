using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPPageView_MiniMapRoom : MonoBehaviour
	{
		[SerializeField]
		[ParamLabel("屬於哪個地點")]
		private PPLocationType m_LocationType;

		[SerializeField]
		[ParamLabel("沒去過前隱藏（防劇透用，只有部分房間需要）")]
		private bool m_HideUntilVisited;

		public PPLocationType LocationType => m_LocationType;

		public bool HideUntilVisited => m_HideUntilVisited;

		public void SetVisited(bool visited)
		{
			bool flag = visited || !m_HideUntilVisited;
			if (gameObject.activeSelf != flag)
			{
				gameObject.SetActive(flag);
			}
		}
	}
}
