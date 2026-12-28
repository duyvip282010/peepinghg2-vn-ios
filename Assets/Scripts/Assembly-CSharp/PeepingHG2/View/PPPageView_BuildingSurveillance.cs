using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPPageView_BuildingSurveillance : PPPageViewBase
	{
		[Header("播放器")]
		[ParamLabel("內嵌播放器")]
		[Tooltip("prefab 裡內嵌的 Player-view（PPPetCameraPlayerView）。")]
		[SerializeField]
		private PPPetCameraPlayerView m_PlayerView;

		[Header("影片設定")]
		[Tooltip("這個頁面播放的影片。Id／標題／縮圖／解鎖條件在這裡用不到，留空即可。")]
		[SerializeField]
		private PPPetCameraVideoMeta m_Video = new PPPetCameraVideoMeta();

		private PPSimpleEvent m_OnComplete;

		private bool m_IsClosed;

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
			if (m_PlayerView != null)
			{
				m_PlayerView.Initialize(uILayerManager);
				m_PlayerView.CancelOverride = OnCancel;
			}
			else
			{
				PPLog.Error("[PPPageView_BuildingSurveillance] 內嵌播放器未設定。", this);
			}
		}

		public void UpdateView(PPSimpleEvent onComplete = null)
		{
			m_OnComplete = onComplete;
			if (m_PlayerView != null)
			{
				m_PlayerView.Setup(m_Video);
			}
		}

		public override void OpenPage()
		{
			base.OpenPage();
			if (m_PlayerView != null)
			{
				m_PlayerView.Open(instant: true, checkIfClosed: true, notify: true, playAudio: false);
			}
		}

		public void HandleOnCloseClick()
		{
			OnCancel();
		}

		public override void OnCancel()
		{
			if (!m_IsClosed)
			{
				m_IsClosed = true;
				if (m_PlayerView != null)
				{
					m_PlayerView.CancelOverride = null;
				}
				base.OnCancel();
				m_OnComplete?.Invoke();
			}
		}
	}
}
