using System;

namespace LuXuan.DialogueSystem.Unity
{
	public class DialoguePortraitLoader_None : IDialoguePortraitLoader, IDisposable
	{
		public bool IsLoading => false;

		public void Dispose()
		{
		}

		public void LoadPortraitCallback(DialoguePortraitId Id, string assetPath, Action<IDialoguePortrait> callback)
		{
		}

		public void CancelLoading()
		{
		}
	}
}
