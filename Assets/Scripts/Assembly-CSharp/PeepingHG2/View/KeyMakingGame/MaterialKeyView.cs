using UnityEngine;

namespace PeepingHG2.View.KeyMakingGame
{
	public class MaterialKeyView : MonoBehaviour
	{
		[SerializeField]
		private Animator m_Animator;

		[Header("State")]
		[SerializeField]
		private KeySectionView[] m_Sections;

		[SerializeField]
		private KeyCuttingZone[] m_Zones;

		public KeySectionView[] Sections => m_Sections;

		public KeyCuttingZone[] Zones => m_Zones;

		public Animator Animator => m_Animator;

		public void PlayEnter()
		{
			if ((bool)m_Animator)
			{
				m_Animator.SetTrigger("Enter");
			}
		}

		public void PlayDiscard()
		{
			if ((bool)m_Animator)
			{
				m_Animator.SetTrigger("Discard");
			}
		}
	}
}
