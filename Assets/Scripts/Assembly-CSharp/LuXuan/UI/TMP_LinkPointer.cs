using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace LuXuan.UI
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class TMP_LinkPointer : TMP_LinkShower, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
	{
		[Tooltip("該組件上的 Canvas 的 Render Mode 非 Overlay 時，要使用指定的 Camera 來偵測滑鼠是否與 Link 交錯。")]
		[SerializeField]
		private Camera _targetCamera;

		private Camera _eventCamera;

		[Tooltip("當游標停在 Link 上時的顏色。")]
		[SerializeField]
		private Color32 _linkColor_Hover = new Color(0.28f, 0.59f, 0.75f, 1f);

		[Tooltip("當游標按下 Link 時的顏色。")]
		[SerializeField]
		private Color32 _linkColor_OnDown = new Color(0.24f, 0.24f, 0.65f, 1f);

		private bool _isLinkClicked;

		public Camera TargetCamera
		{
			get
			{
				return _targetCamera;
			}
			set
			{
				_targetCamera = value;
			}
		}

		public Canvas TextCanvas => TMPText.canvas;

		public Camera EventCamera
		{
			get
			{
				if (TextCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
				{
					return null;
				}
				if (_eventCamera == null)
				{
					if (TargetCamera != null)
					{
						_eventCamera = TargetCamera;
						return _eventCamera;
					}
					if (TextCanvas.worldCamera != null)
					{
						_eventCamera = TextCanvas.worldCamera;
						return _eventCamera;
					}
					if (Camera.main != null)
					{
						_eventCamera = Camera.main;
						return _eventCamera;
					}
				}
				return _eventCamera;
			}
		}

		public Color32 LinkColor_Hover
		{
			get
			{
				return _linkColor_Hover;
			}
			set
			{
				_linkColor_Hover = value;
			}
		}

		public Color32 LinkColor_OnDown
		{
			get
			{
				return _linkColor_OnDown;
			}
			set
			{
				_linkColor_OnDown = value;
			}
		}

		public bool IsPointerInside { get; private set; }

		public bool IsPointerDown { get; private set; }

		public int CurrentIntersectingLinkIndex { get; private set; } = -1;

		public TMP_LinkInfo CurrentIntersectingLinkInfo => TMPText.textInfo.linkInfo[CurrentIntersectingLinkIndex];

		public event Action<TMP_LinkInfo> OnLinkClicked;

		protected override void OnDisable()
		{
			base.OnDisable();
			IsPointerDown = false;
			_isLinkClicked = false;
			CurrentIntersectingLinkIndex = -1;
			TMPText.textInfo.ClearAllMeshInfo();
			TMPText.textInfo.linkInfo = new TMP_LinkInfo[0];
		}

		protected override void UpdateColor()
		{
			base.UpdateColor();
			if (!IsPointerInside)
			{
				return;
			}
			CurrentIntersectingLinkIndex = TMP_TextUtilities.FindIntersectingLink(TMPText, PeepingHG2.PPPointerUtil.GetPointerScreenPosition(), EventCamera);
			if (CurrentIntersectingLinkIndex == -1 || !IsLinkPointable(CurrentIntersectingLinkIndex))
			{
				return;
			}
			SetLinkToColor(CurrentIntersectingLinkIndex, LinkColor_Hover);
			if (IsPointerDown)
			{
				SetLinkToColor(CurrentIntersectingLinkIndex, LinkColor_OnDown);
				if (!_isLinkClicked)
				{
					_isLinkClicked = true;
				}
			}
		}

		protected virtual bool IsLinkPointable(int linkIndex)
		{
			return true;
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			if (!IsPointerInside)
			{
				IsPointerInside = true;
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			if (IsPointerInside)
			{
				IsPointerInside = false;
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (!IsPointerDown)
			{
				IsPointerDown = true;
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			if (IsPointerDown)
			{
				IsPointerDown = false;
			}
			if (!_isLinkClicked)
			{
				return;
			}
			_isLinkClicked = false;
			if (CurrentIntersectingLinkIndex != -1)
			{
				TMP_TextInfo textInfo = TMPText.textInfo;
				if (textInfo != null && textInfo.linkCount > 0)
				{
					OnLinkClickedMethod(CurrentIntersectingLinkInfo);
					OnLinkClicked?.Invoke(CurrentIntersectingLinkInfo);
				}
			}
		}

		protected virtual void OnLinkClickedMethod(TMP_LinkInfo linkInfo)
		{
		}
	}
}
