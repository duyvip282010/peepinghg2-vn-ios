using System;
using System.Collections.Generic;
using LuXuan.DialogueSystem;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPGalleryActorGroup
	{
		public DialogueActorId Actor;

		public Sprite FolderThumbnail;

		[ParamLabel("Spine縮放")]
		public float SpineScale = 1f;

		[ParamLabel("Spine位移")]
		public Vector2 SpineOffset;

		[ParamLabel("Spine Skin（留空＝第一個）")]
		public string SpineSkin;

		[ParamLabel("Spine主動畫（留空＝預設）")]
		public string SpineAnimation;

		[ParamLabel("主動畫循環")]
		public bool SpineAnimationLoop = true;

		public List<PPAnimationTrack> SpineAdditionalAnimations = new List<PPAnimationTrack>();

		[ParamLabel("畫廊項目")]
		public List<string> EntryIds = new List<string>();

		public bool HasCustomSpineAnimation
		{
			get
			{
				if (string.IsNullOrEmpty(SpineAnimation))
				{
					if (SpineAdditionalAnimations != null)
					{
						return SpineAdditionalAnimations.Count > 0;
					}
					return false;
				}
				return true;
			}
		}
	}
}
