using System.Collections.Generic;
using LuXuan.UI;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UI;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueBubbleArrowUI : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _arrowRect;

		[SerializeField]
		private RectTransform _arrowPathRect;

		[SerializeField]
		private SplineContainer _arrowPathSplineContainer;

		[SerializeField]
		private float _arrowPathInset = 10f;

		[SerializeField]
		private float _arrowPathCornerRadius = 20f;

		[SerializeField]
		private float _arrowPathTangentValue = 13.8f;

		public void UpdateArrow(Vector3 pointTarget)
		{
			Spline spline = _arrowPathSplineContainer.Spline;
			ApplyRoundedRectToSpline(spline, _arrowPathRect, _arrowPathInset, _arrowPathCornerRadius, _arrowPathTangentValue);
			SplineUtility.GetNearestPoint(spline, pointTarget, out var nearest, out var _);
			_arrowRect.localPosition = nearest;
			Vector3 vector = (Vector3)nearest - pointTarget;
			float z = Mathf.Atan2(vector.x, 0f - vector.y) * 57.29578f;
			_arrowRect.rotation = Quaternion.Euler(0f, 0f, z);
		}

		private void ApplyRoundedRectToSpline(Spline spline, RectTransform rectTrans, float inset, float cornerRadius, float tangentValue)
		{
			spline.Clear();
			List<Vector3> roundedRectPoints = rectTrans.GetRoundedRectPoints(local: true, inset, cornerRadius, 1);
			for (int i = 0; i < roundedRectPoints.Count; i++)
			{
				float num = -90f * ((float)i / 2f);
				if (i % 2 == 1)
				{
					num -= 45f;
				}
				Quaternion quaternion2 = Quaternion.Euler(0f, 0f, num);
				Vector3 vector = Vector3.zero;
				Vector3 vector2 = Vector3.zero;
				if (i % 2 == 1)
				{
					vector = new Vector3(0f, 0f - tangentValue, 0f);
				}
				else
				{
					vector2 = new Vector3(0f, tangentValue, 0f);
				}
				BezierKnot item = new BezierKnot(roundedRectPoints[i], vector, vector2, quaternion2);
				spline.Add(item);
			}
			spline.Closed = true;
		}

		public void RebuildLayout()
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(_arrowPathRect);
		}
	}
}
