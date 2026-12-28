using System;
using System.Collections.Generic;
using LuXuan.AssetManagement;
using NodeCanvas.DialogueTrees;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	public class DialogueTreeProvider_NodeCanvas : IDisposable
	{
		private readonly IAssetService _assetService;

		private readonly IList<DialogueTree> _dialogueTrees;

		private readonly Dictionary<string, DialogueTree> _dialogueTreeDict = new Dictionary<string, DialogueTree>();

		private const string DialogueTreesPath = "DialogueTrees";

		public DialogueTreeProvider_NodeCanvas(IAssetService assetService)
		{
			_assetService = assetService;
			_dialogueTrees = LoadDialogueTrees(assetService);
			foreach (DialogueTree dialogueTree in _dialogueTrees)
			{
				string name = dialogueTree.name;
				if (_dialogueTreeDict.ContainsKey(name))
				{
					throw new Exception("[DialogueTreeProvider_NodeCanvas] 已經有相同的對話樹：" + name + "，請檢查兩個對話樹是否設置到同個名稱！");
				}
				_dialogueTreeDict[name] = dialogueTree;
			}
		}

		private IList<DialogueTree> LoadDialogueTrees(IAssetService assetService)
		{
			string[] assetKeys = new string[1] { "DialogueTrees" };
			return assetService.LoadAssetsSync<DialogueTree>(assetKeys);
		}

		public void Dispose()
		{
			_assetService.ReleaseAsset(_dialogueTrees);
		}

		public bool TryGet(string id, out DialogueTree dialogueTree)
		{
			return _dialogueTreeDict.TryGetValue(id, out dialogueTree);
		}

		public void RegisterReferencedTree(DialogueTree dialogueTree)
		{
			_dialogueTreeDict.TryAdd(dialogueTree.name, dialogueTree);
		}

		public IEnumerable<DialogueTree> GetAll()
		{
			return _dialogueTrees;
		}
	}
}
