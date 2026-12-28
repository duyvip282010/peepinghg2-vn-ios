using LuXuan.UI;
using PeepingHG2.Attributes;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace PeepingHG2.View
{
	public class PPPageView_MiniMapItem : MonoBehaviour
	{
		[SerializeField]
		[ParamLabel("地點（決定可不可傳）")]
		private PPLocationType m_LocationType;

		[EntranceName]
		[SerializeField]
		[ParamLabel("落點入口（選填）")]
		private string m_EntranceName;

		[SerializeField]
		[ParamLabel("顯示名稱（標籤與確認彈窗共用）")]
		private LocalizedString m_DisplayName;

		[Tooltip("選填。填了就不觸發通往這裡的那扇門，改直接播這棵樹（純傳送）。給「門」其實是一段 NPC 演出的地點用，例如凜的陽台（多練的禮服橋段）。可不可傳的判定不變，只換執行方式。")]
		[SerializeField]
		[ParamLabel("可傳送時改播這棵樹（跳過門的演出，選填）")]
		private string m_DirectTravelStoryId;

		[Header("UI References")]
		[SerializeField]
		private LButton m_Button;

		[SerializeField]
		[ParamLabel("名稱文字（選填）")]
		private LocalizeStringEvent m_NameText;

		[SerializeField]
		[ParamLabel("可傳送時顯示")]
		private GameObject m_ReachableIcon;

		[SerializeField]
		[ParamLabel("不可傳送時顯示")]
		private GameObject m_BlockedIcon;

		private IPPPageView_MiniMapItemDelegate m_Delegate;

		public PPLocationType LocationType => m_LocationType;

		public string EntranceName => m_EntranceName;

		public LocalizedString DisplayName => m_DisplayName;

		public string DirectTravelStoryId => m_DirectTravelStoryId;

		public bool IsReachable { get; private set; }

		public void Init(IPPPageView_MiniMapItemDelegate d)
		{
			m_Delegate = d;
			if (m_Button != null)
			{
				m_Button.OnClick -= HandleClick;
				m_Button.OnClick += HandleClick;
			}
			if (m_NameText != null && m_DisplayName != null && !m_DisplayName.IsEmpty)
			{
				m_NameText.StringReference = m_DisplayName;
			}
		}

		private void OnDestroy()
		{
			if (m_Button != null)
			{
				m_Button.OnClick -= HandleClick;
			}
		}

		public void SetVisited(bool visited)
		{
			if (gameObject.activeSelf != visited)
			{
				gameObject.SetActive(visited);
			}
		}

		public void SetReachable(bool reachable)
		{
			IsReachable = reachable;
			if (m_ReachableIcon != null)
			{
				m_ReachableIcon.SetActive(reachable);
			}
			if (m_BlockedIcon != null)
			{
				m_BlockedIcon.SetActive(!reachable);
			}
			if (m_Button != null)
			{
				m_Button.interactable = reachable;
			}
		}

		public void HandleClick()
		{
			if (IsReachable)
			{
				m_Delegate?.OnMiniMapItemClicked(this);
			}
		}
	}
}
