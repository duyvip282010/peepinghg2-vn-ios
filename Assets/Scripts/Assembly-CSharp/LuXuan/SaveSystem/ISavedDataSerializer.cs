namespace LuXuan.SaveSystem
{
	public interface ISavedDataSerializer
	{
		string Serialize(object data);

		T Deserialize<T>(string s);
	}
}
