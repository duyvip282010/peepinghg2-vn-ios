using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace LuXuan.UI
{
	public class LToggleGroup : UIBehaviour
	{
		[Serializable]
		public class SwitchToToggleEvent : UnityEvent<LToggle>
		{
		}

		[Tooltip("當切換到的 Toggle 不可互動而選擇相鄰的切換器時，是否要用循環的方式選擇？")]
		[SerializeField]
		private bool _wrapAroundWhenSelectNeighbour;

		private readonly List<LToggle> _toggles = new List<LToggle>();

		public SwitchToToggleEvent OnSwitchToToggleEvent;

		public int ToggleCount => _toggles.Count;

		public LToggle CurrentToggle { get; private set; }

		protected override void Awake()
		{
			GetTogglesFromChild();
		}

		public void GetTogglesFromChild()
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				if (transform.GetChild(i).TryGetComponent<LToggle>(out var component))
				{
					AddToggle(component);
				}
			}
		}

		public void AddToggle(LToggle toggle)
		{
			if (!_toggles.Contains(toggle))
			{
				toggle.SetToggleGroup(this);
				_toggles.Add(toggle);
			}
		}

		public void AddToogleRange(IEnumerable<LToggle> toggles)
		{
			foreach (LToggle toggle in toggles)
			{
				AddToggle(toggle);
			}
		}

		public void RemoveToggle(LToggle toggle)
		{
			if (_toggles.Contains(toggle))
			{
				toggle.SetToggleGroup(null);
				_toggles.Remove(toggle);
			}
		}

		public LToggle GetToggle(int index)
		{
			return _toggles[index];
		}

		public bool ContainToggle(LToggle toggle)
		{
			return _toggles.Contains(toggle);
		}

		public virtual void ClearToggles()
		{
			ClearCurrentToggle();
			_toggles.Clear();
		}

		public virtual void ClearCurrentToggle()
		{
			CurrentToggle = null;
		}

		public bool SwitchToToggle(LToggle toggle)
		{
			return SwitchToToggle(toggle, ignoreSameToggle: true);
		}

		public bool SwitchToToggle(int index)
		{
			return SwitchToToggle(index, ignoreSameToggle: true);
		}

		public bool SwitchToToggle(LToggle toggle, bool ignoreSameToggle, bool notifyEvent = true, bool playAudio = true, bool instantTransition = false)
		{
			return SwitchToToggle(_toggles.IndexOf(toggle), ignoreSameToggle, notifyEvent, playAudio, instantTransition);
		}

		public virtual bool SwitchToToggle(int index, bool ignoreSameToggle, bool notifyEvent = true, bool playAudio = true, bool instantTransition = false)
		{
			if (index < 0 || index > _toggles.Count - 1)
			{
				return false;
			}
			if (ignoreSameToggle && CurrentToggle == _toggles[index])
			{
				return false;
			}
			CurrentToggle = _toggles[index];
			for (int i = 0; i < _toggles.Count; i++)
			{
				_toggles[i].SwitchInternal(i == index, notifyEvent, playAudio, instantTransition);
			}
			if (!CurrentToggle.interactable)
			{
				SelectAnyNeighbourToggle(checkActive: true, _wrapAroundWhenSelectNeighbour);
			}
			OnSwitchToToggleEvent?.Invoke(CurrentToggle);
			return true;
		}

		public virtual bool SelectAnyNeighbourToggle(bool checkActive, bool allowWrap)
		{
			LToggle lToggle = GetNextToggle(checkActive, allowWrap);
			if (lToggle == null)
			{
				lToggle = GetPreviousToggle(checkActive, allowWrap);
			}
			if (lToggle != null)
			{
				EventSystem.current.SetSelectedGameObject(lToggle.gameObject);
				return true;
			}
			return false;
		}

		public virtual bool SwitchToAnyNeighbourToggle(bool checkActive, bool allowWrap)
		{
			if (SwitchToNextToggle(checkActive, allowWrap))
			{
				return true;
			}
			if (SwitchToPreviousToggle(checkActive, allowWrap))
			{
				return true;
			}
			return false;
		}

		public virtual bool SwitchToNextToggle(bool checkActive, bool allowWrap)
		{
			LToggle nextToggle = GetNextToggle(checkActive, allowWrap);
			if (nextToggle != null)
			{
				return SwitchToToggle(nextToggle);
			}
			return false;
		}

		public virtual bool SwitchToPreviousToggle(bool checkActive, bool allowWrap)
		{
			LToggle previousToggle = GetPreviousToggle(checkActive, allowWrap);
			if (previousToggle != null)
			{
				return SwitchToToggle(previousToggle);
			}
			return false;
		}

		public LToggle GetNextToggle(bool checkActive, bool allowWrap)
		{
			return GetNeighbourToggle(1, checkActive, allowWrap);
		}

		public LToggle GetPreviousToggle(bool checkActive, bool allowWrap)
		{
			return GetNeighbourToggle(-1, checkActive, allowWrap);
		}

		public LToggle GetNeighbourToggle(int direction, bool checkActive, bool allowWrap)
		{
			if (_toggles.Count == 0)
			{
				return null;
			}
			int num = _toggles.IndexOf(CurrentToggle);
			for (int i = 0; i < _toggles.Count; i++)
			{
				num += direction;
				if (!allowWrap)
				{
					if (num < 0 || num >= _toggles.Count)
					{
						return null;
					}
				}
				else
				{
					num = (num + _toggles.Count) % _toggles.Count;
				}
				LToggle lToggle = _toggles[num];
				if (!checkActive || lToggle.gameObject.activeSelf)
				{
					return lToggle;
				}
			}
			return null;
		}
	}
}
