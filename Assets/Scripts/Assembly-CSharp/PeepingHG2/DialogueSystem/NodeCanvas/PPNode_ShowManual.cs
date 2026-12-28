using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("打開社畜大全手冊", 0)]
	[Category("頁面控制")]
	[Description("強制打開社畜大全，停在指定條目／分頁；玩家關閉手冊後才推進下一個節點")]
	public class PPNode_ShowManual : ActionBasedDTNode
	{
		public PPNoedManaualType ManaualType;

		[Tooltip("開啟時直接停留的分頁（從 0 起算，超出範圍會停在最後一頁）")]
		public int PageIndex;

		public override string name
		{
			get
			{
				if (ManaualType == PPNoedManaualType.None)
				{
					return "沒有設定打開的介面";
				}
				string displayName = GetDisplayName(ManaualType);
				if (PageIndex <= 0)
				{
					return "打開 " + displayName + " 的教學頁面";
				}
				return $"打開 {displayName} 的教學頁面（第 {PageIndex + 1} 分頁）";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			string manualId = GetManualId(ManaualType);
			Singleton<PPNodeAction>.Instance.ShowManual(manualId, PageIndex, HandleShowComplete);
			return Status.Running;
		}

		private void HandleShowComplete()
		{
			NodeEnd();
		}

		public static string GetManualId(PPNoedManaualType manaualType)
		{
			return manaualType switch
			{
				PPNoedManaualType.Investigation => "investigation", 
				PPNoedManaualType.Monitor => "monitor", 
				PPNoedManaualType.Manual => "manual", 
				PPNoedManaualType.Basic => "basic", 
				PPNoedManaualType.Bag => "bag", 
				PPNoedManaualType.Time => "time", 
				PPNoedManaualType.Browser => "browser", 
				PPNoedManaualType.Performance => "performance", 
				PPNoedManaualType.Messenger => "messenger", 
				PPNoedManaualType.Horny => "horny", 
				PPNoedManaualType.Shop => "shop", 
				PPNoedManaualType.Skill => "skill", 
				PPNoedManaualType.Underwear => "underwear", 
				PPNoedManaualType.Buttons => "buttons", 
				_ => string.Empty, 
			};
		}

		private static string GetDisplayName(PPNoedManaualType manaualType)
		{
			return manaualType switch
			{
				PPNoedManaualType.Investigation => "調查記錄", 
				PPNoedManaualType.Monitor => "監控系統", 
				PPNoedManaualType.Manual => "社畜大全", 
				PPNoedManaualType.Basic => "基礎操作", 
				PPNoedManaualType.Bag => "公事包", 
				PPNoedManaualType.Time => "切換時間", 
				PPNoedManaualType.Browser => "瀏覽器", 
				PPNoedManaualType.Performance => "業績系統", 
				PPNoedManaualType.Messenger => "聊天室", 
				PPNoedManaualType.Horny => "淫亂度", 
				PPNoedManaualType.Shop => "紳士商店", 
				PPNoedManaualType.Skill => "技能", 
				PPNoedManaualType.Underwear => "嗅診", 
				PPNoedManaualType.Buttons => "按鈕", 
				_ => manaualType.ToString(), 
			};
		}
	}
}
