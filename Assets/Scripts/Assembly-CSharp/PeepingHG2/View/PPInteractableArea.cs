using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using PeepingHG2.Character;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace PeepingHG2.View
{
	public class PPInteractableArea : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		public PPInteractType InteractType;

		[SerializeField]
		private bool isAllowedToInteractRemotely;

		[SerializeField]
		private bool autoInteractWhenTrigger;

		[Header("可以靠近的點，可以讓角色有不同方向可以靠近的點。有多個時挑哪一個由 game_design_config 的「互動靠近點挑選方式」決定。如果沒有設定，則會走到滑鼠點擊的位置")]
		[SerializeField]
		private List<Transform> m_SearchablePoints;

		[Header("玩家踩入區（選填）。有設定時，玩家進出改由該子物件的 Collider 判定，本物件的 Collider 只負責滑鼠 hover／點擊")]
		[SerializeField]
		private PPInteractableArea_Proximity m_ProximityArea;

		protected GameObject m_PlayerObject;

		protected CharacterView_Protagonist m_PlayerView;

		protected IPPInteractableAreaDelegate m_Delegate;

		protected bool m_HasSeparateProximityArea => m_ProximityArea != null;

		protected bool m_CanMouseClick
		{
			get
			{
				if (InteractType != PPInteractType.MouseClick)
				{
					return InteractType == PPInteractType.Both;
				}
				return true;
			}
		}

		protected bool m_CanTriggerArea
		{
			get
			{
				if (InteractType != PPInteractType.TriggerArea)
				{
					return InteractType == PPInteractType.Both;
				}
				return true;
			}
		}

		public void Init(CharacterView_Protagonist playerView, IPPInteractableAreaDelegate d)
		{
			m_PlayerObject = playerView.gameObject;
			m_PlayerView = playerView;
			m_Delegate = d;
			m_SearchablePoints.RemoveAll((Transform point) => point == null);
		}

		public bool IsMouseOver()
		{
			if (!Cursor.visible)
			{
				return false;
			}
			if (UnityEngine.Camera.main == null || !PPPointerUtil.HasPointer)
			{
				return false;
			}
			Vector2 point = UnityEngine.Camera.main.ScreenToWorldPoint(PPPointerUtil.GetPointerScreenPosition());
			Collider2D component = GetComponent<Collider2D>();
			if (component == null)
			{
				return false;
			}
			return component.OverlapPoint(point);
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (!m_CanMouseClick)
			{
				return;
			}
			Vector2 vector = UnityEngine.Camera.main.ScreenToWorldPoint(PPPointerUtil.GetEventOrPointerPosition(eventData));
			Vector3 targetPos = vector;
			if (m_SearchablePoints.Count > 0)
			{
				Vector2 referencePos = GetApproachReferencePosition(vector);
				Transform transform = m_SearchablePoints.OrderBy((Transform point) => Vector2.Distance(point.position, referencePos)).First();
				vector = transform.position;
				targetPos = transform.position;
			}
			if (isAllowedToInteractRemotely)
			{
				m_Delegate.HandlePointerClick(eventData, targetPos);
				return;
			}
			if (Singleton<PPMainApplication>.Instance.IsMonitorActive)
			{
				m_Delegate.HandlePointerClick(eventData, targetPos);
				return;
			}
			if (!m_PlayerView.IsControllable && m_Delegate.IsAllowedToInteractWhenUncontrollable)
			{
				m_Delegate.HandlePointerClick(eventData, targetPos);
				return;
			}
			bool hasApproachPoint = m_SearchablePoints.Count > 0;
			m_PlayerView.SearchPath(vector, () =>
			{
				if (!hasApproachPoint || HasReachedApproachPoint(targetPos))
				{
					m_PlayerView.SetFacingDirectionByTargetPosition(base.transform.position);
					m_Delegate.HandlePointerClick(eventData, targetPos);
				}
			});
		}

		private Vector2 GetApproachReferencePosition(Vector2 mouseWorldPosition)
		{
			PPGameDesignConfig pPGameDesignConfig = ((Singleton<PPSceneFinder>.Instance != null) ? Singleton<PPSceneFinder>.Instance.DesignConfig : null);
			PPInteractApproachMode pPInteractApproachMode = ((pPGameDesignConfig != null) ? pPGameDesignConfig.InteractApproachMode : PPInteractApproachMode.ClosestToPlayer);
			if (pPInteractApproachMode != PPInteractApproachMode.ClosestToPlayer && pPInteractApproachMode == PPInteractApproachMode.ClosestToMouse)
			{
				return mouseWorldPosition;
			}
			return m_PlayerView.Movement.Position;
		}

		private bool HasReachedApproachPoint(Vector2 approachPos)
		{
			PPGameDesignConfig pPGameDesignConfig = ((Singleton<PPSceneFinder>.Instance != null) ? Singleton<PPSceneFinder>.Instance.DesignConfig : null);
			float num = ((pPGameDesignConfig != null) ? pPGameDesignConfig.InteractReachTolerance : 1f);
			if (num <= 0f)
			{
				return true;
			}
			return Vector2.Distance(m_PlayerView.Movement.Position, approachPos) <= num;
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			if (m_CanMouseClick)
			{
				m_Delegate.HandlePointerEnter(eventData);
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			if (m_CanMouseClick)
			{
				m_Delegate.HandlePointerExit(eventData);
			}
		}

		protected bool IsTriggerPlayer(Collider2D collision)
		{
			return collision.gameObject == m_PlayerObject;
		}

		private void OnTriggerEnter2D(Collider2D collision)
		{
			if (!m_HasSeparateProximityArea)
			{
				NotifyPlayerEnter(collision);
			}
		}

		private void OnTriggerExit2D(Collider2D collision)
		{
			if (!m_HasSeparateProximityArea)
			{
				NotifyPlayerExit(collision);
			}
		}

		public void NotifyPlayerEnter(Collider2D collision)
		{
			if (m_CanTriggerArea && m_Delegate != null && IsTriggerPlayer(collision))
			{
				if (autoInteractWhenTrigger)
				{
					m_Delegate.HandleInteract();
				}
				else
				{
					m_Delegate.HandleTriggerEnter(collision);
				}
			}
		}

		public void NotifyPlayerExit(Collider2D collision)
		{
			if (m_CanTriggerArea && m_Delegate != null && IsTriggerPlayer(collision))
			{
				m_Delegate.HandleTriggerExit(collision);
			}
		}
	}
}
