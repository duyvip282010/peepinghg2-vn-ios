using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPCGSetting
	{
		public string CGId;

		public AssetReferenceGameObject PrefabReference;

		public Vector2 SpawnOffset;

		public List<string> MainAnimations;

		public List<float> MainAnimationDurations;

		public PPFreeHSetting FreeHSetting = new PPFreeHSetting();

		public PPDragHSetting DragHSetting = new PPDragHSetting();

		public PPClimaxSetting ClimaxSetting = new PPClimaxSetting();

		public PPCGOutfitSetting OutfitSetting = new PPCGOutfitSetting();

		public PPCGOnomatopoeiaSetting Onomatopoeia = new PPCGOnomatopoeiaSetting();
	}
}
