using Common.Utilities;
using DG.Tweening;
using PeepingHG2.Event;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPModalView : Singleton<PPModalView>
	{
		[SerializeField]
		private RectTransform m_ViewContainer;

		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		[Header("介面")]
		[SerializeField]
		private GameObject m_ContractPrefab;

		[SerializeField]
		private GameObject m_FullPrefab;

		[SerializeField]
		private GameObject m_FadeInOutPrefab;

		[SerializeField]
		private GameObject m_FullActionPrefab;

		public void Show(PPSimpleEvent onComplete = null)
		{
			m_CanvasGroup.blocksRaycasts = true;
			m_CanvasGroup.interactable = true;
			m_CanvasGroup.DOFade(1f, 0.3f).OnComplete(() =>
			{
				onComplete?.Invoke();
			});
		}

		public void Hide(PPSimpleEvent onComplete = null)
		{
			m_CanvasGroup.DOFade(0f, 0.3f).OnComplete(() =>
			{
				m_CanvasGroup.blocksRaycasts = false;
				m_CanvasGroup.interactable = false;
				DestroyAllChildren();
				onComplete?.Invoke();
			});
		}

		protected T CreateView<T>(GameObject prefab) where T : MonoBehaviour
		{
			DestroyAllChildren();
			return Object.Instantiate(prefab, m_ViewContainer).GetComponent<T>();
		}

		private GameObject CreateView(GameObject prefab)
		{
			DestroyAllChildren();
			return Object.Instantiate(prefab, m_ViewContainer);
		}

		private void DestroyAllChildren()
		{
			foreach (Transform item in m_ViewContainer)
			{
				Object.Destroy(item.gameObject);
			}
		}

		public void ShowContract(PPSimpleEvent onShowComplete = null)
		{
			CreateView(m_ContractPrefab);
			Show(onShowComplete);
		}

		public void ShowFull(int index, PPSimpleEvent onShowComplete = null)
		{
			CreateView<PPModalFullView>(m_FullPrefab).Show(index);
			Show(onShowComplete);
		}

		public void ShowFadeInOut(string desc, PPSimpleEvent onShowComplete = null, PPSimpleEvent onHideComplete = null)
		{
			CreateView<PPFadeInOutView>(m_FadeInOutPrefab).UpdateView(desc, onHideComplete);
			Show(onShowComplete);
		}

		public void ShowBlack(PPSimpleEvent onShowComplete = null)
		{
			CreateView<PPFadeInOutView>(m_FadeInOutPrefab).ShowBlack();
			Show(onShowComplete);
		}

		public void ShowFullAction(string desc, PPSimpleEvent onClick = null)
		{
			CreateView<PPFullActionView>(m_FullActionPrefab).Show(desc, onClick);
			Show();
		}
	}
}
