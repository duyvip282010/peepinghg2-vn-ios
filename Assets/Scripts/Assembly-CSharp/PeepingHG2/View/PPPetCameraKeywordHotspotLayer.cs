using System.Collections.Generic;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPPetCameraKeywordHotspotLayer : MonoBehaviour
	{
		[Tooltip("影片顯示區（RawImage）。軌跡的比例座標以它的矩形換算，圖層本身大小不影響位置。")]
		[SerializeField]
		private RectTransform m_VideoRect;

		[Tooltip("熱點 prefab（根物件掛 PPPetCameraKeywordHotspot）。生成在本物件底下。")]
		[SerializeField]
		private PPPetCameraKeywordHotspot m_HotspotPrefab;

		private readonly List<PPPetCameraKeywordHotspot> m_Hotspots = new List<PPPetCameraKeywordHotspot>();

		private IPetCameraVideoPlayer m_Player;

		public void Bind(IPetCameraVideoPlayer player)
		{
			m_Player = player;
		}

		public void Setup(IReadOnlyList<PPPetCameraKeywordTrack> tracks)
		{
			Clear();
			if (tracks == null)
			{
				return;
			}
			if (m_HotspotPrefab == null || m_VideoRect == null)
			{
				if (tracks.Count > 0)
				{
					PPLog.Error("[PPPetCameraKeywordHotspotLayer] 熱點 prefab 或影片顯示區未設定。", this);
				}
				return;
			}
			foreach (PPPetCameraKeywordTrack track in tracks)
			{
				if (!(track == null) && !string.IsNullOrEmpty(track.KeywordId))
				{
					PPPetCameraKeywordHotspot pPPetCameraKeywordHotspot = Object.Instantiate(m_HotspotPrefab, transform);
					pPPetCameraKeywordHotspot.Setup(track);
					pPPetCameraKeywordHotspot.gameObject.SetActive(value: false);
					m_Hotspots.Add(pPPetCameraKeywordHotspot);
				}
			}
		}

		private void Clear()
		{
			foreach (PPPetCameraKeywordHotspot hotspot in m_Hotspots)
			{
				if (hotspot != null)
				{
					Object.Destroy(hotspot.gameObject);
				}
			}
			m_Hotspots.Clear();
		}

		private void LateUpdate()
		{
			if (m_Hotspots.Count == 0)
			{
				return;
			}
			long frame = ((m_Player != null) ? m_Player.CurrentFrame : (-1));
			for (int i = 0; i < m_Hotspots.Count; i++)
			{
				PPPetCameraKeywordHotspot pPPetCameraKeywordHotspot = m_Hotspots[i];
				if (pPPetCameraKeywordHotspot != null)
				{
					pPPetCameraKeywordHotspot.Refresh(frame, this);
				}
			}
		}

		public Vector3 VideoToWorld(Vector2 normalized)
		{
			Rect rect = m_VideoRect.rect;
			Vector2 vector = rect.min + Vector2.Scale(normalized, rect.size);
			return m_VideoRect.TransformPoint(vector);
		}
	}
}
