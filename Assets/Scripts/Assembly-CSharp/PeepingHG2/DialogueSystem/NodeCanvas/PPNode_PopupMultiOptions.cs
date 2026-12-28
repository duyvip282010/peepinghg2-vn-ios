using System;
using System.Collections.Generic;
using Common.Utilities;
using LuXuan.PopupWindow;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("彈跳視窗 (多重選項)", 0)]
	[Category("劇情")]
	[Description("開啟一個全域彈跳視窗，並根據玩家選擇的按鈕執行對應的分支。")]
	[ParadoxNotion.Design.Icon("List", false, "")]
	public class PPNode_PopupMultiOptions : ActionBasedDTNode
	{
		[Serializable]
		public class OptionData
		{
			public DialogueNodeLineParams Label = new DialogueNodeLineParams();
		}

		public DialogueNodeLineParams Title = new DialogueNodeLineParams();

		public DialogueNodeLineParams Message = new DialogueNodeLineParams();

		public Sprite Icon;

		[SerializeField]
		[AutoSortWithChildrenConnections]
		public List<OptionData> Options = new List<OptionData>();

		[Tooltip("按下 Cancel（ESC）時所要反應的按鈕索引 (0-based)，-1 或超出範圍＝最後一個選項。")]
		public int CancelIndex = -1;

		public override int maxOutConnections => Options.Count;

		public override bool requireActorSelection => false;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			if (Options == null || Options.Count == 0)
			{
				return Error("沒有設置任何選項。");
			}
			PopupWindowButtonSetting[] array = new PopupWindowButtonSetting[Options.Count];
			for (int i = 0; i < Options.Count; i++)
			{
				int index = i;
				Options[i].Label.LocalizedString.Arguments = new object[1] { blackboard };
				array[i] = new PopupWindowButtonSetting(Options[i].Label.LocalizedString, () =>
				{
					OnOptionSelected(index);
				});
			}
			Title.LocalizedString.Arguments = new object[1] { blackboard };
			Message.LocalizedString.Arguments = new object[1] { blackboard };
			int buttonSettingOnCancel = ((CancelIndex >= 0 && CancelIndex < Options.Count) ? CancelIndex : (Options.Count - 1));
			PopupWindowSetting_MutiOptions setting = new PopupWindowSetting_MutiOptions(Title.LocalizedString, Message.LocalizedString, Icon, array, buttonSettingOnCancel);
			if (Singleton<PPMainApplication>.Instance.GlobalPopupWindowManager == null)
			{
				return Error("GlobalPopupWindowManager 不存在。");
			}
			Singleton<PPMainApplication>.Instance.GlobalPopupWindowManager.Open(PopupWindowType.MutiOptions, setting);
			return Status.Running;
		}

		private void OnOptionSelected(int index)
		{
			Singleton<PPMainApplication>.Instance.GlobalPopupWindowManager.Close();
			NodeEnd(index);
		}
	}
}
