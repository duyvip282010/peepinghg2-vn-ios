namespace LuXuan.UI
{
	public interface IHUDController
	{
		void Initialize(IUILayerManager uILayerManager);

		void ShowAll(bool instant = false);

		void Show(bool instant, params string[] Ids);

		bool IsShowing(string Id);

		void HideAll(bool instant = false);

		void Hide(bool instant, params string[] Ids);

		T GetHUD<T>() where T : IHUD;
	}
}
