using LuXuan.Logo;
using LuXuan.SceneManagement;
using PeepingHG2.Logo;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace PeepingHG2
{
	public sealed class LifetimeScope_Logo : LifetimeScope
	{
		[SerializeField]
		private LuXuan.Logo.Logo _logo;

		private ISceneBuilder _sceneBuilder;

		public void SetSceneBuilder(ISceneBuilder sceneBuilder)
		{
			_sceneBuilder = sceneBuilder;
		}

		protected override void Configure(IContainerBuilder builder)
		{
			builder.RegisterEntryPoint<LogoPresenter>();
			builder.RegisterComponent(_logo).As<ILogo>();
			builder.Register((IObjectResolver _) => _sceneBuilder, Lifetime.Singleton);
		}
	}
}
