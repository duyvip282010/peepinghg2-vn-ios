using System.Collections.Generic;
using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPPetCameraView : CanvasOpenClose, IPPPetCameraVideoButtonDelegate
	{
		[SerializeField]
		private GameObject m_FirstFocusWhenInteractable;

		[Header("右側內容切換")]
		[Tooltip("Live View 靜態畫面容器。蓋在歷史網格之上，只控制它的開關；開啟時會壓暗下方的歷史網格。")]
		[SerializeField]
		private GameObject m_LiveViewContainer;

		[Header("影片網格（固定 6 格）")]
		[SerializeField]
		private List<PPPetCameraVideoButton> m_VideoButtons = new List<PPPetCameraVideoButton>();

		[Header("播放彈窗")]
		[Tooltip("影片播放彈窗 prefab（需掛 PPPetCameraPlayerView）。")]
		[SerializeField]
		private GameObject m_PlayerViewPrefab;

		private PPPetCameraManager m_PetCameraManager;

		private PPPetCameraPlayerView m_ActivePlayer;

		private string m_ActiveVideoId;

		public override GameObject FirstFocusWhenInteractable => m_FirstFocusWhenInteractable;

		public override void Initialize(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
			if (Singleton<PPMainApplication>.Instance != null)
			{
				m_PetCameraManager = Singleton<PPMainApplication>.Instance.PetCameraManager;
			}
			foreach (PPPetCameraVideoButton videoButton in m_VideoButtons)
			{
				if (videoButton != null)
				{
					videoButton.Init(this);
				}
			}
		}

		public void UpdateView()
		{
			PopulateGrid();
		}

		private void PopulateGrid()
		{
			List<PPPetCameraVideoMeta> list = ((m_PetCameraManager != null) ? m_PetCameraManager.GetUnlockedVideos() : new List<PPPetCameraVideoMeta>());
			for (int i = 0; i < m_VideoButtons.Count; i++)
			{
				PPPetCameraVideoButton pPPetCameraVideoButton = m_VideoButtons[i];
				if (!(pPPetCameraVideoButton == null))
				{
					if (i < list.Count)
					{
						pPPetCameraVideoButton.Setup(list[i]);
					}
					else
					{
						pPPetCameraVideoButton.Hide();
					}
				}
			}
		}

		public void HandleOnHistoryClick()
		{
			if (m_LiveViewContainer != null)
			{
				m_LiveViewContainer.SetActive(value: false);
			}
		}

		public void HandleOnCloseClick()
		{
			OnCancel();
		}

		void IPPPetCameraVideoButtonDelegate.OnPetCameraVideoButtonClicked(PPPetCameraVideoButton button)
		{
			if (!(button == null) && m_PetCameraManager != null)
			{
				PPPetCameraVideoMeta pPPetCameraVideoMeta = m_PetCameraManager.TryGetVideo(button.VideoId);
				if (pPPetCameraVideoMeta != null)
				{
					OpenPlayer(pPPetCameraVideoMeta);
					m_PetCameraManager.MarkWatched(pPPetCameraVideoMeta.Id);
				}
			}
		}

		private void OpenPlayer(PPPetCameraVideoMeta video)
		{
			if (m_ActivePlayer != null)
			{
				if (!(m_ActiveVideoId == video.Id))
				{
					m_ActiveVideoId = video.Id;
					m_ActivePlayer.Setup(video);
				}
				return;
			}
			if (m_PlayerViewPrefab == null)
			{
				PPLog.Error("[PPPetCameraView] Player view prefab 未設定。", this);
				return;
			}
			GameObject gameObject = Object.Instantiate(m_PlayerViewPrefab, transform);
			if (!gameObject.TryGetComponent<PPPetCameraPlayerView>(out var component))
			{
				PPLog.Error("[PPPetCameraView] Prefab " + m_PlayerViewPrefab.name + " 缺少 PPPetCameraPlayerView。", m_PlayerViewPrefab);
				Object.Destroy(gameObject);
				return;
			}
			m_ActivePlayer = component;
			m_ActiveVideoId = video.Id;
			component.Initialize(_uILayerManager);
			component.StoryTriggerEnabled = true;
			component.Setup(video);
			component.Open();
		}

		public override void OnCancel()
		{
			Close();
			Object.Destroy(gameObject);
		}
	}
}
