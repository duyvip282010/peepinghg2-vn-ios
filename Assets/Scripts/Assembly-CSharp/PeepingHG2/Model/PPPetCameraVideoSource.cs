using System;
using UnityEngine;
using UnityEngine.Video;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPPetCameraVideoSource
	{
		[Tooltip("影片 VideoClip（優先使用）。")]
		[ParamLabel("影片檔（優先）")]
		[SerializeField]
		private VideoClip _clip;

		[Tooltip("影片路徑 / URL（未指定 VideoClip 時使用）。")]
		[ParamLabel("影片路徑／URL")]
		[SerializeField]
		private string _url;

		public VideoClip Clip => _clip;

		public string Url => _url;

		public bool HasContent
		{
			get
			{
				if (!(_clip != null))
				{
					return !string.IsNullOrEmpty(_url);
				}
				return true;
			}
		}
	}
}
