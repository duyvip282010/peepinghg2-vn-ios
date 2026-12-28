using UnityEngine;

namespace PeepingHG2.View
{
	public class PPBadgeableViewBase : MonoBehaviour
	{
		[SerializeField]
		protected GameObject m_BadgeIcon;

		public void UpdateBadgeIcon(bool isNew)
		{
			if (!(m_BadgeIcon == null))
			{
				m_BadgeIcon.SetActive(isNew);
			}
		}
	}
}
