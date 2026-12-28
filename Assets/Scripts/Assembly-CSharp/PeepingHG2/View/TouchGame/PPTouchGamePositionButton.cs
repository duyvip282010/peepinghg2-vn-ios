using System;
using LuXuan.UI;
using UnityEngine;

namespace PeepingHG2.View.TouchGame
{
	public class PPTouchGamePositionButton : MonoBehaviour
	{
		[SerializeField]
		private LToggle m_Toggle;

		public LToggle Toggle => m_Toggle;

		public void Setup(Sprite icon, bool interactable, Action onSelected)
		{
			if (m_Toggle.image != null)
			{
				m_Toggle.image.sprite = icon;
			}
			m_Toggle.interactable = interactable;
			m_Toggle.SetOnSwitchAction((bool isOn) =>
			{
				if (isOn)
				{
					onSelected();
				}
			});
		}
	}
}
