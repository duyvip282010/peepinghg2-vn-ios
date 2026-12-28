namespace LuXuan.UI
{
	public interface IHUD
	{
		string Id { get; }

		bool IsShowing { get; }

		void Show(bool instant);

		void Hide(bool instant);
	}
}
