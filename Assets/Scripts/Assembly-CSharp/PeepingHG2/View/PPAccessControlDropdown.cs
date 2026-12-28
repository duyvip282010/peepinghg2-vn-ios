using System;
using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;

namespace PeepingHG2.View
{
	public class PPAccessControlDropdown : TMP_Dropdown
	{
		[Header("Localized Options")]
		[SerializeField]
		private LocalizedString m_GrantedLabel;

		[SerializeField]
		private LocalizedString m_DeniedLabel;

		private readonly List<DropdownItem> m_VisibleItems = new List<DropdownItem>();

		private bool m_IsListeningForLabels;

		public Func<bool> BeforeShow;

		protected override void OnEnable()
		{
			base.OnEnable();
			if (Application.IsPlaying(gameObject))
			{
				m_IsListeningForLabels = true;
				if (m_GrantedLabel != null && !m_GrantedLabel.IsEmpty)
				{
					m_GrantedLabel.StringChanged += OnGrantedLabelChanged;
				}
				if (m_DeniedLabel != null && !m_DeniedLabel.IsEmpty)
				{
					m_DeniedLabel.StringChanged += OnDeniedLabelChanged;
				}
			}
		}

		protected override void OnDisable()
		{
			if (m_IsListeningForLabels)
			{
				m_IsListeningForLabels = false;
				if (m_GrantedLabel != null)
				{
					m_GrantedLabel.StringChanged -= OnGrantedLabelChanged;
				}
				if (m_DeniedLabel != null)
				{
					m_DeniedLabel.StringChanged -= OnDeniedLabelChanged;
				}
			}
			base.OnDisable();
		}

		protected override DropdownItem CreateItem(DropdownItem itemTemplate)
		{
			DropdownItem dropdownItem = base.CreateItem(itemTemplate);
			m_VisibleItems.Add(dropdownItem);
			return dropdownItem;
		}

		protected override void DestroyDropdownList(GameObject dropdownList)
		{
			m_VisibleItems.Clear();
			base.DestroyDropdownList(dropdownList);
		}

		private void OnGrantedLabelChanged(string label)
		{
			UpdateOptionLabel(0, label);
		}

		private void OnDeniedLabelChanged(string label)
		{
			UpdateOptionLabel(1, label);
		}

		private void UpdateOptionLabel(int index, string label)
		{
			if (index < options.Count)
			{
				options[index].text = label;
				RefreshShownValue();
				int num = (MultiSelect ? (index + 2) : index);
				if (num < m_VisibleItems.Count && m_VisibleItems[num].text != null)
				{
					m_VisibleItems[num].text.text = label;
				}
			}
		}

		public override void OnPointerClick(PointerEventData eventData)
		{
			if (!ShouldBlockShow())
			{
				base.OnPointerClick(eventData);
			}
		}

		public override void OnSubmit(BaseEventData eventData)
		{
			if (!ShouldBlockShow())
			{
				base.OnSubmit(eventData);
			}
		}

		private bool ShouldBlockShow()
		{
			if (!IsActive() || !IsInteractable() || IsExpanded)
			{
				return false;
			}
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance != null && instance.IsDialogueRunning)
			{
				return true;
			}
			if (BeforeShow != null)
			{
				return BeforeShow();
			}
			return false;
		}
	}
}
