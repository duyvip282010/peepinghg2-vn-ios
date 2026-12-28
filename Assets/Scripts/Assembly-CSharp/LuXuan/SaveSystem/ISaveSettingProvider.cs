using System.Collections.Generic;

namespace LuXuan.SaveSystem
{
	public interface ISaveSettingProvider
	{
		T Get<T>(string saveType) where T : ISaveSettings;

		IEnumerable<ISaveSettings> GetAll();
	}
}
