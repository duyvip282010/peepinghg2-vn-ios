using System.Collections.Generic;
using NodeCanvas.DialogueTrees;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	public class DialogueTreeControllerPool : MonoBehaviour
	{
		[SerializeField]
		private DialogueTreeController _prefab;

		[SerializeField]
		private Transform _parent;

		[SerializeField]
		private int _initialSize = 3;

		private readonly Stack<DialogueTreeController> _pool = new Stack<DialogueTreeController>();

		private void Start()
		{
			for (int i = 0; i < _initialSize; i++)
			{
				DialogueTreeController dialogueTreeController = Create();
				dialogueTreeController.gameObject.SetActive(value: false);
				_pool.Push(dialogueTreeController);
			}
		}

		public DialogueTreeController Get()
		{
			if (_pool.Count > 0)
			{
				DialogueTreeController dialogueTreeController = _pool.Pop();
				dialogueTreeController.gameObject.SetActive(value: true);
				return dialogueTreeController;
			}
			return Create();
		}

		public void Return(DialogueTreeController pooledObj)
		{
			if (!(pooledObj == null))
			{
				pooledObj.graph = null;
				pooledObj.gameObject.SetActive(value: false);
				_pool.Push(pooledObj);
			}
		}

		private DialogueTreeController Create()
		{
			DialogueTreeController dialogueTreeController = Object.Instantiate(_prefab);
			dialogueTreeController.transform.SetParent(_parent, worldPositionStays: false);
			return dialogueTreeController;
		}
	}
}
