using System;
using System.Collections.Generic;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPOnomatopoeiaView : MonoBehaviour
	{
		private class Item
		{
			public RectTransform Rect;

			public Image Image;

			public PPOnomatopoeiaDoodleEffect Effect;

			public bool Active;

			public float Age;

			public Vector2 Origin;

			public float VelocityX;

			public PPOnomatopoeiaMotion Motion;

			public List<Sprite> Frames;

			public float FrameRate;

			public bool LoopFrames;

			public int FrameIndex;
		}

		private const float CANVAS_WIDTH = 640f;

		private const float CANVAS_HEIGHT = 360f;

		[SerializeField]
		private PPOnomatopoeiaLibrary m_Library;

		[Tooltip("UI/PPOnomatopoeiaDoodle 材質（手繪抖動）")]
		[SerializeField]
		private Material m_Material;

		[Tooltip("預先建好的字數上限（CG 設定的同時上限超過這個會被截掉）")]
		[SerializeField]
		private int m_PoolSize = 8;

		[Tooltip("新字的出生點跟畫面上其他字至少隔多遠（畫布像素）；試幾次都找不到就照最後一次的位置出")]
		[SerializeField]
		private float m_MinSpacing = 56f;

		[SerializeField]
		private int m_PlacementTries = 6;

		private readonly List<Item> m_Items = new List<Item>();

		private readonly List<PPOnomatopoeiaPick> m_Candidates = new List<PPOnomatopoeiaPick>();

		private PPCGOnomatopoeiaSetting m_Setting;

		private Func<List<PPClimaxCondition>, bool> m_ConditionMatcher;

		private float m_SpawnTimer;

		private float m_Intensity = -1f;

		private string m_LastId;

		private Canvas m_Canvas;

		public bool IsPlaying => m_Setting != null;

		public void Play(PPCGOnomatopoeiaSetting setting, Func<List<PPClimaxCondition>, bool> conditionMatcher)
		{
			bool flag = setting != null && setting.Pool != null && setting.Pool.Count > 0;
			bool flag2 = setting != null && setting.Rules != null && setting.Rules.Count > 0;
			if (setting == null || !setting.Enabled || (!flag && !flag2) || m_Library == null)
			{
				Stop();
				return;
			}
			m_ConditionMatcher = conditionMatcher;
			if (setting != m_Setting)
			{
				Stop();
				EnsureReady();
				m_Setting = setting;
				m_ConditionMatcher = conditionMatcher;
				m_SpawnTimer = RandomInterval() * 0.5f;
			}
		}

		public void Stop()
		{
			m_Setting = null;
			m_ConditionMatcher = null;
			m_LastId = null;
			m_Intensity = -1f;
			foreach (Item item in m_Items)
			{
				Deactivate(item);
			}
		}

		public void SetIntensity(float? normalized)
		{
			m_Intensity = (normalized.HasValue ? Mathf.Clamp01(normalized.Value) : (-1f));
		}

		private void Update()
		{
			float deltaTime = Time.deltaTime;
			foreach (Item item in m_Items)
			{
				if (item.Active)
				{
					UpdateItem(item, deltaTime);
				}
			}
			if (m_Setting == null)
			{
				return;
			}
			m_SpawnTimer -= deltaTime * RateMultiplier();
			if (!(m_SpawnTimer > 0f))
			{
				if (ActiveCount() < Mathf.Min(Mathf.Max(1, m_Setting.MaxCount), m_Items.Count))
				{
					Spawn();
					m_SpawnTimer = RandomInterval();
				}
				else
				{
					m_SpawnTimer = 0.1f;
				}
			}
		}

		private float RateMultiplier()
		{
			if (m_Setting == null || !m_Setting.SliderAffectsRate || m_Intensity < 0f)
			{
				return 1f;
			}
			return Mathf.Lerp(1f, Mathf.Max(0.01f, m_Setting.FastRateMultiplier), m_Intensity);
		}

		private float RandomInterval()
		{
			float num = Mathf.Max(0.05f, Mathf.Min(m_Setting.Interval.x, m_Setting.Interval.y));
			float maxInclusive = Mathf.Max(num, Mathf.Max(m_Setting.Interval.x, m_Setting.Interval.y));
			return UnityEngine.Random.Range(num, maxInclusive);
		}

		private int ActiveCount()
		{
			int num = 0;
			foreach (Item item in m_Items)
			{
				if (item.Active)
				{
					num++;
				}
			}
			return num;
		}

		private void Spawn()
		{
			PPOnomatopoeiaEntry pPOnomatopoeiaEntry = PickEntry();
			if (pPOnomatopoeiaEntry == null)
			{
				return;
			}
			List<PPOnomatopoeiaVariant> list = pPOnomatopoeiaEntry.Variants.FindAll((PPOnomatopoeiaVariant v) => v != null && v.Frames != null && v.Frames.Count > 0);
			if (list.Count == 0)
			{
				return;
			}
			PPOnomatopoeiaVariant pPOnomatopoeiaVariant = list[UnityEngine.Random.Range(0, list.Count)];
			Item item = null;
			foreach (Item item2 in m_Items)
			{
				if (!item2.Active)
				{
					item = item2;
					break;
				}
			}
			if (item != null)
			{
				PPOnomatopoeiaMotion pPOnomatopoeiaMotion = ((m_Setting.OverrideMotion && m_Setting.Motion != null) ? m_Setting.Motion : m_Library.DefaultMotion);
				if (pPOnomatopoeiaMotion != null)
				{
					m_LastId = pPOnomatopoeiaEntry.Id;
					item.Active = true;
					item.Age = 0f;
					item.Origin = PickOrigin(MaxHalfExtent(pPOnomatopoeiaVariant, pPOnomatopoeiaMotion), Mathf.Max(0f, pPOnomatopoeiaMotion.PeakHeight));
					float num = UnityEngine.Random.Range(Mathf.Min(pPOnomatopoeiaMotion.HorizontalSpeed.x, pPOnomatopoeiaMotion.HorizontalSpeed.y), Mathf.Max(pPOnomatopoeiaMotion.HorizontalSpeed.x, pPOnomatopoeiaMotion.HorizontalSpeed.y));
					item.VelocityX = ((UnityEngine.Random.value < 0.5f) ? (0f - num) : num);
					item.Motion = pPOnomatopoeiaMotion;
					item.Frames = pPOnomatopoeiaVariant.Frames;
					item.FrameRate = pPOnomatopoeiaEntry.FrameRate;
					item.LoopFrames = pPOnomatopoeiaEntry.LoopFrames;
					item.FrameIndex = -1;
					item.Effect.Seed = UnityEngine.Random.value;
					item.Rect.gameObject.SetActive(value: true);
					UpdateItem(item, 0f);
				}
			}
		}

		private void CollectCandidates()
		{
			m_Candidates.Clear();
			AddCandidates(m_Setting.Pool);
			if (m_Setting.Rules == null || m_ConditionMatcher == null)
			{
				return;
			}
			foreach (PPOnomatopoeiaRule rule in m_Setting.Rules)
			{
				if (rule != null && m_ConditionMatcher(rule.Conditions))
				{
					AddCandidates(rule.Pool);
				}
			}
		}

		private void AddCandidates(List<PPOnomatopoeiaPick> pool)
		{
			if (pool == null)
			{
				return;
			}
			foreach (PPOnomatopoeiaPick item in pool)
			{
				if (item != null && !(item.Weight <= 0f))
				{
					PPOnomatopoeiaEntry pPOnomatopoeiaEntry = m_Library.Find(item.Id);
					if (pPOnomatopoeiaEntry != null && pPOnomatopoeiaEntry.HasFrames)
					{
						m_Candidates.Add(item);
					}
				}
			}
		}

		private PPOnomatopoeiaEntry PickEntry()
		{
			float num = 0f;
			CollectCandidates();
			if (m_Candidates.Count > 1)
			{
				m_Candidates.RemoveAll((PPOnomatopoeiaPick p) => p.Id == m_LastId);
			}
			if (m_Candidates.Count == 0)
			{
				return null;
			}
			foreach (PPOnomatopoeiaPick candidate in m_Candidates)
			{
				num += candidate.Weight;
			}
			float num2 = UnityEngine.Random.value * num;
			foreach (PPOnomatopoeiaPick candidate2 in m_Candidates)
			{
				num2 -= candidate2.Weight;
				if (num2 <= 0f)
				{
					return m_Library.Find(candidate2.Id);
				}
			}
			return m_Library.Find(m_Candidates[m_Candidates.Count - 1].Id);
		}

		private Vector2 MaxHalfExtent(PPOnomatopoeiaVariant variant, PPOnomatopoeiaMotion motion)
		{
			float num = ((m_Canvas != null) ? m_Canvas.referencePixelsPerUnit : 100f);
			Vector2 vector = Vector2.zero;
			foreach (Sprite frame in variant.Frames)
			{
				if (!(frame == null))
				{
					vector = Vector2.Max(vector, frame.rect.size * (num / Mathf.Max(0.01f, frame.pixelsPerUnit)));
				}
			}
			float num2 = 1f;
			if (motion.Scale != null && motion.Scale.length > 0)
			{
				num2 = 0f;
				Keyframe[] keys = motion.Scale.keys;
				foreach (Keyframe keyframe in keys)
				{
					num2 = Mathf.Max(num2, keyframe.value);
				}
			}
			return vector * 0.5f * Mathf.Max(0f, motion.BaseScale) * num2;
		}

		private Vector2 PickOrigin(Vector2 halfExtent, float rise)
		{
			Rect spawnArea = m_Setting.SpawnArea;
			float num = spawnArea.xMin - 320f + halfExtent.x;
			float num2 = spawnArea.xMax - 320f - halfExtent.x;
			float num3 = 180f - spawnArea.yMin - halfExtent.y - rise;
			float num4 = 180f - spawnArea.yMax + halfExtent.y;
			if (num > num2)
			{
				num = (num2 = (num + num2) * 0.5f);
			}
			if (num4 > num3)
			{
				num4 = (num3 = (num4 + num3) * 0.5f);
			}
			Vector2 vector = Vector2.zero;
			int num5 = Mathf.Max(1, m_PlacementTries);
			for (int i = 0; i < num5; i++)
			{
				vector = new Vector2(UnityEngine.Random.Range(num, num2), UnityEngine.Random.Range(num4, num3));
				if (IsFarFromOthers(vector))
				{
					break;
				}
			}
			return vector;
		}

		private bool IsFarFromOthers(Vector2 position)
		{
			float num = m_MinSpacing * m_MinSpacing;
			foreach (Item item in m_Items)
			{
				if (item.Active && (item.Rect.anchoredPosition - position).sqrMagnitude < num)
				{
					return false;
				}
			}
			return true;
		}

		private void UpdateItem(Item item, float dt)
		{
			item.Age += dt;
			PPOnomatopoeiaMotion motion = item.Motion;
			float num = Mathf.Max(0.01f, motion.Lifetime);
			if (item.Age >= num)
			{
				Deactivate(item);
				return;
			}
			float age = item.Age;
			float time = age / num;
			float num2 = Mathf.Max(0.01f, motion.TimeToPeak);
			float num3 = 2f * motion.PeakHeight / num2;
			float num4 = 2f * motion.PeakHeight / (num2 * num2);
			item.Rect.anchoredPosition = new Vector2(item.Origin.x + item.VelocityX * age, item.Origin.y + num3 * age - 0.5f * num4 * age * age);
			float num5 = motion.BaseScale * ((motion.Scale != null && motion.Scale.length > 0) ? motion.Scale.Evaluate(time) : 1f);
			item.Rect.localScale = new Vector3(num5, num5, 1f);
			Color color = item.Image.color;
			color.a = ((motion.Alpha != null && motion.Alpha.length > 0) ? Mathf.Clamp01(motion.Alpha.Evaluate(time)) : 1f);
			item.Image.color = color;
			int count = item.Frames.Count;
			int num6 = ((count > 1) ? Mathf.FloorToInt(age * Mathf.Max(0f, item.FrameRate)) : 0);
			num6 = (item.LoopFrames ? (num6 % Mathf.Max(1, count)) : Mathf.Min(num6, count - 1));
			if (num6 != item.FrameIndex)
			{
				item.FrameIndex = num6;
				item.Image.sprite = item.Frames[num6];
				item.Image.SetNativeSize();
			}
		}

		private void Deactivate(Item item)
		{
			if (item.Active || item.Rect.gameObject.activeSelf)
			{
				item.Active = false;
				item.Frames = null;
				item.Motion = null;
				item.Rect.gameObject.SetActive(value: false);
			}
		}

		private void EnsureReady()
		{
			if (m_Canvas == null)
			{
				m_Canvas = GetComponentInParent<Canvas>();
				if (m_Canvas != null)
				{
					m_Canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2;
				}
			}
			while (m_Items.Count < Mathf.Max(1, m_PoolSize))
			{
				GameObject gameObject = new GameObject($"onomatopoeia-{m_Items.Count}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image))
				{
					layer = base.gameObject.layer
				};
				RectTransform rectTransform = (RectTransform)gameObject.transform;
				rectTransform.SetParent(transform, worldPositionStays: false);
				Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0.5f, 0.5f));
				rectTransform.anchorMin = anchorMin;
				rectTransform.pivot = new Vector2(0.5f, 0.5f);
				Image component = gameObject.GetComponent<Image>();
				component.raycastTarget = false;
				component.material = m_Material;
				component.type = Image.Type.Simple;
				component.preserveAspect = false;
				component.useSpriteMesh = false;
				PPOnomatopoeiaDoodleEffect effect = gameObject.AddComponent<PPOnomatopoeiaDoodleEffect>();
				gameObject.SetActive(value: false);
				m_Items.Add(new Item
				{
					Rect = rectTransform,
					Image = component,
					Effect = effect
				});
			}
		}
	}
}
