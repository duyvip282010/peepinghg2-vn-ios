using System;
using Cysharp.Threading.Tasks;

namespace LuXuan.UI
{
	public interface IMenu : IUILayer
	{
		bool IsInitialized { get; }

		bool IsOpened { get; }

		bool IsOpening { get; }

		bool IsClosing { get; }

		event Action BeforeOpened;

		event Action Opening;

		event Action AfterOpened;

		event Action BeforeClosed;

		event Action Closing;

		event Action AfterClosed;

		void Initialize(IUILayerManager uILayerManager);

		void Open();

		void Open(bool instant);

		void Open(bool instant, bool checkIfClosed, bool notify, bool playAudio);

		UniTask OpenAsync(bool instant);

		UniTask OpenAsync(bool instant, bool checkIfClosed, bool notify, bool playAudio);

		void Close();

		void Close(bool instant);

		void Close(bool instant, bool checkIfOpened, bool notify, bool playAudio);

		UniTask CloseAsync(bool instant);

		UniTask CloseAsync(bool instant, bool checkIfOpened, bool notify, bool playAudio);

		void Toggle(bool instant);

		void Toggle(bool instant, bool checkIfOpenedClosed, bool notify, bool playAudio);

		UniTask ToggleAsync(bool instant);

		UniTask ToggleAsync(bool instant, bool checkIfOpenedClosed, bool notify, bool playAudio);
	}
}
