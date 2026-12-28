using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPInteractableObjView_LocationBased : PPInteractableObjView
	{
		[Space]
		[Header("此物件所屬的區域，玩家不在此區域時將被強制隱藏")]
		[SerializeField]
		private PPLocationType m_OwnerLocationType;

		private PPLocationType m_CurrentLocationType;

		private bool m_HasCurrentLocation;

		public PPLocationType OwnerLocationType => m_OwnerLocationType;

		public void UpdateForCurrentLocation(PPLocationType currentLocationType)
		{
			m_CurrentLocationType = currentLocationType;
			m_HasCurrentLocation = true;
			HandleModelUpdated();
		}

		protected override void HandleModelUpdated()
		{
			if (m_HasCurrentLocation && m_CurrentLocationType != m_OwnerLocationType)
			{
				foreach (PPInteractableObjStateView value in m_StateViewsDic.Values)
				{
					value.SetActive(active: false);
				}
				return;
			}
			base.HandleModelUpdated();
		}
	}
}
