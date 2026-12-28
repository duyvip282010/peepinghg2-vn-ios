using UnityEngine;
using UnityEngine.Events;

namespace PixelCrushers.QuestMachine.Demo
{
	public class Targetable : MonoBehaviour
	{
		public GameObject[] deathPrefabs;

		public GameObject polymorphInto;

		public AudioClip polymorphAudioClip;

		public UnityEvent onTarget = new UnityEvent();

		public UnityEvent onUntarget = new UnityEvent();

		public UnityEvent onAttack = new UnityEvent();

		public UnityEvent onInteract = new UnityEvent();

		public IntUnityEvent onApply = new IntUnityEvent();

		public void Target()
		{
			onTarget.Invoke();
		}

		public void Untarget()
		{
			onUntarget.Invoke();
		}

		public void Attack()
		{
			onAttack.Invoke();
		}

		public void Die()
		{
			GameObject[] array = deathPrefabs;
			for (int i = 0; i < array.Length; i++)
			{
				Object.Instantiate(array[i], transform.position, transform.rotation);
			}
			Object.Destroy(gameObject);
		}

		public void Polymorph()
		{
			if (HaveWand())
			{
				QuestEntity component = GetComponent<QuestEntity>();
				MessageSystem.SendMessage(this, "Polymorph", (component != null) ? component.entityType.name : name);
				AudioSource.PlayClipAtPoint(polymorphAudioClip, Camera.main.transform.position);
				Object.Instantiate(polymorphInto, transform.position, transform.rotation);
				Die();
			}
		}

		private bool HaveWand()
		{
			DemoInventory demoInventory = GameObjectUtility.FindFirstObjectByType<DemoInventory>();
			if (demoInventory == null)
			{
				return false;
			}
			return demoInventory.GetItemCount(DemoInventory.WandSlot) > 0;
		}

		public void PlayAudio(AudioClip audioClip)
		{
			AudioSource.PlayClipAtPoint(audioClip, Camera.main.transform.position);
		}

		public void Interact()
		{
			onInteract.Invoke();
		}

		public void Apply(int itemIndex)
		{
			onApply.Invoke(itemIndex);
		}
	}
}
