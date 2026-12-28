using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PixelCrushers.QuestMachine.Demo
{
	public class PlayerController2D : MonoBehaviour, IMessageHandler
	{
		public string attackButton = "Fire1";

		public string interactButton = "Fire2";

		public string horizontalAxis = "Horizontal";

		public string verticalAxis = "Vertical";

		[Tooltip("The fastest the player can travel left and right.")]
		public float maxHorizontalSpeed = 8f;

		[Tooltip("The fastest the player can travel up and down.")]
		public float maxVerticalSpeed = 5f;

		[Tooltip("Tracks which direction the player is facing.")]
		public bool facingLeft;

		[Tooltip("Hide this GameObject when first moving.")]
		public GameObject hideOnMove;

		public AudioClip attackSound;

		private Rigidbody2D m_rigidbody2D;

		private Animator m_animator;

		private SortByY m_sortByY;

		private bool needToHide = true;

		public List<Targetable> m_targets = new List<Targetable>();

		public const string RunParameter = "Run";

		private const string AttackParameter = "Attack";

		private void Awake()
		{
			m_rigidbody2D = GetComponent<Rigidbody2D>();
			m_animator = GetComponent<Animator>();
			m_sortByY = GetComponent<SortByY>();
			if (m_rigidbody2D == null)
			{
				Debug.LogError("No Rigidbody2D found on " + name, this);
			}
			if (m_animator == null)
			{
				Debug.LogError("No Animator found on " + name, this);
			}
			if (m_sortByY == null)
			{
				m_sortByY = gameObject.AddComponent<SortByY>();
			}
			MessageSystem.AddListener(this, "Pause Player", string.Empty);
			MessageSystem.AddListener(this, "Unpause Player", string.Empty);
		}

		private void OnDestroy()
		{
			MessageSystem.RemoveListener(this, "Pause Player", string.Empty);
			MessageSystem.RemoveListener(this, "Unpause Player", string.Empty);
		}

		public void OnMessage(MessageArgs messageArgs)
		{
			string message = messageArgs.message;
			if (!(message == "Pause Player"))
			{
				if (message == "Unpause Player")
				{
					enabled = true;
				}
			}
			else
			{
				enabled = false;
				m_rigidbody2D.linearVelocity = Vector2.zero;
				m_animator.SetBool("Run", value: false);
			}
		}

		private void Update()
		{
			if (needToHide && (Mathf.Abs(InputDeviceManager.GetAxis("Horizontal")) > 0.1f || Mathf.Abs(InputDeviceManager.GetAxis("Vertical")) > 0.1f))
			{
				needToHide = false;
				if (hideOnMove != null)
				{
					hideOnMove.SetActive(value: false);
				}
			}
			if ((!InputDeviceManager.DefaultGetMouseButtonDown(0) && !InputDeviceManager.DefaultGetMouseButtonDown(1)) || !EventSystem.current.IsPointerOverGameObject())
			{
				if (InputDeviceManager.IsButtonDown(attackButton))
				{
					StartCoroutine(Attack());
				}
				else if (InputDeviceManager.IsButtonDown(interactButton))
				{
					Interact();
				}
			}
		}

		private void FixedUpdate()
		{
			Vector2 linearVelocity = new Vector2(InputDeviceManager.GetAxis(horizontalAxis) * maxHorizontalSpeed, InputDeviceManager.GetAxis(verticalAxis) * maxVerticalSpeed);
			m_rigidbody2D.linearVelocity = linearVelocity;
			m_animator.SetBool("Run", linearVelocity.magnitude > 0.1f);
			if ((linearVelocity.x < 0f && !facingLeft) || (linearVelocity.x > 0f && facingLeft))
			{
				facingLeft = !facingLeft;
				Vector3 localScale = transform.localScale;
				localScale.x *= -1f;
				transform.localScale = localScale;
			}
		}

		private void OnTriggerEnter2D(Collider2D other)
		{
			Targetable component = other.GetComponent<Targetable>();
			if (!(component == null))
			{
				m_targets.Add(component);
				component.Target();
			}
		}

		private void OnTriggerExit2D(Collider2D other)
		{
			Targetable component = other.GetComponent<Targetable>();
			if (!(component == null))
			{
				m_targets.Remove(component);
				component.Untarget();
			}
		}

		private void CleanTargetList()
		{
			m_targets.RemoveAll((Targetable t) => t == null || !t.gameObject.activeInHierarchy);
		}

		private IEnumerator Attack()
		{
			AudioSource.PlayClipAtPoint(attackSound, Camera.main.transform.position);
			CleanTargetList();
			m_animator.SetTrigger("Attack");
			yield return new WaitForSeconds(0.4f);
			for (int i = 0; i < m_targets.Count; i++)
			{
				m_targets[i].Attack();
			}
		}

		private void Interact()
		{
			CleanTargetList();
			DemoInventory demoInventory = GameObjectUtility.FindFirstObjectByType<DemoInventory>();
			for (int i = 0; i < m_targets.Count; i++)
			{
				if (demoInventory.usingIndex != -1)
				{
					MessageSystem.SendMessageWithTarget(this, m_targets[i], "Use", "Wand");
				}
				else
				{
					m_targets[i].Interact();
				}
			}
		}
	}
}
