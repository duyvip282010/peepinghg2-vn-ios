using System;
using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	[AddTypeMenu("SpineAnimation", 0)]
	public class DialogueSpinePortraitViewModel_SpineAnimation : IDialogueSpinePortraitViewModel
	{
		[SerializeField]
		private DialoguePortraitId _id;

		[SerializeField]
		private Renderer[] _renderers;

		[SerializeField]
		private SkeletonAnimation _skeletonAnimation;

		private readonly HashSet<Material> _oriMaterials = new HashSet<Material>();

		public DialoguePortraitId Id => _id;

		public void Initialize()
		{
			Renderer[] renderers = _renderers;
			for (int i = 0; i < renderers.Length; i++)
			{
				Material[] sharedMaterials = renderers[i].sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if (!(material == null))
					{
						_oriMaterials.Add(material);
					}
				}
			}
		}

		public void Activate(bool active)
		{
			if (_skeletonAnimation.enabled != active)
			{
				_skeletonAnimation.enabled = active;
			}
			Renderer[] renderers = _renderers;
			foreach (Renderer renderer in renderers)
			{
				if (renderer.enabled != active)
				{
					renderer.enabled = active;
				}
			}
		}

		public void SetMaterials(DialogueMaterials dMaterials)
		{
			foreach (Material oriMaterial in _oriMaterials)
			{
				Material material = dMaterials.GetMaterial(oriMaterial.name);
				_skeletonAnimation.CustomMaterialOverride[oriMaterial] = material;
			}
		}

		public void ResetMaterial()
		{
			foreach (Material oriMaterial in _oriMaterials)
			{
				_skeletonAnimation.CustomMaterialOverride.Remove(oriMaterial);
			}
		}

		public void SetSkin(DialoguePortraitSkinId skinId)
		{
			if (!DialoguePortraitSkinId.IsNullOrEmpty(skinId))
			{
				SetSpineSkin(skinId.Id);
			}
		}

		public void ResetSkin()
		{
			SetSpineSkin(_skeletonAnimation.initialSkinName);
		}

		private void SetSpineSkin(string skinName)
		{
			if (!string.IsNullOrEmpty(skinName))
			{
				Skeleton skeleton = _skeletonAnimation.Skeleton;
				skeleton.SetSkin(skinName);
				skeleton.SetSlotsToSetupPose();
				_skeletonAnimation.AnimationState.Apply(skeleton);
			}
		}

		public void SetEmotions(params DialoguePortraitEmotionId[] emotionIds)
		{
		}

		public void ResetEmotions()
		{
		}
	}
}
