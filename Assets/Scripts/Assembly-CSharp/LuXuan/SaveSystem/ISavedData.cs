namespace LuXuan.SaveSystem
{
	public interface ISavedData
	{
		static bool IsNullOrEmpty(ISavedData data)
		{
			return data?.IsEmpty() ?? true;
		}

		bool IsEmpty();
	}
}
