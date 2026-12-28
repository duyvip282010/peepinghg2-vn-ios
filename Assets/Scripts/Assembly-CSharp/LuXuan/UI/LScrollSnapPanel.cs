using UnityEngine;

namespace LuXuan.UI
{
	[RequireComponent(typeof(RectTransform))]
	public class LScrollSnapPanel : MonoBehaviour, ILScrollSnapPanel
	{
		[Tooltip("要以原本的 localPosition 做為基準，偏移多少來做為實際的貼齊座標。")]
		[SerializeField]
		private Vector2 _snapPositionOffset = Vector2.zero;

		[Tooltip("（選填）根據現在的 Viewport 為中心，來向外做漸變的轉場效果。")]
		[SerializeField]
		private LScrollSnapTransitionMono_Multiple _transition;

		private RectTransform _rectTransform;

		public Vector2 SnapPosition
		{
			get
			{
				return (Vector2)RectTransform.localPosition + _snapPositionOffset;
			}
			set
			{
				RectTransform.localPosition = value - _snapPositionOffset;
			}
		}

		public Vector2 SnapWorldPosition => RectTransform.TransformPoint(_snapPositionOffset);

		public Vector2 Size => new Vector2(RectTransform.rect.width, RectTransform.rect.height);

		private RectTransform RectTransform
		{
			get
			{
				if (_rectTransform == null)
				{
					_rectTransform = GetComponent<RectTransform>();
				}
				return _rectTransform;
			}
		}

		public void Activate(bool active)
		{
			if (gameObject.activeSelf != active)
			{
				gameObject.SetActive(active);
			}
		}

		public void SetParent(Transform parent, int siblingIndex = -1)
		{
			if (!(RectTransform.parent == parent))
			{
				RectTransform.SetParent(parent, worldPositionStays: false);
				if (siblingIndex >= 0)
				{
					RectTransform.SetSiblingIndex(siblingIndex);
				}
			}
		}

		public bool HasTransition()
		{
			return _transition != null;
		}

		public void OnTransition(float offsetFromViewportCenter)
		{
			if (HasTransition())
			{
				_transition.OnTransition(offsetFromViewportCenter);
			}
		}
	}
}
