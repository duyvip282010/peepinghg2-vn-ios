using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPDragHSetting
	{
		public bool Enabled;

		public string AreaId;

		public List<PPDragTrackSetting> TargetTracks = new List<PPDragTrackSetting>();

		public Vector2 DragDirection = Vector2.up;

		public float TargetDistance = 0.5f;

		public float RegressionThreshold = 0.8f;

		[Header("Climax Chain")]
		public string ClimaxAnimation;

		public string ClimaxLoopAnimation;

		[Header("Cursor")]
		public PPBaseCursorType HoverCursor = PPBaseCursorType.Interactable;
	}
}
