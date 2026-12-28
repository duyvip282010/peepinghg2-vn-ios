using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPTimeReactiveLocation : MonoBehaviour
	{
		[SerializeField]
		private List<PPTimeReactiveView> _reactiveViews;

		public void Init()
		{
			PPGameTimeManager gameTimeManager = Singleton<PPMainApplication>.Instance.GameTimeManager;
			foreach (PPTimeReactiveView reactiveView in _reactiveViews)
			{
				reactiveView.Init(gameTimeManager);
			}
		}
	}
}
