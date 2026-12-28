using System.Collections.Generic;
using LuXuan.DialogueSystem;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PeepingHG2.Model
{
	public class PPSpineSkeletonSettingsModel
	{
		public DialogueActorId Actor;

		public string Variant;

		public AssetReferenceGameObject PrefabReference;

		public List<string> MainAnimations;

		public List<string> Emotions;

		public List<string> Skins;

		public Vector2 PortraitPosition;

		public static PPSpineSkeletonSettingsModel Create(PPSpineSkeletonSetting meta)
		{
			return new PPSpineSkeletonSettingsModel(meta);
		}

		public static string GetKey(DialogueActorId actor, string variant)
		{
			string text = actor?.Id ?? "";
			if (!string.IsNullOrEmpty(variant))
			{
				return text + "#" + variant;
			}
			return text;
		}

		private PPSpineSkeletonSettingsModel(PPSpineSkeletonSetting meta)
		{
			Actor = meta.Actor;
			Variant = meta.Variant;
			PrefabReference = meta.PrefabReference;
			MainAnimations = meta.MainAnimations;
			Emotions = meta.Emotions;
			Skins = meta.Skins;
			PortraitPosition = meta.PortraitPosition;
		}
	}
}
