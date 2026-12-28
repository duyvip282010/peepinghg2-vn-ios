using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.UI
{
	public class LToggleTransition : MonoBehaviour, IToggleTransition
	{
		[Tooltip("所有的轉場效果。")]
		[SerializeReference]
		[SubclassSelector]
		private List<IToggleTransition> _transitions = new List<IToggleTransition>();

		public void DoTransition(ToggleTranstionState state, bool instant)
		{
			if (_transitions.Count > 0)
			{
				for (int i = 0; i < _transitions.Count; i++)
				{
					_transitions[i].DoTransition(state, instant);
				}
			}
		}

		public void KillTransition(bool killAfterCompleted)
		{
			if (_transitions.Count > 0)
			{
				for (int i = 0; i < _transitions.Count; i++)
				{
					_transitions[i].KillTransition(killAfterCompleted);
				}
			}
		}

		public void AddTranstion(IToggleTransition transition)
		{
			_transitions.Add(transition);
		}

		public void RemoveTransition(IToggleTransition transition)
		{
			_transitions.Remove(transition);
		}
	}
}
