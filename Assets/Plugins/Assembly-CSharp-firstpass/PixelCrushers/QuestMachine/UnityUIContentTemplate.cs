using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public abstract class UnityUIContentTemplate : MonoBehaviour
	{
		public virtual void Despawn()
		{
			Object.Destroy(gameObject);
		}
	}
}
