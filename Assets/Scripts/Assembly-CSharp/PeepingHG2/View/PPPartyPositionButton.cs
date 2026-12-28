using System;
using LuXuan.UI;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPPartyPositionButton : MonoBehaviour
	{
		[SerializeField]
		private LButton m_Button;

		[SerializeField]
		private Image m_IconImage;

		[Tooltip("目前體位的選取指示")]
		[SerializeField]
		private GameObject m_SelectedIndicator;

		[Tooltip("Post-Climax 時亮起的強調效果，提示玩家可按下重新開始")]
		[SerializeField]
		private GameObject m_EmphasisEffect;

		private Action m_OnClick;

		public void Init(Sprite icon, Action onClick)
		{
			if (m_IconImage != null)
			{
				m_IconImage.sprite = icon;
			}
			m_OnClick = onClick;
			m_Button.ClearOnClick();
			m_Button.OnClick += HandleClick;
			SetSelected(selected: false);
			SetEmphasis(emphasis: false);
		}

		private void HandleClick()
		{
			m_OnClick?.Invoke();
		}

		public void SetSelected(bool selected)
		{
			if (m_SelectedIndicator != null)
			{
				m_SelectedIndicator.SetActive(selected);
			}
		}

		public void SetEmphasis(bool emphasis)
		{
			if (m_EmphasisEffect != null)
			{
				m_EmphasisEffect.SetActive(emphasis);
			}
		}

		private void OnDestroy()
		{
			if (m_Button != null)
			{
				m_Button.OnClick -= HandleClick;
			}
		}
	}
}
