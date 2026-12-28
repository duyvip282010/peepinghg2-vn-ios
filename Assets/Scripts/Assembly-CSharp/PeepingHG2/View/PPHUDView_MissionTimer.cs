using Common.Utilities;
using DG.Tweening;
using FMODUnity;
using PeepingHG2.Manager;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPHUDView_MissionTimer : MonoBehaviour
	{
		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		[SerializeField]
		private TextMeshProUGUI m_TimerText;

		[Header("Settings")]
		[SerializeField]
		private Color m_DefaultColor = Color.white;

		[SerializeField]
		private Color m_CountdownColor = Color.red;

		[SerializeField]
		private float m_CountdownThreshold = 10f;

		[Header("SFX")]
		[SerializeField]
		private EventReference m_TimerTickSFX;

		[SerializeField]
		private EventReference m_TimerTickSFX_CountDown;

		public void Init()
		{
			m_TimerText.color = m_DefaultColor;
			Hide(immediate: true);
		}

		public void Show()
		{
			m_CanvasGroup.alpha = 0f;
			m_CanvasGroup.gameObject.SetActive(value: true);
			m_CanvasGroup.DOFade(1f, 0.5f);
		}

		public void Hide(bool immediate = false)
		{
			if (immediate)
			{
				m_CanvasGroup.alpha = 0f;
				m_CanvasGroup.gameObject.SetActive(value: false);
			}
			else
			{
				m_CanvasGroup.DOFade(0f, 0.5f).OnComplete(() =>
				{
					m_CanvasGroup.gameObject.SetActive(value: false);
				});
			}
		}

		public void UpdateTimer(float remainingTime)
		{
			if (remainingTime < 60f)
			{
				m_TimerText.text = Mathf.FloorToInt(remainingTime).ToString();
			}
			else
			{
				int num = Mathf.FloorToInt(remainingTime / 60f);
				int num2 = Mathf.FloorToInt(remainingTime % 60f);
				m_TimerText.text = $"{num:00}:{num2:00}";
			}
			if (remainingTime <= 0f)
			{
				m_TimerText.DOKill();
				m_TimerText.color = m_CountdownColor;
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(m_TimerTickSFX_CountDown);
			}
			else if (remainingTime <= m_CountdownThreshold)
			{
				m_TimerText.DOKill();
				m_TimerText.color = m_CountdownColor;
				m_TimerText.DOColor(m_DefaultColor, 0.333f);
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(m_TimerTickSFX_CountDown);
			}
			else
			{
				m_TimerText.color = m_DefaultColor;
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(m_TimerTickSFX);
			}
		}
	}
}
