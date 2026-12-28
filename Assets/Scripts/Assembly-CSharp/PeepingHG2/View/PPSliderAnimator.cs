using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	[RequireComponent(typeof(Slider))]
	public class PPSliderAnimator : MonoBehaviour
	{
		[SerializeField]
		private Animator m_Animator;

		[Header("Animation States")]
		[Tooltip("當數值小於 MaxValue 時播放的動畫狀態名稱")]
		[SerializeField]
		private string m_NormalStateName = "Normal";

		[Tooltip("當數值大於等於 MaxValue 時播放的動畫狀態名稱")]
		[SerializeField]
		private string m_MaxStateName = "Max";

		[Header("Optional: Bool Parameter")]
		[Tooltip("如果想透過 Transition 控制，可以填入 Bool 參數名稱（達到最大值為 true）")]
		[SerializeField]
		private string m_IsMaxBoolParam = "";

		[SerializeField]
		private Slider m_Slider;

		[Header("Optional: Needle")]
		[Tooltip("隨 Slider 數值線性旋轉的指針（軸心要在底部、朝上為 0 度），不需要可留空。動畫檔不要再 key 它的旋轉與位置")]
		[SerializeField]
		private RectTransform m_Needle;

		[Tooltip("數值最小時的 Z 角度（正值＝往左倒）")]
		[SerializeField]
		private float m_NeedleMinAngle = 90f;

		[Tooltip("數值最大時的 Z 角度（負值＝往右倒）")]
		[SerializeField]
		private float m_NeedleMaxAngle = -90f;

		[Tooltip("指針倒到兩端時往中間縮回的水平距離，避免針尖凸出弧形外")]
		[SerializeField]
		private float m_NeedleInset = 2f;

		private bool m_IsMax;

		private float m_NeedleBaseX;

		private void Awake()
		{
			m_Slider.onValueChanged.AddListener(OnSliderValueChanged);
			if (m_Needle != null)
			{
				m_NeedleBaseX = m_Needle.anchoredPosition.x;
			}
		}

		private void OnEnable()
		{
			UpdateAnimation(m_Slider.value, forceUpdate: true);
		}

		private void OnDestroy()
		{
			m_Slider.onValueChanged.RemoveListener(OnSliderValueChanged);
		}

		private void LateUpdate()
		{
			if (!(m_Needle == null))
			{
				float normalizedValue = m_Slider.normalizedValue;
				m_Needle.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(m_NeedleMinAngle, m_NeedleMaxAngle, normalizedValue));
				Vector2 anchoredPosition = m_Needle.anchoredPosition;
				anchoredPosition.x = m_NeedleBaseX + Mathf.Lerp(m_NeedleInset, 0f - m_NeedleInset, normalizedValue);
				m_Needle.anchoredPosition = anchoredPosition;
			}
		}

		private void OnSliderValueChanged(float value)
		{
			UpdateAnimation(value);
		}

		private void UpdateAnimation(float value, bool forceUpdate = false)
		{
			if (m_Animator == null || m_Slider == null)
			{
				return;
			}
			bool flag = value >= m_Slider.maxValue - 0.001f;
			if ((flag != m_IsMax) | forceUpdate)
			{
				m_IsMax = flag;
				if (m_IsMax && !string.IsNullOrEmpty(m_MaxStateName))
				{
					m_Animator.Play(m_MaxStateName);
				}
				else if (!m_IsMax && !string.IsNullOrEmpty(m_NormalStateName))
				{
					m_Animator.Play(m_NormalStateName);
				}
				if (!string.IsNullOrEmpty(m_IsMaxBoolParam))
				{
					m_Animator.SetBool(m_IsMaxBoolParam, m_IsMax);
				}
			}
		}
	}
}
