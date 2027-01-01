using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace PeepingHG2.View
{
	[RequireComponent(typeof(TMP_Text))]
	public class PPClozeBlankText : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		[Tooltip("非 Overlay canvas 時，用來偵測滑鼠與 link 交錯的相機。留空會自動取 canvas.worldCamera / Camera.main。")]
		[SerializeField]
		private UnityEngine.Camera m_TargetCamera;

		private TMP_Text m_Text;

		private bool m_IsPointerInside;

		private int m_CurrentHoverLinkIndex = -1;

		public TMP_Text Text
		{
			get
			{
				if (m_Text == null)
				{
					m_Text = GetComponent<TMP_Text>();
				}
				return m_Text;
			}
		}

		private UnityEngine.Camera EventCamera
		{
			get
			{
				Canvas canvas = Text.canvas;
				if (canvas == null)
				{
					return m_TargetCamera;
				}
				if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
				{
					return null;
				}
				if (m_TargetCamera != null)
				{
					return m_TargetCamera;
				}
				if (canvas.worldCamera != null)
				{
					return canvas.worldCamera;
				}
				return UnityEngine.Camera.main;
			}
		}

		public event Action<int> OnBlankClicked;

		public event Action<int> OnHoverBlankChanged;

		public void OnPointerClick(PointerEventData eventData)
		{
			int num = TMP_TextUtilities.FindIntersectingLink(Text, eventData.position, eventData.pressEventCamera);
			if (num >= 0)
			{
				TMP_LinkInfo tMP_LinkInfo = Text.textInfo.linkInfo[num];
				if (int.TryParse(tMP_LinkInfo.GetLinkID(), out var result))
				{
					OnBlankClicked?.Invoke(result);
				}
			}
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			m_IsPointerInside = true;
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			m_IsPointerInside = false;
			SetHoverLink(-1);
		}

		private void Update()
		{
			if (m_IsPointerInside && PPPointerUtil.HasPointer)
			{
				Vector2 vector = PPPointerUtil.GetPointerScreenPosition();
				int hoverLink = TMP_TextUtilities.FindIntersectingLink(Text, vector, EventCamera);
				SetHoverLink(hoverLink);
			}
		}

		private void OnDisable()
		{
			m_IsPointerInside = false;
			SetHoverLink(-1);
		}

		private void SetHoverLink(int linkIndex)
		{
			if (linkIndex != m_CurrentHoverLinkIndex)
			{
				m_CurrentHoverLinkIndex = linkIndex;
				int obj = -1;
				if (linkIndex >= 0 && Text.textInfo != null && linkIndex < Text.textInfo.linkCount && int.TryParse(Text.textInfo.linkInfo[linkIndex].GetLinkID(), out var result))
				{
					obj = result;
				}
				OnHoverBlankChanged?.Invoke(obj);
			}
		}
	}
}
