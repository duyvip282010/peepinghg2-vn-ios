using System;
using System.Collections.Generic;
using LuXuan.ObjectPool.Unity;
using UnityEngine;

namespace LuXuan.UI
{
	public class LScrollSnapToggleGroup : LToggleGroup
	{
		[Header("Scroll Snap")]
		[SerializeField]
		private LScrollSnap _scrollSnap;

		[Tooltip("使用切換 Toggle 來切換 ScrollSnap 的 Panel。")]
		[SerializeField]
		private bool _useToggleNavigation = true;

		[Tooltip("Toggle 的物件池，節省效能用。")]
		[SerializeField]
		private SimpleGameObjectPoolMono _togglePool;

		[Tooltip("當 Toggle 從物件池中被拿出來使用時，要放在哪個 parent 下。原本的 ObjectPool 的 PoolParent 可以設置成存放沒在使用（閒置）的 Toggle")]
		[SerializeField]
		private Transform _toggleActivedParent;

		public bool UseToggleNavigation
		{
			get
			{
				return _useToggleNavigation;
			}
			set
			{
				_useToggleNavigation = value;
			}
		}

		protected override void Awake()
		{
		}

		protected override void OnEnable()
		{
			LScrollSnap scrollSnap = _scrollSnap;
			scrollSnap.OnPanelNumberChanged = (Action<int>)Delegate.Combine(scrollSnap.OnPanelNumberChanged, new Action<int>(SyncTogglesWithPanels));
			LScrollSnap scrollSnap2 = _scrollSnap;
			scrollSnap2.OnPanelTargeted = (Action<ILScrollSnapPanel>)Delegate.Combine(scrollSnap2.OnPanelTargeted, new Action<ILScrollSnapPanel>(OnPanelTargeted));
			SyncTogglesWithPanels();
			SwitchToToggle((_scrollSnap.TargetPanelIndex != -1) ? _scrollSnap.TargetPanelIndex : 0, ignoreSameToggle: false, notifyEvent: false, playAudio: false, instantTransition: true);
		}

		protected override void OnDisable()
		{
			LScrollSnap scrollSnap = _scrollSnap;
			scrollSnap.OnPanelNumberChanged = (Action<int>)Delegate.Remove(scrollSnap.OnPanelNumberChanged, new Action<int>(SyncTogglesWithPanels));
			LScrollSnap scrollSnap2 = _scrollSnap;
			scrollSnap2.OnPanelTargeted = (Action<ILScrollSnapPanel>)Delegate.Remove(scrollSnap2.OnPanelTargeted, new Action<ILScrollSnapPanel>(OnPanelTargeted));
		}

		public void SyncTogglesWithPanels()
		{
			SyncTogglesWithPanels(_scrollSnap.NumberOfPanels);
		}

		public void SyncTogglesWithPanels(int panelCount)
		{
			if (ToggleCount < panelCount)
			{
				for (int i = ToggleCount; i < panelCount; i++)
				{
					LToggle component = _togglePool.Get(_toggleActivedParent, worldPositionStays: false).GetComponent<LToggle>();
					AddToggle(component);
				}
			}
			else if (ToggleCount > panelCount)
			{
				for (int num = ToggleCount - 1; num >= panelCount; num--)
				{
					LToggle toggle = GetToggle(num);
					RemoveToggle(toggle);
					_togglePool.Recycle(toggle.GetComponent<SimplePooledGameObjectMono>());
				}
			}
			List<LToggle> list = new List<LToggle>();
			for (int j = 0; j < panelCount; j++)
			{
				list.Add(GetToggle(j));
			}
			ClearToggles();
			AddToogleRange(list);
		}

		public override bool SwitchToToggle(int index, bool ignoreSameToggle, bool notifyEvent = true, bool playAudio = true, bool instantTransition = false)
		{
			if (base.SwitchToToggle(index, ignoreSameToggle, notifyEvent, playAudio, instantTransition))
			{
				if (_useToggleNavigation)
				{
					_scrollSnap.SnapPanel(index, instantTransition, notifyEvent);
				}
				return true;
			}
			return false;
		}

		private void OnPanelTargeted(ILScrollSnapPanel panel)
		{
			SwitchToToggle(_scrollSnap.GetPanelIndex(panel), ignoreSameToggle: true);
		}
	}
}
