using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class UnityUIContainerTemplate : UnityUIContentTemplate
	{
		[NonSerialized]
		private List<UnityUIContentTemplate> m_instances = new List<UnityUIContentTemplate>();

		public List<UnityUIContentTemplate> instances => m_instances;

		public void AddInstanceToContainer(UnityUIContentTemplate instance)
		{
			instance.gameObject.SetActive(value: true);
			instances.Add(instance);
			instance.transform.SetParent(transform, worldPositionStays: false);
		}

		public override void Despawn()
		{
			instances.ForEach((UnityUIContentTemplate instance) =>
			{
				instance.Despawn();
			});
			instances.Clear();
			base.Despawn();
		}
	}
}
