using System;
using System.Collections.Generic;
using Common.Utilities;
using LuXuan.DialogueSystem;
using LuXuan.Localization;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[ParadoxNotion.Design.Icon("List", false, "")]
	[Name("Multiple Options", 0)]
	[Category("LuXuan")]
	[Description("顯示個多重選項，並根據條件決定有哪些選項。")]
	[Color("b3ff7f")]
	public class DialogueNode_MultipleOptions : ActionBasedDTNode, IDialogueNode
	{
		public const string ARG_ITEM_COUNT = "ItemCount";

		private IDialogueNodeEditorMediator _mediator;

		[SliderField(0f, 10f)]
		public float AvailableTime;

		[SerializeField]
		[AutoSortWithChildrenConnections]
		private List<DialogueNodeOptionParams> _availableOptions = new List<DialogueNodeOptionParams>();

		private readonly List<int> _shownOptionIndices = new List<int>();

		public int OptionCount => _availableOptions.Count;

		public override int maxOutConnections => _availableOptions.Count;

		public override bool requireActorSelection => true;

		public override string name => "Multiple Options";

		public void SetMediator(IDialogueNodeEditorMediator mediator)
		{
			_mediator = mediator;
		}

		public DialogueNodeOptionParams GetOption(int index)
		{
			return _availableOptions[index];
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			if (outConnections.Count == 0)
			{
				return Error("[DialogueNode_MultipleChoice.OnNodeExecute] 此節點沒有任何到連接到選項的節點！");
			}
			Dictionary<DialogueStringParams, int> dictionary = new Dictionary<DialogueStringParams, int>();
			_shownOptionIndices.Clear();
			for (int i = 0; i < _availableOptions.Count; i++)
			{
				DialogueNodeOptionParams dialogueNodeOptionParams = _availableOptions[i];
				ConditionTask condition = dialogueNodeOptionParams.Condition;
				if (condition != null && !condition.CheckOnce(finalActor.transform, blackboard))
				{
					continue;
				}
				bool isDisabled = false;
				DialogueNodeLineParams dialogueNodeLineParams = new DialogueNodeLineParams(dialogueNodeOptionParams.DialogueLine.LocalizedString);
				LocalizationArguments arguments = dialogueNodeLineParams.GetArguments();
				if (!string.IsNullOrEmpty(dialogueNodeOptionParams.ItemId))
				{
					int num = 0;
					if (Singleton<PPMainApplication>.Instance.GameManager.BagItemDic.TryGetValue(dialogueNodeOptionParams.ItemId, out var value))
					{
						num = value.Number;
					}
					arguments.AddArgument("ItemCount", num.ToString());
					if (dialogueNodeOptionParams.DisableIfItemNotEnough && num <= 0)
					{
						isDisabled = true;
					}
				}
				DialogueStringParams key = new DialogueStringParams(new LocalizationKey((Guid)dialogueNodeLineParams.LocalizedString.TableReference, (long)dialogueNodeLineParams.LocalizedString.TableEntryReference), arguments, isDisabled);
				if (dictionary.TryAdd(key, i))
				{
					_shownOptionIndices.Add(i);
				}
				else
				{
					PPLog.Warning($"[DialogueNode_MultipleChoice.OnNodeExecute] 第 {i} 個選項的字串與前面的選項完全相同，已略過。");
				}
			}
			if (dictionary.Count == 0)
			{
				PPLog.Error("[DialogueNode_MultipleChoice.OnNodeExecute] 此節點沒有任何可用的選項，結束對話。");
				DLGTree.Stop(success: false);
				return Status.Failure;
			}
			DialogueOptionParams optionParams = new DialogueOptionParams(dictionary, AvailableTime);
			_mediator.StartDialogueOptions(optionParams, OnOptionSelected);
			return Status.Running;
		}

		private void OnOptionSelected(int shownIndex)
		{
			if (shownIndex < 0 || shownIndex >= _shownOptionIndices.Count)
			{
				PPLog.Error($"[DialogueNode_MultipleChoice.OnOptionSelected] 顯示位置 {shownIndex} 超出範圍（共 {_shownOptionIndices.Count} 個），改用原值。");
				NodeEnd(shownIndex);
			}
			else
			{
				NodeEnd(_shownOptionIndices[shownIndex]);
			}
		}
	}
}
