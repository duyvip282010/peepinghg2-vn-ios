using System;
using System.Collections.Generic;
using LuXuan.DialogueSystem;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueControllerPool_AutoBubble : IDialogueControllerPool_AutoBubble, IDisposable
	{
		private readonly DialoguePresenterFactory_AutoBubble _presenterFactory;

		private readonly IDialogueActorSettingProvider _actorSettingProvider;

		private readonly IDialogueNodeEditorMediatorProvider _nodeEditorMediatorProvider;

		private readonly IDialogueTextFormatter _textFormatter;

		private readonly List<IDialogueController_AutoBubble> _wholePool = new List<IDialogueController_AutoBubble>();

		private readonly Stack<IDialogueController_AutoBubble> _idlePool = new Stack<IDialogueController_AutoBubble>();

		public DialogueControllerPool_AutoBubble(DialoguePresenterFactory_AutoBubble presenterFactory, IDialogueActorSettingProvider actorSettingProvider, IDialogueNodeEditorMediatorProvider nodeEditorMediatorProvider, IDialogueTextFormatter textFormatter)
		{
			_presenterFactory = presenterFactory;
			_actorSettingProvider = actorSettingProvider;
			_nodeEditorMediatorProvider = nodeEditorMediatorProvider;
			_textFormatter = textFormatter;
			InitializePool(3);
		}

		private void InitializePool(int initialSize)
		{
			for (int i = 0; i < initialSize; i++)
			{
				_idlePool.Push(Create());
			}
		}

		public void Dispose()
		{
			Clear();
		}

		public IDialogueController_AutoBubble Get()
		{
			if (_idlePool.Count > 0)
			{
				return _idlePool.Pop();
			}
			return Create();
		}

		public void Return(IDialogueController_AutoBubble pooledObj)
		{
			if (pooledObj != null)
			{
				_idlePool.Push(pooledObj);
			}
		}

		public void Clear()
		{
			foreach (IDialogueController_AutoBubble item in _wholePool)
			{
				item.Dispose();
			}
			_wholePool.Clear();
			_idlePool.Clear();
		}

		private IDialogueController_AutoBubble Create()
		{
			IDialogueController_AutoBubble dialogueController_AutoBubble = new DialogueController_AutoBubble(_presenterFactory, _actorSettingProvider, _nodeEditorMediatorProvider, _textFormatter);
			_wholePool.Add(dialogueController_AutoBubble);
			return dialogueController_AutoBubble;
		}
	}
}
