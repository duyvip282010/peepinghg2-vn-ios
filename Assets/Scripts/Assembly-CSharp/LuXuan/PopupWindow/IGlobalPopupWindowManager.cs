using System;
using Cysharp.Threading.Tasks;

namespace LuXuan.PopupWindow
{
	public interface IGlobalPopupWindowManager : IDisposable
	{
		bool IsOpened { get; }

		PopupWindow CurrentPopupWindow { get; }

		PopupWindowType CurrentWindowType { get; }

		void Open(PopupWindowType windowType, PopupWindowSetting setting);

		UniTask OpenAsync(PopupWindowType windowType, PopupWindowSetting setting);

		void Close();

		UniTask CloseAsync();
	}
}
