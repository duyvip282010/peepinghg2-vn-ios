using System.Collections.Generic;
using PeepingHG2.Character;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPInteractableLocation : MonoBehaviour
	{
		[ParamLabel("場景類型")]
		public PPLocationType LocationType;

		[ParamLabel("場景的入口位置 (預設)")]
		public Transform EntranceTransform;

		[Header("多個入口位置")]
		public List<PPEntrance> Entrances = new List<PPEntrance>();

		[Header("這個場景可互動的物件")]
		public List<PPInteractableObjViewBase> InteractableObjects;

		[Header("場景中傳送的可互動物件，包含不可傳送時")]
		public List<PPInteractableObjViewBase> WaypointInteractableObjects;

		[Header("場景鏡頭")]
		public PPCamera Camera;

		[Header("場景專屬 Render Texture 鏡頭（選填）")]
		[ParamLabel("進出場景時開關的鏡頭")]
		public UnityEngine.Camera ExtraRenderCamera;

		public void SetExtraCameraActive(bool active)
		{
			if (!(ExtraRenderCamera == null) && ExtraRenderCamera.enabled != active)
			{
				ExtraRenderCamera.enabled = active;
			}
		}

		public virtual void Init(CharacterView_Protagonist playerView)
		{
		}

		public virtual void Reload()
		{
		}
	}
}
