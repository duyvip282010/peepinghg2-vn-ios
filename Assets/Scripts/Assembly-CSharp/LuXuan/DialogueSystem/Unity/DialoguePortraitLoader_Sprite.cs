using System;
using LuXuan.AssetManagement;

namespace LuXuan.DialogueSystem.Unity
{
	public class DialoguePortraitLoader_Sprite : DialoguePortraitLoader<DialogueSprites>
	{
		public DialoguePortraitLoader_Sprite(IAssetService assetService)
			: base(assetService)
		{
		}

		protected override void InvokeCallback(Action<IDialoguePortrait> callback, DialoguePortraitId Id, DialogueSprites loadedAsset)
		{
			callback?.Invoke(new DialoguePortrait_Sprite(Id, loadedAsset));
		}
	}
}
