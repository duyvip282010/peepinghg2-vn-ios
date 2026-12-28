using System;
using System.Collections.Generic;
using LuXuan.Unity.Animation;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	[AddTypeMenu("SpineMecanim", 0)]
	public class DialogueSpinePortraitViewModel_SpineMecanim : IDialogueSpinePortraitViewModel
	{
		[SerializeField]
		private DialoguePortraitId _id;

		[SerializeField]
		private Renderer[] _renderers;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private SkeletonMecanim _skeletonMecanim;

		private readonly HashSet<Material> _oriMaterials = new HashSet<Material>();

		private bool _isFirstAnimationWhenActive = true;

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
			if (_skeletonMecanim.enabled != active)
			{
				_skeletonMecanim.enabled = active;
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
				_skeletonMecanim.CustomMaterialOverride[oriMaterial] = material;
			}
		}

		public void ResetMaterial()
		{
			foreach (Material oriMaterial in _oriMaterials)
			{
				_skeletonMecanim.CustomMaterialOverride.Remove(oriMaterial);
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
			SetSpineSkin(_skeletonMecanim.initialSkinName);
		}

		private void SetSpineSkin(string skinName)
		{
			if (!string.IsNullOrEmpty(skinName))
			{
				Skeleton skeleton = _skeletonMecanim.Skeleton;
				skeleton.SetSkin(skinName);
				skeleton.SetSlotsToSetupPose();
				_skeletonMecanim.Translator.Apply(skeleton);
			}
		}

		public void SetEmotions(params DialoguePortraitEmotionId[] emotionIds)
		{
			if (emotionIds == null || emotionIds.Length == 0)
			{
				if (_isFirstAnimationWhenActive)
				{
					_isFirstAnimationWhenActive = false;
				}
			}
			else if (_isFirstAnimationWhenActive)
			{
				_isFirstAnimationWhenActive = false;
				DialoguePortraitEmotionId[] array = emotionIds;
				foreach (DialoguePortraitEmotionId dialoguePortraitEmotionId in array)
				{
					if (_animator.HasStateInAnyLayer(dialoguePortraitEmotionId))
					{
						_animator.Play(dialoguePortraitEmotionId, -1, 0f);
						_animator.Update(0f);
					}
					else
					{
						PPLog.Warning($"[DialogueSpinePortraitViewModel_SpineMecanim.SetEmotions] Animator 無法播放表情：{dialoguePortraitEmotionId}。" + "請檢查是否未設置到，或是 State 跟參數名稱是否一致。");
					}
				}
			}
			else
			{
				DialoguePortraitEmotionId[] array = emotionIds;
				foreach (DialoguePortraitEmotionId dialoguePortraitEmotionId2 in array)
				{
					_animator.SetTrigger(dialoguePortraitEmotionId2);
				}
			}
		}

		public void ResetEmotions()
		{
			_isFirstAnimationWhenActive = true;
			_animator.Rebind();
			_animator.Update(0f);
		}
	}
}
