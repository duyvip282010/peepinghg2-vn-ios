using System.Reflection;
using UnityEngine;

namespace UnityChan
{
	public class SpringManager : MonoBehaviour
	{
		public float dynamicRatio = 1f;

		public float stiffnessForce;

		public AnimationCurve stiffnessCurve;

		public float dragForce;

		public AnimationCurve dragCurve;

		public SpringBone[] springBones;

		private void Start()
		{
			UpdateParameters();
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
			if (dynamicRatio == 0f || springBones == null)
			{
				return;
			}
			for (int i = 0; i < springBones.Length; i++)
			{
				if (springBones[i] != null && dynamicRatio > springBones[i].threshold)
				{
					springBones[i].UpdateSpring();
				}
			}
		}

		private void UpdateParameters()
		{
			UpdateParameter("stiffnessForce", stiffnessForce, stiffnessCurve);
			UpdateParameter("dragForce", dragForce, dragCurve);
		}

		private void UpdateParameter(string fieldName, float baseValue, AnimationCurve curve)
		{
			if (curve == null || curve.length == 0 || springBones == null || springBones.Length == 0 || springBones[0] == null)
			{
				return;
			}
			float time = curve.keys[0].time;
			float time2 = curve.keys[curve.length - 1].time;
			FieldInfo field = springBones[0].GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public);
			if (field == null)
			{
				return;
			}
			for (int i = 0; i < springBones.Length; i++)
			{
				if (springBones[i] != null && !springBones[i].isUseEachBoneForceSettings)
				{
					float num = ((springBones.Length > 1) ? ((float)i / (float)(springBones.Length - 1)) : 0f);
					float num2 = curve.Evaluate(time + (time2 - time) * num);
					field.SetValue(springBones[i], baseValue * num2);
				}
			}
		}
	}
}
