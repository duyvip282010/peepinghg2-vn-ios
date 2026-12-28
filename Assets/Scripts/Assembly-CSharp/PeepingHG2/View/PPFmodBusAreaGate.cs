using System.Collections.Generic;
using Common.Utilities;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using PeepingHG2.Character;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPFmodBusAreaGate : MonoBehaviour
	{
		[Tooltip("要控制的 FMOD group bus，例如 bus:/Area_Restaurant。這條 bus 只給這個區域用。")]
		[SerializeField]
		private string m_BusPath = "bus:/";

		[Header("區域（世界座標，選到物件時可在 Scene 視窗拖框）")]
		[Tooltip("矩形中心相對於本物件位置的偏移")]
		[SerializeField]
		private Vector2 m_CenterOffset = Vector2.zero;

		[Tooltip("矩形寬高。主角在矩形內時音量 = 1")]
		[SerializeField]
		private Vector2 m_Size = new Vector2(4f, 3f);

		[Tooltip("勾選後，主角不在區內、但主攝影機中心在矩形內時也聽得到（偷看、監視器）。\n停在電腦桌面時不算，鏡頭也不吃衰減距離：只分框內 / 框外。")]
		[SerializeField]
		private bool m_IncludeCamera;

		[Header("衰減")]
		[Tooltip("從矩形邊緣往外算，到這個距離音量降到 0")]
		[SerializeField]
		[Min(0f)]
		private float m_FalloffDistance = 2f;

		[Tooltip("X = 離開矩形的距離 / 衰減距離（0~1），Y = 音量（0~1）。預設前段掉得快")]
		[SerializeField]
		private AnimationCurve m_FalloffCurve = new AnimationCurve(new Keyframe(0f, 1f, 0f, -2.5f), new Keyframe(1f, 0f, 0f, 0f));

		[Tooltip("音量追上目標值所需秒數，避免傳送瞬移時音量突跳。0 = 立即")]
		[SerializeField]
		[Min(0f)]
		private float m_SmoothTime = 0.2f;

		[Header("壓低其他 bus（選填）")]
		[Tooltip("這區有聲音時要壓低的 group bus，例如 bus:/BGM。留空 = 不壓。\n不能填這個閘自己的 bus，也不能填 bus:/（主 bus）")]
		[SerializeField]
		private string m_DuckBusPath = "";

		[Tooltip("主角在框內（這區音量 = 1）時，被壓的 bus 音量。框外依衰減曲線反向淡回 1")]
		[SerializeField]
		[Range(0f, 1f)]
		private float m_DuckVolume = 0.2f;

		[Tooltip("往下壓的秒數（從 1 壓到底需要的時間），傳送瞬移時才明顯")]
		[SerializeField]
		[Min(0f)]
		private float m_DuckAttack = 0.15f;

		[Tooltip("回復的秒數（從底回到 1 需要的時間）")]
		[SerializeField]
		[Min(0f)]
		private float m_DuckRelease = 0.8f;

		private Bus m_Bus;

		private bool m_HasBus;

		private bool m_HasAppliedOnce;

		private float m_CurrentVolume = 1f;

		private float m_CurrentDuck = 1f;

		private bool m_HasDuckOnce;

		private string m_RequestedDuckPath;

		private static readonly Dictionary<string, Dictionary<PPFmodBusAreaGate, float>> s_DuckRequests = new Dictionary<string, Dictionary<PPFmodBusAreaGate, float>>();

		public string BusPath => m_BusPath;

		public string DuckBusPath => m_DuckBusPath;

		public float FalloffDistance
		{
			get
			{
				return m_FalloffDistance;
			}
			set
			{
				m_FalloffDistance = Mathf.Max(0f, value);
			}
		}

		public Vector2 Size
		{
			get
			{
				return m_Size;
			}
			set
			{
				m_Size = new Vector2(Mathf.Max(0f, value.x), Mathf.Max(0f, value.y));
			}
		}

		public Vector2 Center
		{
			get
			{
				return (Vector2)transform.position + m_CenterOffset;
			}
			set
			{
				m_CenterOffset = value - (Vector2)transform.position;
			}
		}

		private bool HasDuckBus
		{
			get
			{
				if (!string.IsNullOrEmpty(m_DuckBusPath) && m_DuckBusPath != "bus:/")
				{
					return m_DuckBusPath != m_BusPath;
				}
				return false;
			}
		}

		private void OnEnable()
		{
			m_HasAppliedOnce = false;
		}

		private void OnDisable()
		{
			if (m_HasBus && m_Bus.isValid())
			{
				m_Bus.setVolume(1f);
			}
			m_CurrentVolume = 1f;
			m_HasAppliedOnce = false;
			ClearDuckRequest();
			m_CurrentDuck = 1f;
			m_HasDuckOnce = false;
		}

		private void Update()
		{
			if (!TryResolveBus())
			{
				UpdateDuck(0f);
				return;
			}
			float num = EvaluateTargetVolume();
			UpdateDuck(IsBusPlaying() ? num : 0f);
			if (!m_HasAppliedOnce || m_SmoothTime <= 0f)
			{
				m_CurrentVolume = num;
				m_HasAppliedOnce = true;
			}
			else
			{
				m_CurrentVolume = Mathf.MoveTowards(m_CurrentVolume, num, Time.unscaledDeltaTime / m_SmoothTime);
			}
			m_Bus.setVolume(m_CurrentVolume);
		}

		private bool TryResolveBus()
		{
			if (m_HasBus && m_Bus.isValid())
			{
				return true;
			}
			m_HasBus = false;
			if (string.IsNullOrEmpty(m_BusPath) || m_BusPath == "bus:/")
			{
				return false;
			}
			if (!RuntimeManager.IsInitialized)
			{
				return false;
			}
			if (RuntimeManager.StudioSystem.getBus(m_BusPath, out m_Bus) != RESULT.OK || !m_Bus.isValid())
			{
				return false;
			}
			m_HasBus = true;
			return true;
		}

		private float EvaluateTargetVolume()
		{
			PPSceneFinder instance = Singleton<PPSceneFinder>.Instance;
			CharacterView_Protagonist characterView_Protagonist = ((instance != null) ? instance.PlayerView : null);
			if (characterView_Protagonist == null)
			{
				return 1f;
			}
			if (m_IncludeCamera && IsCameraInArea())
			{
				return 1f;
			}
			float num = DistanceToArea(characterView_Protagonist.transform.position);
			if (num <= 0f)
			{
				return 1f;
			}
			if (m_FalloffDistance <= 0f)
			{
				return 0f;
			}
			float num2 = num / m_FalloffDistance;
			if (num2 >= 1f)
			{
				return 0f;
			}
			return Mathf.Clamp01((m_FalloffCurve != null) ? m_FalloffCurve.Evaluate(num2) : (1f - num2));
		}

		private bool IsCameraInArea()
		{
			UnityEngine.Camera main = UnityEngine.Camera.main;
			if (main != null && DistanceToArea(main.transform.position) <= 0f)
			{
				return PPScreenVisibility.IsWorldVisible();
			}
			return false;
		}

		private bool IsBusPlaying()
		{
			if (m_Bus.getChannelGroup(out var group) != RESULT.OK || !group.hasHandle())
			{
				return false;
			}
			bool isplaying;
			return (group.isPlaying(out isplaying) == RESULT.OK) & isplaying;
		}

		private void UpdateDuck(float areaVolume)
		{
			if (m_RequestedDuckPath != null && m_RequestedDuckPath != m_DuckBusPath)
			{
				ClearDuckRequest();
			}
			if (HasDuckBus)
			{
				float num = Mathf.Lerp(1f, m_DuckVolume, areaVolume);
				if (!m_HasDuckOnce)
				{
					m_CurrentDuck = num;
					m_HasDuckOnce = true;
				}
				else
				{
					float num2 = ((num < m_CurrentDuck) ? m_DuckAttack : m_DuckRelease);
					m_CurrentDuck = ((num2 <= 0f) ? num : Mathf.MoveTowards(m_CurrentDuck, num, Time.unscaledDeltaTime / num2));
				}
				m_RequestedDuckPath = m_DuckBusPath;
				s_DuckRequests.TryGetValue(m_DuckBusPath, out var value);
				if (value == null)
				{
					value = new Dictionary<PPFmodBusAreaGate, float>();
					s_DuckRequests[m_DuckBusPath] = value;
				}
				value[this] = m_CurrentDuck;
				ApplyDuck(m_DuckBusPath, value);
			}
		}

		private void ClearDuckRequest()
		{
			if (m_RequestedDuckPath == null)
			{
				return;
			}
			string requestedDuckPath = m_RequestedDuckPath;
			m_RequestedDuckPath = null;
			if (s_DuckRequests.TryGetValue(requestedDuckPath, out var value))
			{
				value.Remove(this);
				ApplyDuck(requestedDuckPath, value);
				if (value.Count == 0)
				{
					s_DuckRequests.Remove(requestedDuckPath);
				}
			}
		}

		private static void ApplyDuck(string path, Dictionary<PPFmodBusAreaGate, float> requests)
		{
			if (!RuntimeManager.IsInitialized || RuntimeManager.StudioSystem.getBus(path, out var bus) != RESULT.OK || !bus.isValid())
			{
				return;
			}
			float num = 1f;
			foreach (float value in requests.Values)
			{
				num = Mathf.Min(num, value);
			}
			bus.setVolume(num);
		}

		public float DistanceToArea(Vector2 point)
		{
			Vector2 vector = m_Size * 0.5f;
			Vector2 vector2 = point - Center;
			float num = Mathf.Max(Mathf.Abs(vector2.x) - vector.x, 0f);
			float num2 = Mathf.Max(Mathf.Abs(vector2.y) - vector.y, 0f);
			return Mathf.Sqrt(num * num + num2 * num2);
		}
	}
}
