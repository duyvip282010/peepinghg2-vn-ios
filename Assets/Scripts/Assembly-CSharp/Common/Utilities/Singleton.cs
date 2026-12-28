using UnityEngine;

namespace Common.Utilities
{
	public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
	{
		[SerializeField]
		protected bool m_IsDontDestroyOnLoad;

		public static T Instance { get; private set; }

		protected virtual void Awake()
		{
			if (Instance != null && Instance != this)
			{
				Object.Destroy(this);
				return;
			}
			Instance = this as T;
			if (m_IsDontDestroyOnLoad)
			{
				Object.DontDestroyOnLoad(gameObject);
			}
		}

		protected virtual void OnDestroy()
		{
			if (!m_IsDontDestroyOnLoad && Instance == this)
			{
				Instance = null;
			}
		}
	}
}
