using System.Collections.Generic;
using LuXuan.UI;
using UnityEngine;
using VContainer;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueUIPool_AutoBubble : MonoBehaviour, IDialogueUIPool_AutoBubble
	{
		[SerializeField]
		private DialogueUI_AutoBubble _prefab;

		[SerializeField]
		private Transform _parent;

		[SerializeField]
		private int _initialSize = 3;

		private readonly List<IDialogueUI_AutoBubble> _wholePool = new List<IDialogueUI_AutoBubble>();

		private readonly Stack<IDialogueUI_AutoBubble> _idlePool = new Stack<IDialogueUI_AutoBubble>();

		private IUILayerManager _uILayerManager;

		[Inject]
		public void SetUILayerManager(IUILayerManager uILayerManager)
		{
			_uILayerManager = uILayerManager;
			foreach (DialogueUI_AutoBubble item in _wholePool)
			{
				item.Initialize(_uILayerManager);
			}
		}

		private void Start()
		{
			for (int i = 0; i < _initialSize; i++)
			{
				IDialogueUI_AutoBubble item = Create();
				_idlePool.Push(item);
			}
		}

		public IDialogueUI_AutoBubble Get()
		{
			if (_idlePool.Count > 0)
			{
				return _idlePool.Pop();
			}
			return Create();
		}

		public void Return(IDialogueUI_AutoBubble pooledObj)
		{
			if (pooledObj != null)
			{
				pooledObj.Activate(active: false);
				_idlePool.Push(pooledObj);
			}
		}

		private IDialogueUI_AutoBubble Create()
		{
			DialogueUI_AutoBubble dialogueUI_AutoBubble = Object.Instantiate(_prefab);
			dialogueUI_AutoBubble.transform.SetParent(_parent, worldPositionStays: false);
			if (_uILayerManager != null)
			{
				dialogueUI_AutoBubble.Initialize(_uILayerManager);
			}
			_wholePool.Add(dialogueUI_AutoBubble);
			return dialogueUI_AutoBubble;
		}
	}
}
