using System;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	[Serializable]
	public class PPCursorAvailabilityStyle
	{
		[Header("Image 設定")]
		[SerializeField]
		private bool m_ApplyImageColor = true;

		[SerializeField]
		private Color m_ImageColor = Color.white;

		[SerializeField]
		private bool m_ApplyImageSprite;

		[SerializeField]
		private Sprite m_ImageSprite;

		[Header("Animator 設定")]
		[SerializeField]
		private bool m_SetAnimatorBool;

		[SerializeField]
		private bool m_AnimatorBoolValue = true;

		public void Apply(Image image, Animator animator, string animatorBoolParam)
		{
			if (image != null)
			{
				if (m_ApplyImageColor && image.color != m_ImageColor)
				{
					image.color = m_ImageColor;
				}
				if (m_ApplyImageSprite && image.sprite != m_ImageSprite)
				{
					image.sprite = m_ImageSprite;
				}
			}
			if (m_SetAnimatorBool && animator != null && !string.IsNullOrEmpty(animatorBoolParam))
			{
				animator.SetBool(animatorBoolParam, m_AnimatorBoolValue);
			}
		}
	}
}
