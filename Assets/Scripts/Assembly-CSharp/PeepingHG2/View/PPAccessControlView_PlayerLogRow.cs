using Common.Utilities;
using PeepingHG2.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.View
{
	public class PPAccessControlView_PlayerLogRow : MonoBehaviour
	{
		[Header("顯示內容")]
		[SerializeField]
		private string m_ItemNo = "0005";

		[Tooltip("員工編號（留空＝沿用 prefab 文字）")]
		[SerializeField]
		private string m_EmployeeId;

		[Tooltip("日期時間，照其他列的格式，例如 17:41:05（留空＝沿用 prefab 文字）")]
		[SerializeField]
		private string m_DateTime;

		[Tooltip("卡片ID文字。entry 內自己寫好 <link=\"關鍵字id\">卡號</link>，文字元件上掛了 KeywordCollector_Clickable 就能蒐集")]
		[SerializeField]
		private LocalizedString m_CardIdText;

		[Header("文字欄位（三種底色各一份）")]
		[SerializeField]
		private TMP_Text[] m_ItemNoTexts;

		[SerializeField]
		private TMP_Text[] m_NameTexts;

		[SerializeField]
		private TMP_Text[] m_EmployeeIdTexts;

		[SerializeField]
		private TMP_Text[] m_DateTimeTexts;

		[SerializeField]
		private TMP_Text[] m_CardIdTexts;

		private bool m_IsCardIdSubscribed;

		private bool m_HasSetup;

		public void Setup()
		{
			SetTextsIfNotEmpty(m_ItemNoTexts, m_ItemNo);
			SetTextsIfNotEmpty(m_EmployeeIdTexts, m_EmployeeId);
			SetTextsIfNotEmpty(m_DateTimeTexts, m_DateTime);
			Singleton<PPCoreApplication>.Instance.DialogueTextFormatter.TryGetArgument("ProtagonistName", out var value);
			SetTexts(m_NameTexts, value);
			SubscribeCardId();
		}

		private void OnEnable()
		{
			if (m_HasSetup)
			{
				SubscribeCardId();
			}
		}

		private void OnDisable()
		{
			UnsubscribeCardId();
		}

		private void SubscribeCardId()
		{
			m_HasSetup = true;
			if (!m_IsCardIdSubscribed && m_CardIdText != null && !m_CardIdText.IsEmpty)
			{
				m_CardIdText.Arguments = new object[1] { Singleton<PPCoreApplication>.Instance.DialogueTextFormatter.ArgumentDic };
				m_CardIdText.StringChanged += HandleOnCardIdTextChanged;
				m_IsCardIdSubscribed = true;
			}
		}

		private void UnsubscribeCardId()
		{
			if (m_IsCardIdSubscribed)
			{
				m_CardIdText.StringChanged -= HandleOnCardIdTextChanged;
				m_IsCardIdSubscribed = false;
			}
		}

		private void HandleOnCardIdTextChanged(string value)
		{
			SetTexts(m_CardIdTexts, value);
		}

		private static void SetTextsIfNotEmpty(TMP_Text[] texts, string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				SetTexts(texts, value);
			}
		}

		private static void SetTexts(TMP_Text[] texts, string value)
		{
			if (texts == null)
			{
				return;
			}
			foreach (TMP_Text tMP_Text in texts)
			{
				if (tMP_Text != null)
				{
					tMP_Text.text = value ?? string.Empty;
				}
			}
		}
	}
}
