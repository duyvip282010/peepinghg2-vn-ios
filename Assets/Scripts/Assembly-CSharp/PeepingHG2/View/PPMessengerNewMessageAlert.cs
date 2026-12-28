using System.Collections.Generic;
using Common.Utilities;
using FMODUnity;
using PeepingHG2.Manager;
using PeepingHG2.Messenger;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMessengerNewMessageAlert : MonoBehaviour
	{
		[Tooltip("要播放的醒目動畫。留空會自動抓這個物件上的 Animator。")]
		[SerializeField]
		private Animator m_Animator;

		[Tooltip("動畫的 Trigger 名稱，要跟 Animator Controller 裡的一致。")]
		[SerializeField]
		private string m_Trigger = "NewMessage";

		[Tooltip("來訊音效。留空的話就不由程式播，可以改成在動畫上用 AnimationEvent 播。")]
		[SerializeField]
		private EventReference m_SfxRef_NewMessage;

		[Tooltip("打開電腦時若已經有未讀，是否立刻提示一次。")]
		[SerializeField]
		private bool m_AlertWhenOpenedWithUnread = true;

		[Tooltip("（選填）未讀紅點。指定後由這個元件負責開關。\n主角電腦與教學電腦的紅點都是指到 icon 底下的 new-msg-mark，由這裡開關。")]
		[SerializeField]
		private GameObject m_UnreadMark;

		private readonly HashSet<PPChatModel> m_AlertedChats = new HashSet<PPChatModel>();

		private PPMessengerManager m_MessengerManager;

		private void OnEnable()
		{
			if (m_Animator == null)
			{
				m_Animator = GetComponent<Animator>();
			}
			m_MessengerManager = ((Singleton<PPMainApplication>.Instance != null) ? Singleton<PPMainApplication>.Instance.MessengerManager : null);
			if (m_MessengerManager != null)
			{
				m_MessengerManager.OnNewMessagesDetected += HandleUnreadStateChanged;
				m_MessengerManager.OnReadStatusUpdated += HandleUnreadStateChanged;
				m_MessengerManager.OnUnreadStatusChanged += UpdateUnreadMark;
				m_AlertedChats.Clear();
				bool flag = CollectNewUnreadChats(null);
				UpdateUnreadMark();
				if (m_AlertWhenOpenedWithUnread & flag)
				{
					PlayAlert();
				}
			}
		}

		private void OnDisable()
		{
			if (m_MessengerManager != null)
			{
				m_MessengerManager.OnNewMessagesDetected -= HandleUnreadStateChanged;
				m_MessengerManager.OnReadStatusUpdated -= HandleUnreadStateChanged;
				m_MessengerManager.OnUnreadStatusChanged -= UpdateUnreadMark;
				m_MessengerManager = null;
			}
		}

		private void HandleUnreadStateChanged()
		{
			if (m_MessengerManager != null && CollectNewUnreadChats(m_MessengerManager.CurrentChat))
			{
				PlayAlert();
			}
		}

		private void UpdateUnreadMark()
		{
			if (!(m_UnreadMark == null) && m_MessengerManager != null)
			{
				m_UnreadMark.SetActive(m_MessengerManager.HasUnreadMessages);
			}
		}

		private bool CollectNewUnreadChats(PPChatModel excludeChat)
		{
			Dictionary<string, PPChatModel> dictionary = m_MessengerManager.MessengerModel?.ChatModels;
			if (dictionary == null)
			{
				return false;
			}
			bool result = false;
			foreach (PPChatModel value in dictionary.Values)
			{
				if (value == null || !value.Members.Contains("Protagonist") || !m_MessengerManager.HasDisplayableMessages(value))
				{
					continue;
				}
				if (!value.HasUnreadMsg)
				{
					m_AlertedChats.Remove(value);
				}
				else if (!m_AlertedChats.Contains(value))
				{
					m_AlertedChats.Add(value);
					if (value != excludeChat)
					{
						result = true;
					}
				}
			}
			return result;
		}

		private void PlayAlert()
		{
			if (m_Animator != null && !string.IsNullOrEmpty(m_Trigger))
			{
				m_Animator.SetTrigger(m_Trigger);
			}
			if (!m_SfxRef_NewMessage.IsNull)
			{
				((Singleton<PPMainApplication>.Instance != null) ? Singleton<PPMainApplication>.Instance.AudioManager : null)?.PlayOneShot(m_SfxRef_NewMessage);
			}
		}
	}
}
