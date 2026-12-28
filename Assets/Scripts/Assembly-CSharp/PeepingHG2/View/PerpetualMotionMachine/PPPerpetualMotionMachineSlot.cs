using System;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View.PerpetualMotionMachine
{
	[Serializable]
	public class PPPerpetualMotionMachineSlot
	{
		[Tooltip("這一格要放的物品。開頁時看背包裡有沒有（HasItemInBag）")]
		[PPItemIdDropdown]
		public string ItemId;

		[Tooltip("槽位本體（IconFrame-*）。目前程式沒用到，留給之後的 hover 提示")]
		public GameObject SlotRoot;

		[Tooltip("持有物品時要打開的物件（槽位底下的 Image(on)）")]
		public GameObject OwnedObject;
	}
}
