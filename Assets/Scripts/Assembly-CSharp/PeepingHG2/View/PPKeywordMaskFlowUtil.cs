using System;
using LuXuan.UI;
using UnityEngine;

namespace PeepingHG2.View
{
	public static class PPKeywordMaskFlowUtil
	{
		private static readonly int s_IdleColorId = Shader.PropertyToID("_IdleColor");

		private static readonly int s_HighlightColorId = Shader.PropertyToID("_HighlightColor");

		private static readonly int s_FlowBandId = Shader.PropertyToID("_FlowBand");

		private static readonly int s_FlowStateId = Shader.PropertyToID("_FlowState");

		public static void Apply(Material material, TMP_LinkFlowSettings settings, float emSize, float pixelSize)
		{
			if (!(material == null) && settings != null)
			{
				float unscaledTime = Time.unscaledTime;
				float y = settings.PulseStrength * (0.5f - 0.5f * Mathf.Cos(unscaledTime * settings.PulseFrequency * MathF.PI * 2f));
				material.SetColor(s_IdleColorId, settings.IdleColor);
				material.SetColor(s_HighlightColorId, settings.HighlightColor);
				material.SetVector(s_FlowBandId, new Vector4(Mathf.Max(0.5f, settings.BandSpacing) * emSize, Mathf.Max(0.05f, settings.BandWidth * 0.5f) * emSize, settings.Slant, settings.BandStrength));
				material.SetVector(s_FlowStateId, new Vector4(unscaledTime * settings.Speed * emSize, y, settings.EnableFlow ? 1f : 0f, pixelSize));
			}
		}
	}
}
