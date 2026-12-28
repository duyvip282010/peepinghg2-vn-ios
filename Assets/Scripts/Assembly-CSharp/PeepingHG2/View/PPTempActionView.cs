using LuXuan.UI;
using PeepingHG2.Event;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPTempActionView : CanvasOpenClose
	{
		[Space]
		[SerializeField]
		private GameObject m_FirstFocusWhenInteractable;

		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		[SerializeField]
		private TextMeshProUGUI m_DescText;

		private IUILayerManager m_UILayerManager;

		private PPSimpleEvent m_OnClick;

		public static PPTempActionView Instance { get; private set; }

		public override GameObject FirstFocusWhenInteractable => m_FirstFocusWhenInteractable;

		protected void Awake()
		{
			Instance = this;
		}

		public void Init(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
		}

		public void Show(string desc, PPSimpleEvent onClick)
		{
			m_CanvasGroup.SetInteract(active: true, 1f);
			Open(instant: false);
			m_DescText.text = desc;
			m_OnClick = onClick;
		}

		public override void OnCancel()
		{
			Close(instant: false);
		}

		public void HandleClick()
		{
			OnCancel();
			m_OnClick?.Invoke();
		}
	}
}
