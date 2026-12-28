using System;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2
{
	[Serializable]
	public class PPNodeMoveData
	{
		[ParamLabel("移動ID")]
		public string MoveId;

		[ParamLabel("在哪一個空間")]
		public PPLocationType LocationType;

		[ParamLabel("目標位置")]
		public Vector2 TargetPosition = Vector2.zero;

		[ParamLabel("移動時間")]
		public float MoveDuration;

		[ParamLabel("到達目標後，等待多久時間才進行下一步驟")]
		public float WaitDuration;

		public PPNodeMoveData()
		{
			MoveId = string.Empty;
			LocationType = PPLocationType.None;
			TargetPosition = Vector2.zero;
			MoveDuration = 0f;
			WaitDuration = 0f;
		}

		public PPNodeMoveData(string moveId, PPLocationType locationType, Vector2 targetPosition, float moveDuration, float waitDuration)
		{
			MoveId = moveId;
			LocationType = locationType;
			MoveId = moveId;
			TargetPosition = targetPosition;
			MoveDuration = moveDuration;
			WaitDuration = waitDuration;
		}
	}
}
