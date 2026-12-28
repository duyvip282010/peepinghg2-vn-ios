using System.Linq;
using System.Text.RegularExpressions;
using Common.Utilities;
using FMODUnity;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPAccessControlView_Login : MonoBehaviour
	{
		[SerializeField]
		private PPKeywordId m_AccountKey;

		[SerializeField]
		private TextMeshProUGUI m_AccountText;

		private string m_CurrAccountKey;

		[SerializeField]
		private PPKeywordId m_PasswordKey;

		[SerializeField]
		private TextMeshProUGUI m_PasswordText;

		private string m_CurrPasswordKey;

		[Header("Incorrect Feedback")]
		[SerializeField]
		private TextMeshProUGUI incorrectPasswordText;

		[SerializeField]
		private TextMeshProUGUI incorrectAccountText;

		[Header("SFX")]
		[Tooltip("從調查紀錄選好密碼、密碼欄填上星號時播放。留空不播。")]
		[SerializeField]
		private EventReference m_SfxRef_PasswordInput;

		[Tooltip("帳號或密碼錯誤、跳錯誤提示時播放（含選到不能當帳號的關鍵字）。留空不播。")]
		[SerializeField]
		private EventReference m_SfxRef_Invalid;

		[Tooltip("帳密正確、登入成功時播放。留空不播。")]
		[SerializeField]
		private EventReference m_SfxRef_LoginSuccess;

		private IPPAccessControlView_LoginDelegate m_Delegate;

		public void Init(IPPAccessControlView_LoginDelegate d)
		{
			m_Delegate = d;
			incorrectPasswordText.gameObject.SetActive(value: false);
			if (incorrectAccountText != null)
			{
				incorrectAccountText.gameObject.SetActive(value: false);
			}
			m_CurrAccountKey = "";
			m_AccountText.text = "";
			m_CurrPasswordKey = "";
			m_PasswordText.text = "";
		}

		public void HandleOnAccountClick()
		{
			PPMenu.Instance.ShowInvestigationMenu(HandleOnAccountSelected);
		}

		protected void HandleOnAccountSelected(string selectedAccount)
		{
			string keywordHighlightText = PPExtension.GetKeywordHighlightText(selectedAccount);
			string text = FilterAccountString(keywordHighlightText);
			if (string.IsNullOrEmpty(text))
			{
				PlayIncorrectAccountEffect();
				return;
			}
			m_CurrAccountKey = selectedAccount;
			m_AccountText.text = text;
		}

		private void PlayIncorrectAccountEffect()
		{
			m_CurrAccountKey = "";
			m_AccountText.text = "";
			if (incorrectAccountText != null)
			{
				incorrectAccountText.gameObject.SetActive(value: false);
				incorrectAccountText.gameObject.SetActive(value: true);
			}
			PlaySfx(m_SfxRef_Invalid);
		}

		private string FilterAccountString(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return string.Empty;
			}
			return new string((from c in Regex.Replace(input, "<.*?>", string.Empty).Trim()
				where (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || "+=-\"'".Contains(c)
				select c).ToArray());
		}

		public void HandleOnPasswordClick()
		{
			PPMenu.Instance.ShowInvestigationMenu(HandleOnKeywordSelected);
		}

		protected void HandleOnKeywordSelected(string selectedPW)
		{
			m_CurrPasswordKey = selectedPW;
			m_PasswordText.text = PPExtension.GetKeywordPasswordMask(selectedPW);
			PlaySfx(m_SfxRef_PasswordInput);
		}

		public void HandleOnLoginClick()
		{
			if (!(m_CurrAccountKey == m_AccountKey))
			{
				PlayIncorrectAccountEffect();
				return;
			}
			if (!(m_CurrPasswordKey == m_PasswordKey))
			{
				PlayIncorrectPasswordEffect();
				return;
			}
			PlaySfx(m_SfxRef_LoginSuccess);
			m_Delegate.OnLoginSuccess();
		}

		private static void PlaySfx(EventReference sfx)
		{
			Singleton<PPMainApplication>.Instance.AudioManager?.PlayOneShot(sfx);
		}

		private void PlayIncorrectPasswordEffect()
		{
			m_CurrAccountKey = "";
			m_AccountText.text = "";
			m_CurrPasswordKey = "";
			m_PasswordText.text = "";
			incorrectPasswordText.gameObject.SetActive(value: false);
			incorrectPasswordText.gameObject.SetActive(value: true);
			PlaySfx(m_SfxRef_Invalid);
		}

		public void HandleOnCancelClick()
		{
			m_Delegate.OnCancel();
		}
	}
}
