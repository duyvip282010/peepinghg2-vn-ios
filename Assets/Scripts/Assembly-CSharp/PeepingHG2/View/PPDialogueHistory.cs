using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPDialogueHistory : SingletonViewRootBase
	{
		private IUILayerManager m_UILayerManager;

		[SerializeField]
		[ParamLabel("對話歷史")]
		private GameObject m_DialogueHistoryViewPrefab;

		private int m_LastHideFrame = -1;

		public static PPDialogueHistory Instance { get; private set; }

		public bool IsOpenOrClosedThisFrame
		{
			get
			{
				if (!m_IsVisible)
				{
					return m_LastHideFrame == Time.frameCount;
				}
				return true;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			Instance = this;
		}

		public void Init(IUILayerManager uILayerManager)
		{
			m_UILayerManager = uILayerManager;
		}

		public void Show()
		{
			PPMenuView_DialogueHistory pPMenuView_DialogueHistory = CreateView<PPMenuView_DialogueHistory>(m_DialogueHistoryViewPrefab);
			pPMenuView_DialogueHistory.Init(m_UILayerManager, this);
			pPMenuView_DialogueHistory.UpdateView(GetHistoryManager()?.GetHistory());
			base.Show(canClickOutside: false);
			pPMenuView_DialogueHistory.OpenPage();
			m_UILayerManager.Refresh();
		}

		public override void Hide(bool disposeChildren = true)
		{
			if (m_IsVisible)
			{
				m_LastHideFrame = Time.frameCount;
			}
			base.Hide(disposeChildren);
		}

		private static PPDialogueHistoryManager GetHistoryManager()
		{
			if (Singleton<PPMainApplication>.Instance != null)
			{
				return Singleton<PPMainApplication>.Instance.DialogueHistoryManager;
			}
			if (Singleton<PPGalleryApplication>.Instance != null)
			{
				return Singleton<PPGalleryApplication>.Instance.DialogueHistoryManager;
			}
			return null;
		}
	}
}
