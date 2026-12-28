using Cysharp.Threading.Tasks;

namespace LuXuan.SaveSystem
{
	public interface ILoadUseCase
	{
		(LoadResult, T) Load<T>(string fileName, bool encrypt, string encryptionPassword) where T : SavedRecordData;

		UniTask<(LoadResult, T)> LoadAsync<T>(string fileName, bool encrypt, string encryptionPassword) where T : SavedRecordData;
	}
}
