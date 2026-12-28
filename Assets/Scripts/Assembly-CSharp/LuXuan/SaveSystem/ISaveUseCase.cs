using Cysharp.Threading.Tasks;

namespace LuXuan.SaveSystem
{
	public interface ISaveUseCase
	{
		SaveResult Save(string fileName, bool encrypt, string encryptionPassword, SavedRecordData data);

		UniTask<SaveResult> SaveAsync(string fileName, bool encrypt, string encryptionPassword, SavedRecordData data);
	}
}
