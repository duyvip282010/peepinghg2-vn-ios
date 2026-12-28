using System;
using Cysharp.Threading.Tasks;

namespace LuXuan.Audio
{
	public interface ILAudioBankManager : IDisposable
	{
		bool IsInitialized { get; }

		bool IsLoadingBank { get; }

		void LoadBankSync(params string[] bankNames);

		UniTask LoadBankAsync(params string[] bankNames);

		void UnloadBank(params string[] bankNames);

		void SwitchBankSync(params string[] bankNames);

		UniTask SwitchBankAsync(params string[] bankNames);
	}
}
