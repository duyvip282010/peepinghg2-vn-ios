using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.ObjectPool.Unity
{
	[RequireComponent(typeof(Collider2D))]
	public class SimplePooledGameObjectRecycleArea : MonoBehaviour
	{
		[Tooltip("有哪些標籤的物件會被偵測是否要回收。")]
		public List<string> recyclableTag = new List<string>();

		private void OnTriggerEnter2D(Collider2D collision)
		{
			if (recyclableTag.Count > 0)
			{
				for (int i = 0; i < recyclableTag.Count && !collision.CompareTag(recyclableTag[i]); i++)
				{
				}
				SimplePooledGameObjectMono component = collision.GetComponent<SimplePooledGameObjectMono>();
				if (component != null)
				{
					component.RecycleItselfBackToPool();
				}
			}
		}
	}
}
