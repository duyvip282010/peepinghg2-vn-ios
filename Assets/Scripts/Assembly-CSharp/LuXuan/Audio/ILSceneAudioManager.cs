using LuXuan.SceneManagement;

namespace LuXuan.Audio
{
	public interface ILSceneAudioManager
	{
		void PauseSceneAudio(SceneType sceneType);

		void ResumeSceneAudio(SceneType sceneType);
	}
}
