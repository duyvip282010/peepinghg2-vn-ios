using PeepingHG2.Keyword;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPPetCameraKeywordHotspot : MonoBehaviour
	{
		[Tooltip("點擊判定的四邊形（通常是根物件上透明的 PPQuadGraphic，開 Raycast Target）。")]
		[SerializeField]
		private PPQuadGraphic m_HitArea;

		[Tooltip("hover 時顯示的四邊形外框（要同時指給收集器的高亮框欄位）。選填，留空＝hover 只換游標。")]
		[SerializeField]
		private PPQuadGraphic m_Highlight;

		[Tooltip("貼合四邊形、用影片關鍵字流光上色的文字（顯示軌跡的「疊加文字」）。選填。")]
		[SerializeField]
		private PPPetCameraKeywordText m_KeywordText;

		[Tooltip("蒐集特效起點，每格移到四邊形中心（要同時指給收集器的特效起點欄位）。")]
		[SerializeField]
		private Transform m_EffectPoint;

		[Tooltip("關鍵字收集器。")]
		[SerializeField]
		private KeywordCollector_DynamicImage m_Collector;

		private PPPetCameraKeywordTrack m_Track;

		public PPPetCameraKeywordTrack Track => m_Track;

		public void Setup(PPPetCameraKeywordTrack track)
		{
			m_Track = track;
			if (m_Collector != null)
			{
				m_Collector.SetKeywordId((track != null) ? track.KeywordId : string.Empty);
			}
			if (m_KeywordText != null)
			{
				m_KeywordText.SetText((track != null) ? track.KeywordId : string.Empty, (track != null) ? track.OverlayText : string.Empty);
			}
		}

		public void Refresh(long frame, PPPetCameraKeywordHotspotLayer layer)
		{
			PPPetCameraQuadKey quad = default;
			bool flag = m_Track != null && m_Collector != null && m_Collector.HasUncollectedKeyword && m_Track.TryEvaluate(frame, out quad);
			if (gameObject.activeSelf != flag)
			{
				gameObject.SetActive(flag);
			}
			if (flag)
			{
				ApplyQuad(m_HitArea, quad, layer);
				ApplyQuad(m_Highlight, quad, layer);
				if (m_KeywordText != null)
				{
					RectTransform target = (RectTransform)m_KeywordText.transform;
					m_KeywordText.SetQuad(ToLocal(target, layer.VideoToWorld(quad.BottomLeft)), ToLocal(target, layer.VideoToWorld(quad.TopLeft)), ToLocal(target, layer.VideoToWorld(quad.TopRight)), ToLocal(target, layer.VideoToWorld(quad.BottomRight)));
				}
				if (m_EffectPoint != null)
				{
					m_EffectPoint.position = layer.VideoToWorld(quad.Center);
				}
			}
		}

		private static void ApplyQuad(PPQuadGraphic graphic, PPPetCameraQuadKey quad, PPPetCameraKeywordHotspotLayer layer)
		{
			if (!(graphic == null))
			{
				RectTransform rectTransform = graphic.rectTransform;
				graphic.SetCorners(ToLocal(rectTransform, layer.VideoToWorld(quad.BottomLeft)), ToLocal(rectTransform, layer.VideoToWorld(quad.TopLeft)), ToLocal(rectTransform, layer.VideoToWorld(quad.TopRight)), ToLocal(rectTransform, layer.VideoToWorld(quad.BottomRight)));
			}
		}

		private static Vector2 ToLocal(RectTransform target, Vector3 world)
		{
			return target.InverseTransformPoint(world);
		}
	}
}
