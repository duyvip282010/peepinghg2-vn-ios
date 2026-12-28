using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMonitorStorySkipButton : MonoBehaviour
	{
		[Tooltip("跳過鈕（LButton）")]
		[SerializeField]
		private LButton m_Button;

		[Tooltip("要跟著顯示／隱藏的物件，通常是按鈕本身。不要指到掛這支元件的物件（隱藏後就不會再檢查）；留空＝用 m_Button 的物件")]
		[SerializeField]
		private GameObject m_VisualRoot;

		private bool m_IsVisible;

		private void Awake()
		{
			if (m_VisualRoot == null && m_Button != null)
			{
				m_VisualRoot = m_Button.gameObject;
			}
			if (m_VisualRoot == gameObject)
			{
				PPLog.Warning("[PPMonitorStorySkipButton] m_VisualRoot 不能是掛這支元件的物件，請改指到按鈕本身");
				m_VisualRoot = null;
			}
		}

		private void OnEnable()
		{
			if (m_Button != null)
			{
				m_Button.OnClick += HandleClick;
			}
			Refresh(force: true);
		}

		private void OnDisable()
		{
			if (m_Button != null)
			{
				m_Button.OnClick -= HandleClick;
			}
		}

		private void Update()
		{
			Refresh(force: false);
		}

		private void Refresh(bool force)
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			bool flag = instance != null && instance.CanSkipCurrentStory;
			if (force || flag != m_IsVisible)
			{
				m_IsVisible = flag;
				if (m_VisualRoot != null)
				{
					m_VisualRoot.SetActive(flag);
				}
			}
		}

		private void HandleClick()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (!(instance == null) && instance.CanSkipCurrentStory)
			{
				instance.SkipCurrentStory();
				Refresh(force: true);
			}
		}
	}
}
