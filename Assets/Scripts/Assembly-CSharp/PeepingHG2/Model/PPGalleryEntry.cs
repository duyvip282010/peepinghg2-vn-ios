using System;
using System.Collections.Generic;
using FMODUnity;
using PeepingHG2.View;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPGalleryEntry
	{
		[ParamLabel("畫廊ID")]
		public string Id;

		[ParamLabel("類型")]
		public PPGalleryEntryType Type;

		public Sprite Thumbnail;

		public LocalizedString UnlockHint;

		[ParamLabel("對話樹ID")]
		public string StoryId;

		public EventReference ReplayMusic;

		public List<string> ReplayStartAudioConditions = new List<string>();

		public bool UseSceneFallbackAudio;

		public PPLocationType ReplaySceneLocation;

		public PPTimeOfDay ReplaySceneTimeOfDay;

		[ParamLabel("Prefab")]
		public GameObject Prefab;

		[ParamLabel("動畫名稱")]
		public string Animation;

		public Sprite Photo;

		public bool HasUnlockHint
		{
			get
			{
				if (UnlockHint != null)
				{
					return !UnlockHint.IsEmpty;
				}
				return false;
			}
		}

		public bool IsPhoto
		{
			get
			{
				if (Type == PPGalleryEntryType.Sprite)
				{
					return Photo != null;
				}
				return false;
			}
		}

		public bool IsPartyInteractive
		{
			get
			{
				if (Type == PPGalleryEntryType.Sprite && Prefab != null)
				{
					return Prefab.GetComponentInChildren<PPPartyCharacterView>(includeInactive: true) != null;
				}
				return false;
			}
		}
	}
}
