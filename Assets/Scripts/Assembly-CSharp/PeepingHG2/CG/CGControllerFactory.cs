using LuXuan.AssetManagement;
using UnityEngine;

namespace PeepingHG2.CG
{
	public class CGControllerFactory
	{
		private readonly IAssetService _assetService;

		private static Vector2 _cgRootPosition = new Vector2(-1000f, 0f);

		public CGControllerFactory(IAssetService assetService)
		{
			_assetService = assetService;
		}

		public ICGController Create(string cgControllerPath)
		{
			GameObject gameObject = _assetService.InstantiatePrefabSync(cgControllerPath);
			gameObject.transform.position = _cgRootPosition;
			ICGController component = gameObject.GetComponent<ICGController>();
			component.BuildLiftimeScope();
			return component;
		}
	}
}
