using NodeCanvas.DialogueTrees;
using NodeCanvas.Framework;
using VContainer;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	public class DialogueNodeInjector
	{
		private readonly IObjectResolver _objectResolver;

		public DialogueNodeInjector(IObjectResolver objectResolver)
		{
			_objectResolver = objectResolver;
		}

		public void Inject(Node node)
		{
			if (node is ActionNode actionNode)
			{
				InjectAction(actionNode.action);
			}
			if (node is ActionBasedDTNode actionBasedDTNode)
			{
				InjectAction(actionBasedDTNode.GetAction());
			}
			if (node is DialogueNode_Condition dialogueNode_Condition)
			{
				InjectCondition(dialogueNode_Condition.GetCondition());
			}
			if (node is DialogueNode_MultipleCondition conditionNode)
			{
				InjectDialogueNode_MultipleCondition(conditionNode);
			}
			if (node is DialogueNode_MultipleOptions optionNode)
			{
				InjectDialogueNode_MultipleOptions(optionNode);
			}
			if (node is DialogueNode_ProbabilitySelector probabilitySelector)
			{
				InjectDialogueNode_ProbabilitySelector(probabilitySelector);
			}
		}

		private void InjectAction(ActionTask action)
		{
			if (action == null)
			{
				return;
			}
			if (action is ActionList actionList)
			{
				{
					foreach (ActionTask action2 in actionList.actions)
					{
						_objectResolver.Inject(action2);
					}
					return;
				}
			}
			_objectResolver.Inject(action);
		}

		private void InjectCondition(ConditionTask condition)
		{
			if (condition == null)
			{
				return;
			}
			if (condition is ConditionList conditionList)
			{
				{
					foreach (ConditionTask condition2 in conditionList.conditions)
					{
						_objectResolver.Inject(condition2);
					}
					return;
				}
			}
			_objectResolver.Inject(condition);
		}

		private void InjectDialogueNode_MultipleCondition(DialogueNode_MultipleCondition conditionNode)
		{
			if (conditionNode != null)
			{
				for (int i = 0; i < conditionNode.ConditionCount; i++)
				{
					InjectCondition(conditionNode.GetCondition(i));
				}
			}
		}

		private void InjectDialogueNode_MultipleOptions(DialogueNode_MultipleOptions optionNode)
		{
			if (optionNode == null)
			{
				return;
			}
			for (int i = 0; i < optionNode.OptionCount; i++)
			{
				DialogueNodeOptionParams option = optionNode.GetOption(i);
				if (option != null)
				{
					InjectCondition(option.Condition);
				}
			}
		}

		private void InjectDialogueNode_ProbabilitySelector(DialogueNode_ProbabilitySelector probabilitySelector)
		{
			if (probabilitySelector == null)
			{
				return;
			}
			for (int i = 0; i < probabilitySelector.OptionCount; i++)
			{
				DialogueNode_ProbabilitySelector.Option option = probabilitySelector.GetOption(i);
				if (option != null)
				{
					InjectCondition(option.Condition);
				}
			}
		}
	}
}
