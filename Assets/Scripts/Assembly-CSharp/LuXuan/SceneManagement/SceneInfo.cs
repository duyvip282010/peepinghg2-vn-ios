using System;

namespace LuXuan.SceneManagement
{
	[Serializable]
	public class SceneInfo
	{
		public string SceneName;

		public SceneType SceneType;

		public string[] AudioBanks;

		public string[] AdditiveScenes;

		public SceneInfo(string sceneName, SceneType sceneType, string[] audioBanks, string[] additiveScenes = null)
		{
			SceneName = sceneName;
			SceneType = sceneType;
			AudioBanks = audioBanks;
			AdditiveScenes = additiveScenes ?? Array.Empty<string>();
		}
	}
}
