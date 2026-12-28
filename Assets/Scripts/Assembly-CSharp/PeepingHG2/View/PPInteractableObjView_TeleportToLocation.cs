using Common.Utilities;
using Cysharp.Threading.Tasks;
using PeepingHG2.Attributes;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPInteractableObjView_TeleportToLocation : PPInteractableObjViewBase
	{
		[SerializeField]
		[ParamLabel("目標空間")]
		private PPLocationType m_Destination;

		[EntranceName]
		[SerializeField]
		[ParamLabel("入口名稱")]
		private string m_EntranceName;

		[Header("動畫設定 (選用)")]
		[SerializeField]
		[Tooltip("觸發傳送時播放的動畫控制器")]
		private Animator m_Animator;

		[SerializeField]
		[Tooltip("播放動畫的 Trigger 名稱")]
		private string m_AnimationTriggerName = "Transport";

		[SerializeField]
		[Tooltip("播放動畫後延遲多久才傳送 (秒)")]
		private float m_TransportDelay = 0.5f;

		private void Validate()
		{
			if (m_Trans == null)
			{
				m_Trans = transform;
			}
		}

		protected override void HandleModelUpdated()
		{
			m_CurrentStateView.SetActive(m_Model.IsShow);
		}

		public override void HandleTriggerEnter(Collider2D collision)
		{
			if (collision.CompareTag("Player"))
			{
				Transport().Forget();
			}
		}

		public override void HandleInteract()
		{
			Transport().Forget();
		}

		private async UniTask Transport()
		{
			if (m_Animator != null && !string.IsNullOrEmpty(m_AnimationTriggerName))
			{
				m_Animator.SetTrigger(m_AnimationTriggerName);
				if (m_TransportDelay > 0f)
				{
					await UniTask.Delay((int)(m_TransportDelay * 1000f));
				}
			}
			Vector3 entrancePosition = Singleton<PPMainApplication>.Instance.InteractableManager.GetLocationModel(m_Destination).GetEntrancePosition(m_EntranceName);
			Singleton<PPMainApplication>.Instance.GameManager.TeleportToLocation(m_Destination, entrancePosition, null);
		}
	}
}
