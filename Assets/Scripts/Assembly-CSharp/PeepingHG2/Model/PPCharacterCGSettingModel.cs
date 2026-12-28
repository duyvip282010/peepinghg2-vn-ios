using System.Collections.Generic;
using LuXuan.DialogueSystem;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PeepingHG2.Model
{
	public class PPCharacterCGSettingModel
	{
		public DialogueActorId Actor;

		public string CGId;

		public AssetReferenceGameObject PrefabReference;

		public Vector2 SpawnOffset;

		public List<string> MainAnimations;

		public List<float> MainAnimationDurations;

		public PPFreeHSetting FreeHSetting;

		public PPDragHSetting DragHSetting;

		public PPClimaxSetting ClimaxSetting;

		public PPCGOutfitSetting OutfitSetting;

		public PPCGOnomatopoeiaSetting Onomatopoeia;

		public static PPCharacterCGSettingModel Create(DialogueActorId actor, PPCGSetting setting)
		{
			return new PPCharacterCGSettingModel(actor, setting);
		}

		private PPCharacterCGSettingModel(DialogueActorId actor, PPCGSetting setting)
		{
			Actor = actor;
			CGId = setting.CGId;
			PrefabReference = setting.PrefabReference;
			SpawnOffset = setting.SpawnOffset;
			MainAnimations = setting.MainAnimations;
			MainAnimationDurations = setting.MainAnimationDurations;
			FreeHSetting = setting.FreeHSetting;
			DragHSetting = setting.DragHSetting;
			ClimaxSetting = setting.ClimaxSetting;
			OutfitSetting = setting.OutfitSetting ?? new PPCGOutfitSetting();
			Onomatopoeia = setting.Onomatopoeia;
		}

		public float GetAnimationDuration(string animation)
		{
			if (MainAnimationDurations.Count == 0)
			{
				return 0f;
			}
			return MainAnimationDurations[MainAnimations.IndexOf(animation)];
		}
	}
}
