using System.Threading;
using Cysharp.Threading.Tasks;
using LuXuan.Localization;
using LuXuan.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LuXuan.NotificationTip
{
	public abstract class NotificationTipTabModel : MonoBehaviour
	{
		[Tooltip("此模組的風格。")]
		[SerializeField]
		private NotificationTipTabStyle _style;

		[Tooltip("此模組的根 GameObject。")]
		[SerializeField]
		private GameObject _rootGameObject;

		[Tooltip("要顯示訊息的 Text。")]
		[SerializeField]
		private LocalizedText_TextMeshProUGUI _messageText;

		[Tooltip("要顯示的訊息 Text 設定。")]
		[SerializeField]
		private string _messageTextSettingKey = "Content_Normal";

		[Tooltip("（選填）要顯示圖示的 Image。")]
		[SerializeField]
		private Image _iconImage;

		[Tooltip("（選填）要顯示堆疊數量的 Text。")]
		[SerializeField]
		private TMP_Text _stackNumberText;

		public NotificationTipTabStyle Style => _style;

		public void Initialize()
		{
			_messageText.InitializeOriginalTextProperties();
		}

		public void Activate(bool ative)
		{
			if (_rootGameObject.activeSelf != ative)
			{
				_rootGameObject.SetActive(ative);
			}
		}

		public virtual void ResetContent()
		{
			ResetMessageText();
			ResetIcon();
			ResetStackNumber();
		}

		public void SetMessageText(ILocalizationService localizationService, LocalizedTextProperty localizedTextProperty)
		{
			localizedTextProperty.TextSetting = localizationService.GetLocalizedTextSetting(_messageTextSettingKey);
			_messageText.SetTextProperties(localizedTextProperty);
		}

		public void ResetMessageText()
		{
			_messageText.text = "";
		}

		public void SetIcon(Sprite icon)
		{
			if (_iconImage != null)
			{
				if (icon != null)
				{
					_iconImage.gameObject.SetActive(value: true);
					_iconImage.sprite = icon;
				}
				else
				{
					_iconImage.gameObject.SetActive(value: false);
				}
			}
		}

		public void ResetIcon()
		{
			if (_iconImage != null)
			{
				_iconImage.sprite = null;
				_iconImage.gameObject.SetActive(value: false);
			}
		}

		public void SetStackNumber(int stackNumber)
		{
			if (_stackNumberText != null)
			{
				if (stackNumber > 1)
				{
					_stackNumberText.text = stackNumber.ToString();
				}
				else
				{
					_stackNumberText.text = "";
				}
			}
		}

		public void ResetStackNumber()
		{
			if (_stackNumberText != null)
			{
				_stackNumberText.text = "";
			}
		}

		public abstract UniTask ShowTransitionAsync(CancellationToken cancellationToken = default(CancellationToken));

		public abstract UniTask HideTransitionAsync();
	}
}
