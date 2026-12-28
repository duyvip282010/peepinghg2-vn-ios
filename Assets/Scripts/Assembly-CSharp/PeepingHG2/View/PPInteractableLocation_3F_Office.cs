using UnityEngine;

namespace PeepingHG2.View
{
	public class PPInteractableLocation_3F_Office : PPInteractableLocation
	{
		[SerializeField]
		private PPEnvironment_PlayerComputer_Mark m_PlayerComputerMark;

		public override void Reload()
		{
			base.Reload();
			m_PlayerComputerMark.Init();
		}
	}
}
