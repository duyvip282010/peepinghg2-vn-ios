using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPPartyCumStages : MonoBehaviour
	{
		[Tooltip("依序出現的階段根物件（Stage1 → Stage3），預設關閉。每階只放該階新增的塊。")]
		[SerializeField]
		private GameObject[] m_Stages;

		[Tooltip("每一階淡入的秒數")]
		[SerializeField]
		[Min(0f)]
		private float m_FadeDuration = 1f;

		private int m_ShownCount;

		private readonly List<Tween> m_Tweens = new List<Tween>();

		private readonly Dictionary<SpriteRenderer, float> m_OriginalAlpha = new Dictionary<SpriteRenderer, float>();

		public int ShownCount => m_ShownCount;

		public bool IsComplete
		{
			get
			{
				if (m_Stages != null)
				{
					return m_ShownCount >= m_Stages.Length;
				}
				return true;
			}
		}

		public void ResetStages()
		{
			KillTweens();
			RestoreAlpha();
			m_ShownCount = 0;
			if (m_Stages == null)
			{
				return;
			}
			GameObject[] stages = m_Stages;
			foreach (GameObject gameObject in stages)
			{
				if (gameObject != null)
				{
					gameObject.SetActive(value: false);
				}
			}
		}

		public void Advance()
		{
			if (IsComplete)
			{
				return;
			}
			GameObject gameObject = m_Stages[m_ShownCount];
			m_ShownCount++;
			if (gameObject == null)
			{
				return;
			}
			SpriteRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
			List<(SpriteRenderer renderer, float alpha)> targets = new List<(SpriteRenderer, float)>(componentsInChildren.Length);
			SpriteRenderer[] array = componentsInChildren;
			foreach (SpriteRenderer spriteRenderer in array)
			{
				if (!m_OriginalAlpha.TryGetValue(spriteRenderer, out var value))
				{
					value = spriteRenderer.color.a;
					m_OriginalAlpha[spriteRenderer] = value;
				}
				targets.Add((spriteRenderer, value));
			}
			if (m_FadeDuration <= 0f)
			{
				gameObject.SetActive(value: true);
				return;
			}
			foreach (var item2 in targets)
			{
				SetAlpha(item2.renderer, 0f);
			}
			gameObject.SetActive(value: true);
			float progress = 0f;
			TweenerCore<float, float, FloatOptions> item = DOTween.To(() => progress, (float x) =>
			{
				progress = x;
				foreach (var (sr, num) in targets)
				{
					SetAlpha(sr, num * x);
				}
			}, 1f, m_FadeDuration).SetEase(Ease.Linear);
			m_Tweens.Add(item);
		}

		private void OnDestroy()
		{
			KillTweens();
		}

		private void KillTweens()
		{
			foreach (Tween tween in m_Tweens)
			{
				if (tween != null && tween.IsActive())
				{
					tween.Kill();
				}
			}
			m_Tweens.Clear();
		}

		private void RestoreAlpha()
		{
			foreach (KeyValuePair<SpriteRenderer, float> item in m_OriginalAlpha)
			{
				if (item.Key != null)
				{
					SetAlpha(item.Key, item.Value);
				}
			}
		}

		private static void SetAlpha(SpriteRenderer sr, float alpha)
		{
			Color color = sr.color;
			color.a = alpha;
			sr.color = color;
		}
	}
}
