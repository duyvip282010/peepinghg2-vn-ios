using System;
using UnityEngine;

namespace LuXuan.Unity.Attributes
{
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public class AutoNewReferenceAttribute : PropertyAttribute
	{
	}
}
