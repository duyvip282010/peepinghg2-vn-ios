using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.Unity.Animation
{
	public class AnimationEvents_ParticleSystemPlayer : MonoBehaviour
	{
		[Serializable]
		public class Player
		{
			[Tooltip("設置於 Animation Event 中，供於判斷要作用於哪個粒子效果。")]
			[SerializeField]
			private string _id = "";

			[Tooltip("要作用的粒子效果。")]
			[SerializeField]
			private ParticleSystem _particle;

			public string Id => _id;

			public void Play()
			{
				_particle.Play();
			}
		}

		[SerializeField]
		private List<Player> _players;

		public void PlayParticleSystem(string Id)
		{
			Player player = _players.Find((Player x) => x.Id == Id);
			if (player != null)
			{
				player.Play();
				return;
			}
			throw new NullReferenceException("[AnimationEvents_ParticleSystemPlayer.PlayParticleSystem] ID = " + Id + " 的粒子效果不存在，無法播放。");
		}
	}
}
