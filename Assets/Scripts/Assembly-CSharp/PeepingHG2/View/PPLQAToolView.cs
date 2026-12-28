using System;
using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPLQAToolView : MonoBehaviour
	{
		[Serializable]
		public class SniffEntry
		{
			[Tooltip("角色 id（PPUnderwearModel.ActorId_*）")]
			public string ActorId;

			public LButton Button;
		}

		[Header("金幣")]
		[SerializeField]
		private LButton m_AddGoldButton;

		[SerializeField]
		private LButton m_AddGoldLargeButton;

		[SerializeField]
		[Tooltip("小顆金幣鈕按一次加多少")]
		private int m_GoldStep = 1000;

		[SerializeField]
		[Tooltip("大顆金幣鈕按一次加多少")]
		private int m_GoldLargeStep = 10000;

		[Header("嗅診")]
		[SerializeField]
		[Tooltip("每顆按鈕對應一個角色；對話進行中全部反灰")]
		private SniffEntry[] m_SniffEntries;

		[Header("其他")]
		[SerializeField]
		private TextMeshProUGUI m_MessageText;

		[SerializeField]
		[Tooltip("訊息顯示幾秒後開始淡出（unscaled）")]
		private float m_MessageHoldSeconds = 2f;

		[SerializeField]
		[Tooltip("訊息淡出花幾秒")]
		private float m_MessageFadeSeconds = 0.5f;

		private bool m_IsInitialized;

		private float m_MessageShownAt = float.NegativeInfinity;

		private static PPMainApplication App => Singleton<PPMainApplication>.Instance;

		public bool IsShowing => gameObject.activeSelf;

		public void Init()
		{
			if (!m_IsInitialized)
			{
				m_IsInitialized = true;
				if (m_AddGoldButton != null)
				{
					m_AddGoldButton.OnClick += () =>
					{
						AddGold(m_GoldStep);
					};
				}
				if (m_AddGoldLargeButton != null)
				{
					m_AddGoldLargeButton.OnClick += () =>
					{
						AddGold(m_GoldLargeStep);
					};
				}
				if (m_SniffEntries != null)
				{
					SniffEntry[] sniffEntries = m_SniffEntries;
					foreach (SniffEntry sniffEntry in sniffEntries)
					{
						if (sniffEntry != null && !(sniffEntry.Button == null))
						{
							string actorId = sniffEntry.ActorId;
							sniffEntry.Button.OnClick += () =>
							{
								Sniff(actorId);
							};
						}
					}
				}
			}
			SetMessage(string.Empty);
			gameObject.SetActive(value: false);
		}

		public void Toggle()
		{
			if (IsShowing)
			{
				Hide();
			}
			else
			{
				Show();
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
			RefreshSniffButtons();
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		private void Update()
		{
			RefreshSniffButtons();
			UpdateMessageFade();
		}

		private void AddGold(int amount)
		{
			PPMainApplication app = App;
			if (!(app == null) && app.GameManager != null)
			{
				app.GameManager.UpdateGold(amount);
				SetMessage($"金錢 +{amount}");
			}
		}

		private bool CanSniff()
		{
			PPMainApplication app = App;
			if (app != null && app.GameManager != null && !app.IsDialogueRunning)
			{
				return PPMenu.Instance != null;
			}
			return false;
		}

		private void RefreshSniffButtons()
		{
			if (m_SniffEntries == null)
			{
				return;
			}
			bool flag = CanSniff();
			SniffEntry[] sniffEntries = m_SniffEntries;
			foreach (SniffEntry sniffEntry in sniffEntries)
			{
				if (sniffEntry != null && sniffEntry.Button != null && sniffEntry.Button.interactable != flag)
				{
					sniffEntry.Button.interactable = flag;
				}
			}
		}

		private void Sniff(string actorId)
		{
			if (!CanSniff())
			{
				SetMessage("對話中不能嗅診");
				return;
			}
			bool flag = !string.IsNullOrEmpty(App.StoryManager.GetHintStoryId(actorId));
			string text = PPMenu.Instance.SniffRandomUnderwear(actorId);
			if (string.IsNullOrEmpty(text))
			{
				SetMessage("失敗，看 Log");
			}
			else
			{
				SetMessage(flag ? text.Replace("item_", "") : "提示已全部完成");
			}
		}

		private void SetMessage(string message)
		{
			if (!(m_MessageText == null))
			{
				m_MessageText.text = message;
				m_MessageText.alpha = 1f;
				m_MessageShownAt = (string.IsNullOrEmpty(message) ? float.NegativeInfinity : Time.unscaledTime);
			}
		}

		private void UpdateMessageFade()
		{
			if (m_MessageText == null || float.IsNegativeInfinity(m_MessageShownAt))
			{
				return;
			}
			float num = Time.unscaledTime - m_MessageShownAt - m_MessageHoldSeconds;
			if (!(num <= 0f))
			{
				float num2 = ((m_MessageFadeSeconds > 0f) ? Mathf.Clamp01(num / m_MessageFadeSeconds) : 1f);
				m_MessageText.alpha = 1f - num2;
				if (num2 >= 1f)
				{
					m_MessageText.text = string.Empty;
					m_MessageText.alpha = 1f;
					m_MessageShownAt = float.NegativeInfinity;
				}
			}
		}
	}
}
