using UnityEngine;

namespace LuXuan.SceneManagement.Unity
{
	[CreateAssetMenu(fileName = "SceneInfoCollection", menuName = "LuXuan/Scene/SceneInfoCollection")]
	public class SceneInfoCollection_ScriptableObject : ScriptableObject, ISceneInfoCollection
	{
		[SerializeField]
		private SceneInfo[] _sceneInfos;

		public SceneInfo GetSceneInfo(string sceneName)
		{
			SceneInfo[] sceneInfos = _sceneInfos;
			foreach (SceneInfo sceneInfo in sceneInfos)
			{
				if (sceneInfo.SceneName == sceneName)
				{
					return sceneInfo;
				}
			}
			return null;
		}

		public SceneInfo GetSceneInfo(SceneType sceneType)
		{
			SceneInfo[] sceneInfos = _sceneInfos;
			foreach (SceneInfo sceneInfo in sceneInfos)
			{
				if (sceneInfo.SceneType == sceneType)
				{
					return sceneInfo;
				}
			}
			return null;
		}

		public ISceneInfoCollection DeepCopy()
		{
			return Object.Instantiate(this);
		}
	}
}
