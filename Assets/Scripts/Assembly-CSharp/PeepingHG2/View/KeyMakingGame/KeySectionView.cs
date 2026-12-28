using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View.KeyMakingGame
{
	public class KeySectionView : MonoBehaviour
	{
		[SerializeField]
		private Image m_SectionImage;

		[SerializeField]
		private Sprite m_DefaultSprite;

		[Header("Cut Sprites")]
		[SerializeField]
		private Sprite[] m_RectSprites = new Sprite[3];

		[SerializeField]
		private Sprite[] m_AngularSprites = new Sprite[3];

		[SerializeField]
		private Sprite[] m_CircularSprites = new Sprite[3];

		private bool m_IsCut;

		public bool IsCut => m_IsCut;

		public KeyMakingToolType AppliedTool { get; private set; }

		public int AppliedDepth { get; private set; }

		public void ResetView()
		{
			m_IsCut = false;
			AppliedTool = KeyMakingToolType.Null;
			AppliedDepth = -1;
			m_SectionImage.sprite = m_DefaultSprite;
		}

		public bool ApplyCut(KeyMakingToolType toolType, int depthIndex)
		{
			if (m_IsCut && depthIndex <= AppliedDepth)
			{
				return false;
			}
			Sprite sprite = null;
			switch (toolType)
			{
			case KeyMakingToolType.Rect:
				sprite = m_RectSprites[Mathf.Clamp(depthIndex, 0, 2)];
				break;
			case KeyMakingToolType.Angular:
				sprite = m_AngularSprites[Mathf.Clamp(depthIndex, 0, 2)];
				break;
			case KeyMakingToolType.Circular:
				sprite = m_CircularSprites[Mathf.Clamp(depthIndex, 0, 2)];
				break;
			}
			if (sprite != null)
			{
				m_SectionImage.sprite = sprite;
				m_IsCut = true;
				AppliedTool = toolType;
				AppliedDepth = depthIndex;
				return true;
			}
			return false;
		}
	}
}
