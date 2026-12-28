using VContainer.Unity;

namespace LuXuan.SceneManagement
{
	public interface ISceneCompositionRootLocator
	{
		TRoot GetCompositionRoot<TRoot>() where TRoot : LifetimeScope;
	}
}
