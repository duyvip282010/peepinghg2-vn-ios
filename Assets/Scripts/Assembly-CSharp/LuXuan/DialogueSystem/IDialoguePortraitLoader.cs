using System;

namespace LuXuan.DialogueSystem
{
	public interface IDialoguePortraitLoader : IDisposable
	{
		bool IsLoading { get; }

		void LoadPortraitCallback(DialoguePortraitId Id, string assetPath, Action<IDialoguePortrait> callback);

		void CancelLoading();
	}
}
