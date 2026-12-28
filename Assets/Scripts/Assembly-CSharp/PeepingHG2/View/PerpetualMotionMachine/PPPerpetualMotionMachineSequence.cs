using System;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PeepingHG2.View.PerpetualMotionMachine
{
	[RequireComponent(typeof(Animator))]
	public class PPPerpetualMotionMachineSequence : MonoBehaviour
	{
		[SerializeField]
		private Animator m_Animator;

		private Action m_OnFinished;

		private Action m_OnScreenCovered;

		private bool m_IsPlaying;

		private AsyncOperationHandle<GameObject> m_AssetHandle;

		private Animator Animator
		{
			get
			{
				if (!(m_Animator != null))
				{
					return m_Animator = GetComponent<Animator>();
				}
				return m_Animator;
			}
		}

		public bool HasController
		{
			get
			{
				if (Animator != null)
				{
					return Animator.runtimeAnimatorController != null;
				}
				return false;
			}
		}

		public bool IsDetached { get; private set; }

		public void Play(Action onFinished, Action onScreenCovered = null)
		{
			m_OnFinished = onFinished;
			m_OnScreenCovered = onScreenCovered;
			m_IsPlaying = true;
		}

		public void OnScreenCovered()
		{
			Action onScreenCovered = m_OnScreenCovered;
			m_OnScreenCovered = null;
			onScreenCovered?.Invoke();
		}

		public void OnSequenceFinished()
		{
			Finish();
		}

		public void TakeAssetHandle(AsyncOperationHandle<GameObject> handle)
		{
			m_AssetHandle = handle;
		}

		private void Update()
		{
			if (!m_IsPlaying)
			{
				return;
			}
			if (!HasController)
			{
				Finish();
				UnityEngine.Object.Destroy(gameObject);
			}
			else if (!Animator.IsInTransition(0) && Animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
			{
				m_IsPlaying = false;
				Finish();
				if (IsDetached)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
			}
		}

		private void Finish()
		{
			Action onFinished = m_OnFinished;
			m_OnFinished = null;
			m_OnScreenCovered = null;
			if (onFinished != null)
			{
				DetachFromPage();
				onFinished();
			}
		}

		private void DetachFromPage()
		{
			if (IsDetached)
			{
				return;
			}
			Canvas component = GetComponent<Canvas>();
			if (component == null)
			{
				return;
			}
			Canvas rootCanvas = component.rootCanvas;
			if (!(rootCanvas == null) && !(rootCanvas == component))
			{
				RenderMode renderMode = rootCanvas.renderMode;
				UnityEngine.Camera worldCamera = rootCanvas.worldCamera;
				float planeDistance = rootCanvas.planeDistance;
				int sortingLayerID = rootCanvas.sortingLayerID;
				int sortingOrder = rootCanvas.sortingOrder;
				int layer = rootCanvas.gameObject.layer;
				transform.SetParent(null, worldPositionStays: false);
				component.renderMode = renderMode;
				component.worldCamera = worldCamera;
				component.planeDistance = planeDistance;
				component.sortingLayerID = sortingLayerID;
				component.sortingOrder = sortingOrder;
				Transform[] componentsInChildren = GetComponentsInChildren<Transform>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].gameObject.layer = layer;
				}
				IsDetached = true;
			}
		}

		private void OnDestroy()
		{
			if (m_AssetHandle.IsValid())
			{
				AsyncOperationHandle<GameObject> assetHandle = m_AssetHandle;
				m_AssetHandle = default;
				PPPageView_PerpetualMotionMachine.ReleaseNextFrame(assetHandle).Forget();
			}
		}

		private void Reset()
		{
			m_Animator = GetComponent<Animator>();
		}
	}
}
