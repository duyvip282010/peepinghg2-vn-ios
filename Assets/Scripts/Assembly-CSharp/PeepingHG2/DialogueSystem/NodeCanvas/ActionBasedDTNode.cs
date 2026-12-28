using NodeCanvas.DialogueTrees;
using NodeCanvas.Framework;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	public abstract class ActionBasedDTNode : DTNode, IUpdatable, IGraphElement, ITaskAssignable<ActionTask>, ITaskAssignable
	{
		[SerializeField]
		private ActionTask _action;

		private bool _actionEnd;

		private bool _nodeEnd;

		public Task task
		{
			get
			{
				return _action;
			}
			set
			{
				_action = (ActionTask)value;
			}
		}

		public static IDialogueNodeExecuteInterceptor ExecuteInterceptor { get; set; }

		public static IDialogueNodeExecuteInterceptor PostExecuteInterceptor { get; set; }

		public ActionTask GetAction()
		{
			return _action;
		}

		protected override void OnReset()
		{
			_actionEnd = false;
			_nodeEnd = false;
			_action?.EndAction(null);
		}

		protected sealed override Status OnExecute(Component agent, IBlackboard blackboard)
		{
			if (ExecuteInterceptor != null && ExecuteInterceptor.TryIntercept(this))
			{
				return Status.Success;
			}
			if (PostExecuteInterceptor != null && PostExecuteInterceptor.TryIntercept(this))
			{
				return Status.Success;
			}
			status = Status.Running;
			if (_action == null)
			{
				_actionEnd = true;
			}
			else if (_action.Execute(agent, blackboard) != Status.Running)
			{
				ActionEnd();
			}
			return OnNodeExecute(agent, blackboard);
		}

		protected virtual Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			return status;
		}

		public void Update()
		{
			if (status == Status.Running && !_actionEnd && _action.Execute(graphAgent, graphBlackboard) != Status.Running)
			{
				ActionEnd();
			}
			if (!_nodeEnd)
			{
				OnNodeUpdate();
			}
		}

		protected virtual void OnNodeUpdate()
		{
		}

		protected void ActionEnd()
		{
			_actionEnd = true;
			TryEndNode();
		}

		protected void NodeEnd(int index = 0)
		{
			_nodeEnd = true;
			TryEndNode(index);
		}

		private void TryEndNode(int index = 0)
		{
			if (_actionEnd && _nodeEnd)
			{
				if (DLGTree.currentNode != this)
				{
					PPLog.Warning($"[ActionBasedDTNode] Node '{name}' (ID {ID}) is no longer the current node of the dialogue tree; ignored this end, tree not advanced.");
					return;
				}
				status = Status.Success;
				DLGTree.Continue(index);
			}
		}

		public override void OnGraphPaused()
		{
			if (_action != null)
			{
				_action.Pause();
			}
		}
	}
}
