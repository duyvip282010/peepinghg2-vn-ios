using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace PeepingHG2.View.LaserPointerGame
{
	public class PPLaserSceneRenderSettings : MonoBehaviour
	{
		[Serializable]
		public class Snapshot
		{
			[Header("Fog")]
			public bool Fog;

			public Color FogColor = Color.gray;

			public FogMode FogMode = FogMode.ExponentialSquared;

			public float FogDensity = 0.01f;

			public float FogStartDistance;

			public float FogEndDistance = 300f;

			[Header("Ambient")]
			public AmbientMode AmbientMode = AmbientMode.Flat;

			public Color AmbientSkyColor = Color.gray;

			public Color AmbientEquatorColor = Color.gray;

			public Color AmbientGroundColor = Color.gray;

			[Range(0f, 8f)]
			public float AmbientIntensity = 1f;

			[Header("Skybox / Reflection")]
			public Material Skybox;

			public Light Sun;

			public DefaultReflectionMode DefaultReflectionMode;

			public int DefaultReflectionResolution = 128;

			[Range(1f, 5f)]
			public int ReflectionBounces = 1;

			[Range(0f, 1f)]
			public float ReflectionIntensity = 1f;

			public Color SubtractiveShadowColor = new Color(0.42f, 0.478f, 0.627f, 1f);

			public static Snapshot Capture()
			{
				return new Snapshot
				{
					Fog = RenderSettings.fog,
					FogColor = RenderSettings.fogColor,
					FogMode = RenderSettings.fogMode,
					FogDensity = RenderSettings.fogDensity,
					FogStartDistance = RenderSettings.fogStartDistance,
					FogEndDistance = RenderSettings.fogEndDistance,
					AmbientMode = RenderSettings.ambientMode,
					AmbientSkyColor = RenderSettings.ambientSkyColor,
					AmbientEquatorColor = RenderSettings.ambientEquatorColor,
					AmbientGroundColor = RenderSettings.ambientGroundColor,
					AmbientIntensity = RenderSettings.ambientIntensity,
					Skybox = RenderSettings.skybox,
					Sun = RenderSettings.sun,
					DefaultReflectionMode = RenderSettings.defaultReflectionMode,
					DefaultReflectionResolution = RenderSettings.defaultReflectionResolution,
					ReflectionBounces = RenderSettings.reflectionBounces,
					ReflectionIntensity = RenderSettings.reflectionIntensity,
					SubtractiveShadowColor = RenderSettings.subtractiveShadowColor
				};
			}

			public void ApplyToRenderSettings()
			{
				RenderSettings.fog = Fog;
				RenderSettings.fogColor = FogColor;
				RenderSettings.fogMode = FogMode;
				RenderSettings.fogDensity = FogDensity;
				RenderSettings.fogStartDistance = FogStartDistance;
				RenderSettings.fogEndDistance = FogEndDistance;
				RenderSettings.ambientMode = AmbientMode;
				RenderSettings.ambientSkyColor = AmbientSkyColor;
				RenderSettings.ambientEquatorColor = AmbientEquatorColor;
				RenderSettings.ambientGroundColor = AmbientGroundColor;
				RenderSettings.ambientIntensity = AmbientIntensity;
				RenderSettings.skybox = Skybox;
				RenderSettings.sun = Sun;
				RenderSettings.defaultReflectionMode = DefaultReflectionMode;
				RenderSettings.defaultReflectionResolution = DefaultReflectionResolution;
				RenderSettings.reflectionBounces = ReflectionBounces;
				RenderSettings.reflectionIntensity = ReflectionIntensity;
				RenderSettings.subtractiveShadowColor = SubtractiveShadowColor;
			}
		}

		[Tooltip("3D 場景（Rin_Room_LaserGame）的 RenderSettings，小遊戲開啟時套用。用右鍵選單 Capture From Active Scene 抓取。")]
		public Snapshot Values = new Snapshot();

		[Tooltip("套用／還原後呼叫 DynamicGI.UpdateEnvironment() 重算環境光探針。天空盒環境光需要它才會生效；有點花時間，只在開關時各做一次。")]
		public bool UpdateEnvironmentOnApply = true;

		private Snapshot m_Backup;

		public bool IsApplied => m_Backup != null;

		public void Apply()
		{
			if (m_Backup == null)
			{
				m_Backup = Snapshot.Capture();
			}
			Values.ApplyToRenderSettings();
			if (UpdateEnvironmentOnApply)
			{
				DynamicGI.UpdateEnvironment();
			}
		}

		public void Restore()
		{
			if (m_Backup != null)
			{
				m_Backup.ApplyToRenderSettings();
				m_Backup = null;
				if (UpdateEnvironmentOnApply)
				{
					DynamicGI.UpdateEnvironment();
				}
			}
		}

		[ContextMenu("Capture From Active Scene")]
		public void CaptureFromActiveScene()
		{
			Values = Snapshot.Capture();
		}

		private void OnDestroy()
		{
			Restore();
		}
	}
}
