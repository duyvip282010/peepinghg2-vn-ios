using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.UI
{
	public class LScrollSnapTransitionMono_Multiple : MonoBehaviour, ILScrollSnapTransition
	{
		[Tooltip("所有的轉場效果。")]
		[SerializeReference]
		[SubclassSelector]
		private List<ILScrollSnapTransition> _transitions = new List<ILScrollSnapTransition>();

		public void OnTransition(float offsetFromViewportCenter)
		{
			if (_transitions.Count > 0)
			{
				for (int i = 0; i < _transitions.Count; i++)
				{
					_transitions[i].OnTransition(offsetFromViewportCenter);
				}
			}
		}

		public void AddTranstion(ILScrollSnapTransition transition)
		{
			_transitions.Add(transition);
		}

		public void RemoveTransition(ILScrollSnapTransition transition)
		{
			_transitions.Remove(transition);
		}
	}
}
