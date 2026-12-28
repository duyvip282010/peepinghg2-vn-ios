using UnityEngine;

namespace PeepingHG2.View
{
	public class PPInteractableLocation_3F_Toilet : PPInteractableLocation
	{
		[SerializeField]
		private PPEnvironment_Toilet_Mark[] m_ToiletMark;

		public override void Reload()
		{
			base.Reload();
			PPEnvironment_Toilet_Mark[] toiletMark = m_ToiletMark;
			for (int i = 0; i < toiletMark.Length; i++)
			{
				toiletMark[i].Init();
			}
		}
	}
}
