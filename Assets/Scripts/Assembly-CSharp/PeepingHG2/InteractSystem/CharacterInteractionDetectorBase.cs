using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using PeepingHG2.Character;
using PeepingHG2.View;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace PeepingHG2.InteractSystem
{
	public class CharacterInteractionDetectorBase : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, ICharacterInteractionDetectorBaseDelegate
	{
		public CharacterInteractType InteractType;

		public bool IsInteractable = true;

		[SerializeField]
		public List<CharacterInteractionBehaviour> InteractionBehaviors;

		[Header("可以靠近的點，可以讓角色有不同方向可以靠近的點。如果沒有設定，則會使用玩家當前位置")]
		[SerializeField]
		private List<Transform> _searchablePoints;

		protected GameObject _playerObject;

		protected CharacterView_Protagonist _playerView;

		public bool IsDetected { get; private set; }

		protected bool _canMouseClick
		{
			get
			{
				if (InteractType != CharacterInteractType.MouseClick)
				{
					return InteractType == CharacterInteractType.Both;
				}
				return true;
			}
		}

		protected bool _canTriggerArea
		{
			get
			{
				if (InteractType != CharacterInteractType.TriggerArea)
				{
					return InteractType == CharacterInteractType.Both;
				}
				return true;
			}
		}

		public GameObject PlayerObject => _playerObject;

		public CharacterView_Protagonist PlayerView => _playerView;

		private void Awake()
		{
			_playerObject = GameObject.FindGameObjectWithTag("Player");
			_playerView = _playerObject.GetComponent<CharacterView_Protagonist>();
			foreach (CharacterInteractionBehaviour interactionBehavior in InteractionBehaviors)
			{
				interactionBehavior.Init(this);
			}
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (!_canMouseClick)
			{
				return;
			}
			Vector2 vector = UnityEngine.Camera.main.ScreenToWorldPoint(PPPointerUtil.GetEventOrPointerPosition(eventData));
			if (_searchablePoints.Count > 0)
			{
				Vector3 playerCurrentPos = _playerView.transform.position;
				vector = _searchablePoints.OrderBy((Transform point) => Vector2.Distance(point.position, playerCurrentPos)).First().position;
			}
			else if (_playerView.IsControllable && Singleton<PPClickMoveVfx>.Instance != null)
			{
				Singleton<PPClickMoveVfx>.Instance.TryPlay(vector);
			}
			_playerView.SearchPath(vector, () =>
			{
				foreach (CharacterInteractionBehaviour interactionBehavior in InteractionBehaviors)
				{
					interactionBehavior.HandlePointerClick(eventData);
				}
			});
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			if (!_canMouseClick)
			{
				return;
			}
			foreach (CharacterInteractionBehaviour interactionBehavior in InteractionBehaviors)
			{
				interactionBehavior.HandlePointerEnter(eventData);
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			if (!_canMouseClick)
			{
				return;
			}
			foreach (CharacterInteractionBehaviour interactionBehavior in InteractionBehaviors)
			{
				interactionBehavior.HandlePointerExit(eventData);
			}
		}

		protected bool IsTriggerPlayer(Collider collision)
		{
			return collision.gameObject == _playerObject;
		}

		private void OnTriggerEnter(Collider collision)
		{
			if (!_canTriggerArea || !IsTriggerPlayer(collision))
			{
				return;
			}
			foreach (CharacterInteractionBehaviour interactionBehavior in InteractionBehaviors)
			{
				interactionBehavior.HandleTriggerEnter(collision);
			}
		}

		private void OnTriggerExit(Collider collision)
		{
			if (!_canTriggerArea || !IsTriggerPlayer(collision))
			{
				return;
			}
			foreach (CharacterInteractionBehaviour interactionBehavior in InteractionBehaviors)
			{
				interactionBehavior.HandleTriggerExit(collision);
			}
		}
	}
}
