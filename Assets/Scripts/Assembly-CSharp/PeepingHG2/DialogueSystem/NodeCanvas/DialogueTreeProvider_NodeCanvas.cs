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
			_dialogueTrees = LoadDialogueTrees(assetService) ?? new List<DialogueTree>();
			if (_dialogueTrees.Count == 0)
			{
				UnityEngine.Debug.LogError("[DialogueTreeProvider_NodeCanvas] Loaded 0 DialogueTrees for label 'DialogueTrees'!");
			}
			foreach (DialogueTree dialogueTree in _dialogueTrees)
			{
				if (dialogueTree == null) continue;
				string name = dialogueTree.name;
				if (string.IsNullOrEmpty(name)) continue;
				if (_dialogueTreeDict.ContainsKey(name))
				{
					UnityEngine.Debug.LogWarning("[DialogueTreeProvider_NodeCanvas] Duplicate DialogueTree name skipped: " + name);
					continue;
				}
				_dialogueTreeDict[name] = dialogueTree;
			}
		}

		private IList<DialogueTree> LoadDialogueTrees(IAssetService assetService)
		{
			string[] assetKeys = new string[1] { "DialogueTrees" };
			return assetService.LoadAssetsSync<DialogueTree>(assetKeys) ?? new List<DialogueTree>();
		}

		public void Dispose()
		{
			if (_dialogueTrees != null)
			{
				_assetService?.ReleaseAsset(_dialogueTrees);
			}
		}

		public bool TryGet(string id, out DialogueTree dialogueTree)
		{
			if (string.IsNullOrEmpty(id))
			{
				dialogueTree = null;
				return false;
			}
			return _dialogueTreeDict.TryGetValue(id, out dialogueTree);
		}

		public void RegisterReferencedTree(DialogueTree dialogueTree)
		{
			if (dialogueTree != null && !string.IsNullOrEmpty(dialogueTree.name))
			{
				_dialogueTreeDict.TryAdd(dialogueTree.name, dialogueTree);
			}
		}

		public IEnumerable<DialogueTree> GetAll()
		{
			return _dialogueTrees;
		}
	}
}
