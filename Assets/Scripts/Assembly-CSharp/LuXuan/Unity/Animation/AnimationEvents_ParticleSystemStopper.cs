using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.Unity.Animation
{
	public class AnimationEvents_ParticleSystemStopper : MonoBehaviour
	{
		[Serializable]
		public class Stopper
		{
			[Tooltip("設置於 Animation Event 中，供於判斷要作用於哪個粒子效果。")]
			[SerializeField]
			private string _id = "";

			[Tooltip("要作用的粒子效果。")]
			[SerializeField]
			private ParticleSystem _particle;

			public string Id => _id;

			public void Stop()
			{
				_particle.Stop();
			}
		}

		[SerializeField]
		private List<Stopper> _stoppers;

		public void StopParticleSystem(string Id)
		{
			Stopper stopper = _stoppers.Find((Stopper x) => x.Id == Id);
			if (stopper != null)
			{
				stopper.Stop();
				return;
			}
			throw new NullReferenceException("[AnimationEvents_ParticleSystemStopper.StopParticleSystem] ID = " + Id + " 的粒子效果不存在，無法停止。");
		}
	}
}
