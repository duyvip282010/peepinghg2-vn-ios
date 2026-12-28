using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPBaseCursor : MonoBehaviour
	{
		[SerializeField]
		private PPBaseCursorType m_CursorType;

		[SerializeField]
		private Transform m_RootTransform;

		[SerializeField]
		private GameObject m_RenderGameObject;

		[Header("可用性樣式設定")]
		[SerializeField]
		private bool m_EnableAvailabilityStyles = true;

		[SerializeField]
		private Image m_TargetImage;

		[SerializeField]
		private Animator m_TargetAnimator;

		[Tooltip("Animator 參數，可透過可用性狀態切換。")]
		[SerializeField]
		private string m_AnimatorBoolParameter;

		[SerializeField]
		private PPCursorAvailabilityStyle m_AvailableStyle = new PPCursorAvailabilityStyle();

		[SerializeField]
		private PPCursorAvailabilityStyle m_UnavailableStyle = new PPCursorAvailabilityStyle();

		private bool m_IsAvailable = true;

		public PPBaseCursorType CursorType => m_CursorType;

		public Transform RootTransform => m_RootTransform;

		public GameObject RenderGameObject => m_RenderGameObject;

		public bool IsAvailable => m_IsAvailable;

		public Vector2 Position
		{
			get
			{
				return m_RootTransform.position;
			}
			set
			{
				if (!(m_RootTransform.position == (Vector3)value))
				{
					m_RootTransform.position = value;
					OnPositionChanged(value);
				}
			}
		}

		public bool Visible
		{
			get
			{
				return m_RenderGameObject.activeSelf;
			}
			set
			{
				if (m_RenderGameObject.activeSelf != value)
				{
					m_RenderGameObject.SetActive(value);
					OnVisibleChanged(value);
				}
			}
		}

		protected virtual void Awake()
		{
			if (m_RootTransform == null)
			{
				m_RootTransform = transform;
			}
		}

		protected virtual void OnEnable()
		{
			RefreshAvailabilityStyle();
		}

		public void SetAvailable(bool available, bool forceRefresh = false)
		{
			if (forceRefresh || m_IsAvailable != available)
			{
				m_IsAvailable = available;
				if (!m_EnableAvailabilityStyles)
				{
					OnAvailabilityChanged(available);
				}
				else
				{
					ApplyAvailabilityStyle(available);
				}
			}
		}

		public void RefreshAvailabilityStyle()
		{
			if (m_EnableAvailabilityStyles)
			{
				ApplyAvailabilityStyle(m_IsAvailable);
			}
		}

		private void ApplyAvailabilityStyle(bool available)
		{
			(available ? m_AvailableStyle : m_UnavailableStyle)?.Apply(m_TargetImage, m_TargetAnimator, m_AnimatorBoolParameter);
			OnAvailabilityChanged(available);
		}

		protected virtual void OnPositionChanged(Vector2 position)
		{
		}

		protected virtual void OnVisibleChanged(bool visible)
		{
		}

		protected virtual void OnAvailabilityChanged(bool available)
		{
		}

		public virtual void UpdateCursor()
		{
		}
	}
}
