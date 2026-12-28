using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPCrtFastForwardEffectView : MonoBehaviour
	{
		[SerializeField]
		private PPHoldToFastForwardView m_FastForwardView;

		[Tooltip("掛著 CrtFastForwardNoise 材質的全螢幕 Image。不指定就抓自己身上的")]
		[SerializeField]
		private Graphic m_EffectGraphic;

		[Tooltip("按住時的最大強度。整體存在感的總旋鈕：要「一點風味」就往 0.3~0.5 調，1 = 全力")]
		[Range(0f, 1f)]
		[SerializeField]
		private float m_MaxIntensity = 0.45f;

		[SerializeField]
		private float m_FadeInDuration = 0.12f;

		[SerializeField]
		private float m_FadeOutDuration = 0.25f;

		private static readonly int IntensityId = Shader.PropertyToID("_Intensity");

		private Material m_Material;

		private float m_Intensity;

		private void Reset()
		{
			m_EffectGraphic = GetComponent<Graphic>();
		}

		private void Awake()
		{
			if (m_EffectGraphic == null)
			{
				m_EffectGraphic = GetComponent<Graphic>();
			}
			if (m_EffectGraphic != null)
			{
				m_Material = new Material(m_EffectGraphic.material);
				m_EffectGraphic.material = m_Material;
			}
			ApplyIntensity(0f);
		}

		private void OnDestroy()
		{
			if (m_Material != null)
			{
				Object.Destroy(m_Material);
				m_Material = null;
			}
		}

		private void Update()
		{
			if (!(m_Material == null) && !(m_FastForwardView == null))
			{
				bool isHolding = m_FastForwardView.IsHolding;
				float num = (isHolding ? m_MaxIntensity : 0f);
				if (!Mathf.Approximately(m_Intensity, num))
				{
					float num2 = (isHolding ? m_FadeInDuration : m_FadeOutDuration);
					float maxDelta = ((num2 > 0f) ? (Time.deltaTime / num2) : 1f);
					ApplyIntensity(Mathf.MoveTowards(m_Intensity, num, maxDelta));
				}
			}
		}

		private void ApplyIntensity(float intensity)
		{
			m_Intensity = intensity;
			if (m_Material != null)
			{
				m_Material.SetFloat(IntensityId, intensity);
			}
			if (m_EffectGraphic != null)
			{
				m_EffectGraphic.enabled = intensity > 0f;
			}
		}
	}
}
