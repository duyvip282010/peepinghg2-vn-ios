using System;
using LuXuan.AssetManagement;

namespace LuXuan.SceneManagement.Unity
{
	public class SceneInfoCollectionProvider_ScriptableObject : ISceneInfoCollectionProvider, IDisposable
	{
		private readonly IAssetService _assetService;

		private readonly ISceneInfoCollection _sceneInfoCollection;

		private readonly ISceneInfoCollection _sceneInfoCollectionClone;

		private const string SceneInfoCollectionAssetPath = "SceneLoad/SceneInfoCollection.asset";

		public SceneInfoCollectionProvider_ScriptableObject(IAssetService assetService)
		{
			_assetService = assetService;
			_sceneInfoCollection = LoadSceneInfoCollection(assetService);
			_sceneInfoCollectionClone = _sceneInfoCollection.DeepCopy();
		}

		private ISceneInfoCollection LoadSceneInfoCollection(IAssetService assetService)
		{
			return assetService.LoadAssetSync<SceneInfoCollection_ScriptableObject>("SceneLoad/SceneInfoCollection.asset");
		}

		public void Dispose()
		{
			_assetService.ReleaseAsset(_sceneInfoCollection);
		}

		public ISceneInfoCollection Get()
		{
			return _sceneInfoCollectionClone;
		}
	}
}
