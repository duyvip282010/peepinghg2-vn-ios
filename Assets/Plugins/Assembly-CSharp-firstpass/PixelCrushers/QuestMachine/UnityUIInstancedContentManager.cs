using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class UnityUIInstancedContentManager
	{
		protected List<UnityUIContentTemplate> instances = new List<UnityUIContentTemplate>();

		protected List<UnityUIContentTemplate> retiredInstances = new List<UnityUIContentTemplate>();

		public List<UnityUIContentTemplate> instancedContent => instances;

		public void Clear()
		{
			ClearList(instances);
		}

		protected void ClearList(List<UnityUIContentTemplate> list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				list[i].Despawn();
			}
			list.Clear();
		}

		public void Add(UnityUIContentTemplate instance, RectTransform container)
		{
			if (container == null)
			{
				Debug.LogError("Quest Machine: Container isn't assigned to hold instance of UI template.", instance);
				return;
			}
			instance.gameObject.SetActive(value: true);
			instances.Add(instance);
			instance.transform.SetParent(container, worldPositionStays: false);
		}

		public void Remove(UnityUIContentTemplate instance)
		{
			instances.Remove(instance);
			instance.Despawn();
		}

		public UnityUIContentTemplate GetLastAdded()
		{
			if (instances.Count <= 0)
			{
				return null;
			}
			return instances[instances.Count - 1];
		}

		public void RetireInstances()
		{
			retiredInstances.Clear();
			retiredInstances.AddRange(instancedContent);
			instancedContent.Clear();
		}

		public void DespawnRetiredInstances()
		{
			ClearList(retiredInstances);
		}

		public UnityUITextTemplate AcquireTextInstance(UnityUITextTemplate template, string text)
		{
			UnityUIContentTemplate unityUIContentTemplate = retiredInstances.Find((UnityUIContentTemplate x) => x is UnityUITextTemplate && (x as UnityUITextTemplate).Matches(text));
			if (unityUIContentTemplate != null)
			{
				retiredInstances.Remove(unityUIContentTemplate);
				unityUIContentTemplate.transform.SetAsLastSibling();
				return unityUIContentTemplate as UnityUITextTemplate;
			}
			UnityUITextTemplate unityUITextTemplate = Object.Instantiate(template);
			unityUITextTemplate.Assign(text);
			return unityUITextTemplate;
		}
	}
}
