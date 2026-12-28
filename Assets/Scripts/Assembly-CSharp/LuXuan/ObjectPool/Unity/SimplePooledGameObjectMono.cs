using UnityEngine;

namespace LuXuan.ObjectPool.Unity
{
	public class SimplePooledGameObjectMono : MonoBehaviour
	{
		private SimpleGameObjectPoolMono _poolSource;

		public SimpleGameObjectPoolMono PoolSource => _poolSource;

		public void SetPoolSource(SimpleGameObjectPoolMono poolSource)
		{
			_poolSource = poolSource;
		}

		public void Activate(bool active)
		{
			if (gameObject.activeSelf != active)
			{
				gameObject.SetActive(active);
			}
		}

		public void SetParent(Transform parent, bool worldPositionStays = true)
		{
			if (transform.parent != parent)
			{
				transform.SetParent(parent, worldPositionStays);
			}
		}

		public void RecycleItselfBackToPool()
		{
			PoolSource.Recycle(this);
		}

		public void RecycleItselfBackToPool(Transform parent, bool worldPositionStays, bool insertToFirst)
		{
			PoolSource.Recycle(this, parent, worldPositionStays, insertToFirst);
		}
	}
}
