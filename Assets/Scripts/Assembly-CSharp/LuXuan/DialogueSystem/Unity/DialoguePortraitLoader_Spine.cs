using System;
using LuXuan.AssetManagement;

namespace LuXuan.DialogueSystem.Unity
{
	public class DialoguePortraitLoader_Spine : DialoguePortraitLoader<DialogueMaterials>
	{
		public DialoguePortraitLoader_Spine(IAssetService assetService)
			: base(assetService)
		{
		}

		protected override void InvokeCallback(Action<IDialoguePortrait> callback, DialoguePortraitId Id, DialogueMaterials loadedAsset)
		{
			callback?.Invoke(new DialoguePortrait_Spine(Id, loadedAsset));
		}
	}
}
