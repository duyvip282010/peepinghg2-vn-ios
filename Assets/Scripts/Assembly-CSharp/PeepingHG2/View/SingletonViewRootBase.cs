using System;
using System.Collections;
using UnityEngine;

namespace PeepingHG2.View
{
	public class SingletonViewRootBase : MonoBehaviour, ISingletonViewRootDelegate
	{
		[SerializeField]
		protected RectTransform m_ViewContainer;

		[SerializeField]
		protected CanvasGroup m_CanvasGroup;

		[SerializeField]
		protected GameObject m_ClickOutsideMaskButton;

		public Action OnHideEvent;

		protected bool m_CanClickOutside;

		protected bool m_IsVisible;

		private Coroutine _clickOutsideRoutine;

		protected virtual void Awake()
		{
			if (m_ViewContainer == null)
			{
				PPLog.Error("[SingletonViewRootBase] ViewContainer is not assigned.", this);
			}
			if (m_CanvasGroup == null)
			{
				PPLog.Error("[SingletonViewRootBase] CanvasGroup is not assigned.", this);
			}
			if (m_CanvasGroup != null)
			{
				m_CanvasGroup.alpha = 0f;
				m_CanvasGroup.SetInteract(active: false, 0f);
			}
		}

		public virtual void Show(bool canClickOutside = true, float enableDelay = 0f)
		{
			StopCoroutineSafe(ref _clickOutsideRoutine);
			m_IsVisible = true;
			m_CanvasGroup.SetInteract(active: false, 1f);
			_clickOutsideRoutine = StartCoroutine(DelayEnableInteract(enableDelay, canClickOutside));
		}

		private IEnumerator DelayEnableInteract(float delay, bool canClickOutside)
		{
			if (delay > 0f)
			{
				yield return new WaitForSeconds(delay);
			}
			m_CanvasGroup.SetInteract(active: true);
			CanClickOutside(canClickOutside);
			_clickOutsideRoutine = null;
		}

		public virtual void Hide(bool disposeChildren = true)
		{
			if (m_IsVisible && !(m_CanvasGroup == null))
			{
				m_IsVisible = false;
				StopCoroutineSafe(ref _clickOutsideRoutine);
				m_CanvasGroup.SetInteract(active: false, 0f);
				m_CanvasGroup.alpha = 0f;
				CanClickOutside(canClickOutside: false);
				OnHideEvent?.Invoke();
				OnHideEvent = null;
				if (disposeChildren)
				{
					DestroyAllChildren();
				}
			}
		}

		protected void DestroyAllChildren()
		{
			if (!(m_ViewContainer == null))
			{
				for (int num = m_ViewContainer.childCount - 1; num >= 0; num--)
				{
					UnityEngine.Object.Destroy(m_ViewContainer.GetChild(num).gameObject);
				}
			}
		}

		protected virtual void CanClickOutside(bool canClickOutside)
		{
			if (m_ClickOutsideMaskButton != null)
			{
				m_ClickOutsideMaskButton.SetActive(canClickOutside);
			}
			m_CanClickOutside = canClickOutside;
		}

		protected T CreateView<T>(GameObject prefab, bool destroyExisting = true) where T : MonoBehaviour
		{
			if (prefab == null)
			{
				PPLog.Error("[SingletonViewRootBase] Prefab is null.", this);
				return null;
			}
			if (destroyExisting)
			{
				DestroyAllChildren();
			}
			if (m_ViewContainer == null)
			{
				PPLog.Error("[SingletonViewRootBase] ViewContainer is not assigned.", this);
				return null;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(prefab, m_ViewContainer);
			if (!gameObject.TryGetComponent<T>(out var component))
			{
				PPLog.Error("[SingletonViewRootBase] Prefab " + prefab.name + " does not contain required component " + typeof(T).Name + ".", prefab);
				UnityEngine.Object.Destroy(gameObject);
				return null;
			}
			return component;
		}

		public virtual void HandleOutsideClick()
		{
			if (m_IsVisible && m_CanClickOutside)
			{
				Hide();
			}
		}

		protected void StopCoroutineSafe(ref Coroutine routine)
		{
			if (routine != null)
			{
				StopCoroutine(routine);
				routine = null;
			}
		}

		public void OnHide()
		{
			Hide();
		}
	}
}
