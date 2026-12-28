using Cysharp.Threading.Tasks;
using LuXuan.Logo;
using LuXuan.SceneManagement;
using VContainer.Unity;

namespace PeepingHG2.Logo
{
	public class LogoPresenter : IStartable
	{
		private readonly ILogo _logo;

		private readonly ISceneBuilder _sceneBuilder;

		private readonly ISceneService _sceneService;

		public LogoPresenter(ILogo logo, ISceneBuilder sceneBuilder, ISceneService sceneService)
		{
			_logo = logo;
			_sceneBuilder = sceneBuilder;
			_sceneService = sceneService;
		}

		public void Start()
		{
			_logo.PlayLogo(OnLogoCompleted);
		}

		private void OnLogoCompleted()
		{
			_sceneBuilder.LoadAndBuildAsync(_sceneService.GetSingleSceneName(SceneType.MainMenu)).Forget();
		}
	}
}
