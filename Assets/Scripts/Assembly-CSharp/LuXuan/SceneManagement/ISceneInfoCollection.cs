namespace LuXuan.SceneManagement
{
	public interface ISceneInfoCollection
	{
		SceneInfo GetSceneInfo(string sceneName);

		SceneInfo GetSceneInfo(SceneType sceneType);

		ISceneInfoCollection DeepCopy();
	}
}
