using System;
using System.Collections.Generic;
using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPPageView_ElevatorHackPanel : MonoBehaviour
	{
		[Header("駭入裝置")]
		[SerializeField]
		[Tooltip("駭入裝置面板的根物件，持有電梯駭客裝置才顯示")]
		private GameObject m_HackDeviceRoot;

		[SerializeField]
		[Tooltip("四個目標角色（角色 id ＋ LToggle）")]
		private List<PPPageView_ElevatorHackTargetItem> m_TargetItems;

		[SerializeField]
		[Tooltip("目標角色的切換群組（同時只選一個）")]
		private LToggleGroup m_TargetGroup;

		[SerializeField]
		[Tooltip("開始駭入")]
		private LButton m_StartButton;

		[Header("量子糾纏裝置")]
		[SerializeField]
		[Tooltip("量子糾纏裝置面板的根物件，持有量子糾纏分身才顯示")]
		private GameObject m_QuantumDeviceRoot;

		[SerializeField]
		[Tooltip("量子模式 OFF／ON 開關。燈號與 OFF／ON 文字的外觀交給它的 LToggleTransition")]
		private LToggle m_QuantumToggle;

		[SerializeField]
		[Tooltip("量子模式開啟時才顯示的物件（例如駭入面板的變色外框）")]
		private List<GameObject> m_QuantumOnObjects;

		[SerializeField]
		[Tooltip("量子模式關閉時才顯示的物件（例如駭入面板的一般外框）")]
		private List<GameObject> m_QuantumOffObjects;

		private PPPageView_Elevator m_Owner;

		private PPPageView_ElevatorHackTargetItem m_SelectedItem;

		private bool m_IsQuantumMode;

		private bool m_IsLocked;

		private bool m_IsInitialized;

		public bool IsQuantumMode => m_IsQuantumMode;

		public string SelectedActorId
		{
			get
			{
				if (!(m_SelectedItem != null))
				{
					return null;
				}
				return m_SelectedItem.ActorId;
			}
		}

		public void Init(PPPageView_Elevator owner)
		{
			m_Owner = owner;
			m_SelectedItem = null;
			m_IsQuantumMode = false;
			m_IsLocked = false;
			if (m_TargetItems != null)
			{
				foreach (PPPageView_ElevatorHackTargetItem targetItem in m_TargetItems)
				{
					if (!(targetItem == null) && !(targetItem.Toggle == null))
					{
						LToggle toggle = targetItem.Toggle;
						toggle.OnSwitch = (Action<bool>)Delegate.Remove(toggle.OnSwitch, new Action<bool>(HandleTargetSwitched));
						LToggle toggle2 = targetItem.Toggle;
						toggle2.OnSwitch = (Action<bool>)Delegate.Combine(toggle2.OnSwitch, new Action<bool>(HandleTargetSwitched));
						if (targetItem.Toggle.ToggleGroup == null)
						{
							targetItem.Toggle.Switch(isOn: false, notifyEvent: false, playAudio: false, instantTransition: true);
						}
						if (m_TargetGroup != null && !m_TargetGroup.ContainToggle(targetItem.Toggle))
						{
							m_TargetGroup.AddToggle(targetItem.Toggle);
						}
					}
				}
			}
			if (m_TargetGroup != null)
			{
				m_TargetGroup.ClearCurrentToggle();
			}
			if (m_StartButton != null)
			{
				m_StartButton.OnClick -= HandleStartClick;
				m_StartButton.OnClick += HandleStartClick;
			}
			if (m_QuantumToggle != null)
			{
				LToggle quantumToggle = m_QuantumToggle;
				quantumToggle.OnSwitch = (Action<bool>)Delegate.Remove(quantumToggle.OnSwitch, new Action<bool>(HandleQuantumSwitched));
				LToggle quantumToggle2 = m_QuantumToggle;
				quantumToggle2.OnSwitch = (Action<bool>)Delegate.Combine(quantumToggle2.OnSwitch, new Action<bool>(HandleQuantumSwitched));
				m_QuantumToggle.Switch(isOn: false, notifyEvent: false, playAudio: false, instantTransition: true);
			}
			m_IsInitialized = true;
			RefreshDeviceVisibility();
			RefreshQuantumObjects();
			RefreshStartButton();
		}

		private void OnDestroy()
		{
			if (m_TargetItems != null)
			{
				foreach (PPPageView_ElevatorHackTargetItem targetItem in m_TargetItems)
				{
					if (!(targetItem == null) && !(targetItem.Toggle == null))
					{
						LToggle toggle = targetItem.Toggle;
						toggle.OnSwitch = (Action<bool>)Delegate.Remove(toggle.OnSwitch, new Action<bool>(HandleTargetSwitched));
					}
				}
			}
			if (m_StartButton != null)
			{
				m_StartButton.OnClick -= HandleStartClick;
			}
			if (m_QuantumToggle != null)
			{
				LToggle quantumToggle = m_QuantumToggle;
				quantumToggle.OnSwitch = (Action<bool>)Delegate.Remove(quantumToggle.OnSwitch, new Action<bool>(HandleQuantumSwitched));
			}
		}

		private void Update()
		{
			if (m_IsInitialized)
			{
				RefreshStartButton();
			}
		}

		private void RefreshDeviceVisibility()
		{
			PPGameManager pPGameManager = ((Singleton<PPMainApplication>.Instance != null) ? Singleton<PPMainApplication>.Instance.GameManager : null);
			bool flag = pPGameManager?.HasItemInBag("item_elevator_hacking_device") ?? false;
			bool flag2 = pPGameManager?.HasItemInBag("item_player_clone") ?? false;
			if (m_HackDeviceRoot != null)
			{
				m_HackDeviceRoot.SetActive(flag);
			}
			if (m_QuantumDeviceRoot != null)
			{
				m_QuantumDeviceRoot.SetActive(flag & flag2);
			}
		}

		private void RefreshQuantumObjects()
		{
			if (m_QuantumOnObjects != null)
			{
				foreach (GameObject quantumOnObject in m_QuantumOnObjects)
				{
					if (quantumOnObject != null)
					{
						quantumOnObject.SetActive(m_IsQuantumMode);
					}
				}
			}
			if (m_QuantumOffObjects == null)
			{
				return;
			}
			foreach (GameObject quantumOffObject in m_QuantumOffObjects)
			{
				if (quantumOffObject != null)
				{
					quantumOffObject.SetActive(!m_IsQuantumMode);
				}
			}
		}

		private bool CanStart()
		{
			if (m_IsLocked || m_SelectedItem == null)
			{
				return false;
			}
			if (m_Owner != null)
			{
				return m_Owner.CanHackNow();
			}
			return false;
		}

		private void RefreshStartButton()
		{
			if (!(m_StartButton == null))
			{
				bool flag = CanStart();
				if (m_StartButton.interactable != flag)
				{
					m_StartButton.interactable = flag;
				}
			}
		}

		public void SetLocked(bool isLocked)
		{
			m_IsLocked = isLocked;
			if (m_TargetItems != null)
			{
				foreach (PPPageView_ElevatorHackTargetItem targetItem in m_TargetItems)
				{
					if (!(targetItem == null) && !(targetItem.Toggle == null))
					{
						targetItem.Toggle.interactable = !isLocked;
					}
				}
			}
			if (m_QuantumToggle != null)
			{
				m_QuantumToggle.interactable = !isLocked;
			}
			RefreshStartButton();
		}

		private void HandleTargetSwitched(bool isOn)
		{
			if (!isOn)
			{
				RefreshStartButton();
				return;
			}
			m_SelectedItem = null;
			LToggle lToggle = ((m_TargetGroup != null) ? m_TargetGroup.CurrentToggle : null);
			if (lToggle != null && m_TargetItems != null)
			{
				foreach (PPPageView_ElevatorHackTargetItem targetItem in m_TargetItems)
				{
					if (targetItem != null && targetItem.Toggle == lToggle)
					{
						m_SelectedItem = targetItem;
						break;
					}
				}
			}
			RefreshStartButton();
		}

		private void HandleQuantumSwitched(bool isOn)
		{
			m_IsQuantumMode = isOn;
			RefreshQuantumObjects();
		}

		private void HandleStartClick()
		{
			if (CanStart())
			{
				string storyId = m_SelectedItem.GetStoryId(m_IsQuantumMode);
				if (string.IsNullOrEmpty(storyId))
				{
					PPLog.Warning("[Elevator] 電梯駭入目標 " + m_SelectedItem.ActorId + " 沒有填 H 樹名稱（" + m_SelectedItem.name + "），請在 elevator-page-view.prefab 上填");
				}
				else
				{
					m_Owner.StartHack(storyId);
				}
			}
		}
	}
}
