using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.UI
{
	public class UITransition : MonoBehaviour, IUITransition
	{
		[Tooltip("所有的轉場效果。")]
		[SerializeReference]
		[SubclassSelector]
		private List<IUITransition> _transitions = new List<IUITransition>();

		public void DoTransition(Selectable_LuXuan selectable, UITranstionState state, bool instant)
		{
			if (_transitions.Count > 0)
			{
				for (int i = 0; i < _transitions.Count; i++)
				{
					_transitions[i].DoTransition(selectable, state, instant);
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

		public void AddTranstion(IUITransition transition)
		{
			_transitions.Add(transition);
		}

		public void RemoveTransition(IUITransition transition)
		{
			_transitions.Remove(transition);
		}
	}
}
