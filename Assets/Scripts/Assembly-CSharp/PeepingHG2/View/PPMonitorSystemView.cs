using System;
using System.Collections.Generic;
using Common.Utilities;
using FMODUnity;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMonitorSystemView : CanvasOpenClose, IPPMonitorSelectionButtonDelegate, IPPMonitorGroupButtonDelegate
	{
		[SerializeField]
		private List<PPMonitorSelectionButton> m_Buttons;

		[SerializeField]
		private List<PPMonitorGroupButton> m_GroupButtons;

		[SerializeField]
		private CanvasGroup m_ButtonCanvasGroup;

		[SerializeField]
		private RectTransform m_SubButtonContainer;

		[SerializeField]
		private Animator m_SubButtonContainerAnimator;

		[Header("SFX")]
		[SerializeField]
		private EventReference m_SwitchMonitorSFX;

		private PPMonitorManager m_MonitorManager;

		private PPInteractableManager m_InteractableManager;

		public override GameObject FirstFocusWhenInteractable
		{
			get
			{
				if (m_MonitorManager != null && m_MonitorManager.CurrentActiveMonitor != null)
				{
					foreach (PPMonitorSelectionButton button in m_Buttons)
					{
						if (button != null && button.MonitorID == m_MonitorManager.CurrentActiveMonitor.ID && button.gameObject.activeInHierarchy)
						{
							return button.gameObject;
						}
					}
				}
				if (m_Buttons != null)
				{
					foreach (PPMonitorSelectionButton button2 in m_Buttons)
					{
						if (button2 != null && button2.gameObject.activeInHierarchy)
						{
							return button2.gameObject;
						}
					}
				}
				if (m_GroupButtons != null)
				{
					foreach (PPMonitorGroupButton groupButton in m_GroupButtons)
					{
						if (groupButton != null && groupButton.gameObject.activeInHierarchy)
						{
							return groupButton.gameObject;
						}
					}
				}
				return null;
			}
		}

		public override void Initialize(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
			if (!(Singleton<PPMainApplication>.Instance != null))
			{
				return;
			}
			m_MonitorManager = Singleton<PPMainApplication>.Instance.MonitorManager;
			m_InteractableManager = Singleton<PPMainApplication>.Instance.InteractableManager;
			if (m_Buttons != null)
			{
				foreach (PPMonitorSelectionButton button in m_Buttons)
				{
					if (!(button == null))
					{
						button.Init(this);
						bool monitorSetupState = m_MonitorManager.GetMonitorSetupState(button.MonitorID);
						button.UpdateButtonState(monitorSetupState);
					}
				}
			}
			if (m_GroupButtons != null)
			{
				foreach (PPMonitorGroupButton groupButton in m_GroupButtons)
				{
					if (groupButton == null)
					{
						continue;
					}
					groupButton.Init(this);
					groupButton.UpdateGroupState(m_MonitorManager);
					if (groupButton.ChildButtons == null)
					{
						continue;
					}
					foreach (PPMonitorSelectionButton childButton in groupButton.ChildButtons)
					{
						if (!(childButton == null))
						{
							childButton.Miniature.SetActive(value: false);
						}
					}
				}
			}
			m_MonitorManager.OnMonitorSetup += OnMonitorSetup;
			m_MonitorManager.RedDot.OnChanged += RefreshRedDots;
			RefreshRedDots();
			PPInteractableManager interactableManager = m_InteractableManager;
			interactableManager.OnDialogueStarted = (PPSimpleEvent)Delegate.Combine(interactableManager.OnDialogueStarted, new PPSimpleEvent(OnDialogueStarted));
			PPInteractableManager interactableManager2 = m_InteractableManager;
			interactableManager2.OnDialogueEnded = (PPSimpleEvent)Delegate.Combine(interactableManager2.OnDialogueEnded, new PPSimpleEvent(OnDialogueEnded));
			UpdateButtonsInteractable(m_InteractableManager.HasDialogueStarted);
		}

		protected override void OnDestroy()
		{
			if (m_MonitorManager != null)
			{
				m_MonitorManager.OnMonitorSetup -= OnMonitorSetup;
				m_MonitorManager.RedDot.OnChanged -= RefreshRedDots;
			}
			if (m_InteractableManager != null)
			{
				PPInteractableManager interactableManager = m_InteractableManager;
				interactableManager.OnDialogueStarted = (PPSimpleEvent)Delegate.Remove(interactableManager.OnDialogueStarted, new PPSimpleEvent(OnDialogueStarted));
				PPInteractableManager interactableManager2 = m_InteractableManager;
				interactableManager2.OnDialogueEnded = (PPSimpleEvent)Delegate.Remove(interactableManager2.OnDialogueEnded, new PPSimpleEvent(OnDialogueEnded));
			}
			base.OnDestroy();
		}

		public void UpdateView()
		{
			if (m_Buttons != null)
			{
				foreach (PPMonitorSelectionButton button in m_Buttons)
				{
					if (!(button == null))
					{
						bool monitorSetupState = m_MonitorManager.GetMonitorSetupState(button.MonitorID);
						button.UpdateButtonState(monitorSetupState);
					}
				}
			}
			if (m_GroupButtons != null)
			{
				foreach (PPMonitorGroupButton groupButton in m_GroupButtons)
				{
					if (!(groupButton == null))
					{
						groupButton.UpdateGroupState(m_MonitorManager);
					}
				}
			}
			m_MonitorManager.SetViewMode(MonitorViewMode.System);
			RefreshRedDots();
			if (m_MonitorManager.CurrentActiveMonitor != null)
			{
				HandleOnMonitorSelected(m_MonitorManager.CurrentActiveMonitor.ID);
			}
			else
			{
				string text = "";
				if (m_Buttons != null)
				{
					foreach (PPMonitorSelectionButton button2 in m_Buttons)
					{
						if (!(button2 == null) && m_MonitorManager.GetMonitorSetupState(button2.MonitorID))
						{
							text = button2.MonitorID;
							break;
						}
					}
				}
				if (string.IsNullOrEmpty(text) && m_Buttons != null && m_Buttons.Count > 0 && m_Buttons[0] != null)
				{
					text = m_Buttons[0].MonitorID;
				}
				if (!string.IsNullOrEmpty(text))
				{
					HandleOnMonitorSelected(text);
				}
			}
			foreach (GameObject fogOfWar in m_MonitorManager.FogOfWars)
			{
				fogOfWar.SetActive(value: true);
			}
			Singleton<PPMainApplication>.Instance.SetMonitorModeActive(isActive: true);
			Open();
		}

		void IPPMonitorSelectionButtonDelegate.OnPPMonitorSelectionButtonClicked(PPMonitorSelectionButton button)
		{
			if (button.IsStandalone && m_GroupButtons != null)
			{
				foreach (PPMonitorGroupButton groupButton in m_GroupButtons)
				{
					if (groupButton == null || groupButton.ChildButtons == null)
					{
						continue;
					}
					foreach (PPMonitorSelectionButton childButton in groupButton.ChildButtons)
					{
						if (childButton != null)
						{
							childButton.Miniature.SetActive(value: false);
						}
					}
				}
			}
			HandleOnMonitorSelected(button.MonitorID, playSfx: true);
		}

		void IPPMonitorGroupButtonDelegate.OnPPMonitorGroupButtonClicked(PPMonitorGroupButton groupButton)
		{
			if (m_GroupButtons != null)
			{
				m_SubButtonContainerAnimator.Play("Show", 0, 0f);
				foreach (PPMonitorGroupButton groupButton2 in m_GroupButtons)
				{
					if (groupButton2 == null || groupButton2.ChildButtons == null)
					{
						continue;
					}
					foreach (PPMonitorSelectionButton childButton in groupButton2.ChildButtons)
					{
						if (childButton != null)
						{
							childButton.Miniature.SetActive(value: false);
						}
					}
				}
			}
			PPMonitorSelectionButton pPMonitorSelectionButton = null;
			if (groupButton.ChildButtons != null)
			{
				foreach (PPMonitorSelectionButton childButton2 in groupButton.ChildButtons)
				{
					if (!(childButton2 == null))
					{
						childButton2.Miniature.SetActive(value: true);
						if (pPMonitorSelectionButton == null && m_MonitorManager.GetMonitorSetupState(childButton2.MonitorID))
						{
							pPMonitorSelectionButton = childButton2;
						}
					}
				}
			}
			if (pPMonitorSelectionButton != null)
			{
				HandleOnMonitorSelected(pPMonitorSelectionButton.MonitorID, playSfx: true);
			}
		}

		public override void OnCancel()
		{
			if (!m_InteractableManager.HasDialogueStarted)
			{
				m_MonitorManager.ExitMonitorMode();
				Close();
			}
		}

		private void HandleOnMonitorSelected(string monitorID, bool playSfx = false)
		{
			UpdateButtonsActiveState(monitorID);
			if (m_MonitorManager.SelectMonitor(monitorID) & playSfx)
			{
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(m_SwitchMonitorSFX);
			}
		}

		private void OnMonitorSetup()
		{
			if (m_Buttons != null)
			{
				foreach (PPMonitorSelectionButton button in m_Buttons)
				{
					if (!(button == null))
					{
						bool monitorSetupState = m_MonitorManager.GetMonitorSetupState(button.MonitorID);
						button.UpdateButtonState(monitorSetupState);
					}
				}
			}
			if (m_GroupButtons == null)
			{
				return;
			}
			foreach (PPMonitorGroupButton groupButton in m_GroupButtons)
			{
				if (!(groupButton == null))
				{
					groupButton.UpdateGroupState(m_MonitorManager);
				}
			}
		}

		private void RefreshRedDots()
		{
			if (m_MonitorManager == null)
			{
				return;
			}
			PPMonitorRedDot redDot = m_MonitorManager.RedDot;
			if (m_Buttons != null)
			{
				foreach (PPMonitorSelectionButton button in m_Buttons)
				{
					if (!(button == null))
					{
						button.SetRedDot(redDot.HasNew(button.MonitorID));
					}
				}
			}
			if (m_GroupButtons == null)
			{
				return;
			}
			foreach (PPMonitorGroupButton groupButton in m_GroupButtons)
			{
				if (groupButton == null)
				{
					continue;
				}
				groupButton.UpdateRedDot(redDot);
				if (groupButton.ChildButtons == null)
				{
					continue;
				}
				foreach (PPMonitorSelectionButton childButton in groupButton.ChildButtons)
				{
					if (!(childButton == null))
					{
						childButton.SetRedDot(redDot.HasNew(childButton.MonitorID));
					}
				}
			}
		}

		private void OnDialogueStarted()
		{
			UpdateButtonsInteractable(isDialogueStarted: true);
		}

		private void OnDialogueEnded()
		{
			UpdateButtonsInteractable(isDialogueStarted: false);
		}

		private void UpdateButtonsInteractable(bool isDialogueStarted)
		{
			m_ButtonCanvasGroup.interactable = !isDialogueStarted;
			m_ButtonCanvasGroup.blocksRaycasts = !isDialogueStarted;
			m_ButtonCanvasGroup.alpha = (isDialogueStarted ? 0.5f : 1f);
		}

		private void UpdateButtonsActiveState(string monitorID)
		{
			if (m_Buttons != null)
			{
				foreach (PPMonitorSelectionButton button in m_Buttons)
				{
					if (!(button == null))
					{
						bool buttonActiveState = button.MonitorID == monitorID;
						button.SetButtonActiveState(buttonActiveState);
					}
				}
			}
			if (m_GroupButtons == null)
			{
				return;
			}
			foreach (PPMonitorGroupButton groupButton in m_GroupButtons)
			{
				if (groupButton == null)
				{
					continue;
				}
				bool buttonActiveState2 = false;
				if (groupButton.ChildButtons != null)
				{
					foreach (PPMonitorSelectionButton childButton in groupButton.ChildButtons)
					{
						if (!(childButton == null))
						{
							bool flag = childButton.MonitorID == monitorID;
							childButton.SetButtonActiveState(flag);
							if (flag)
							{
								buttonActiveState2 = true;
							}
						}
					}
				}
				groupButton.SetButtonActiveState(buttonActiveState2);
			}
		}
	}
}
