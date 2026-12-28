using System;
using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class UnityUIToggleTemplate : UnityUIContentTemplate
	{
		[Tooltip("Toggle UI element.")]
		[SerializeField]
		private Toggle m_toggle;

		protected object m_data;

		public Toggle toggle
		{
			get
			{
				return m_toggle;
			}
			set
			{
				m_toggle = value;
			}
		}

		public event ToggleChangedDelegate onToggleChanged = delegate
		{
		};

		public virtual void Awake()
		{
			if (toggle == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: UI Toggle is unassigned.", this);
			}
		}

		public virtual void Assign(bool isVisible, bool isOn, object data, ToggleChangedDelegate toggleDelegate)
		{
			m_data = data;
			if (toggle != null)
			{
				if (isVisible)
				{
					toggle.isOn = isOn;
					toggle.onValueChanged.AddListener(OnToggleChanged);
					onToggleChanged += toggleDelegate;
				}
				else
				{
					gameObject.SetActive(value: false);
				}
			}
		}

		protected virtual void OnToggleChanged(bool value)
		{
			if (QuestMachine.allowExceptions)
			{
				onToggleChanged(value, m_data);
				return;
			}
			try
			{
				onToggleChanged(value, m_data);
			}
			catch (Exception exception)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogException(exception);
				}
			}
		}
	}
}
