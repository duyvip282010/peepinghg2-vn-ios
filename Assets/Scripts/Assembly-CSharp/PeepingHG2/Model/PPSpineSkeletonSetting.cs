using System;
using System.Collections.Generic;
using LuXuan.DialogueSystem;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPSpineSkeletonSetting
	{
		public DialogueActorId Actor;

		public string Variant;

		public AssetReferenceGameObject PrefabReference;

		public List<string> MainAnimations;

		public List<string> Emotions;

		public List<string> Skins;

		public Vector2 PortraitPosition;
	}
}
