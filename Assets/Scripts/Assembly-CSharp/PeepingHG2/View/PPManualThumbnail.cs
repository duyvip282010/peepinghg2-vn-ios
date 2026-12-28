using LuXuan.UI;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace PeepingHG2.View
{
	[RequireComponent(typeof(LToggle))]
	public class PPManualThumbnail : MonoBehaviour
	{
		[SerializeField]
		private LocalizeStringEvent _captionLoc;

		[SerializeField]
		private LToggle _toggle;

		[Tooltip("紅點：條目已解鎖但尚未看完最後一頁時顯示")]
		[SerializeField]
		private GameObject _badgeIcon;

		private string _id;

		private IPPManualThumbnailDelegate _delegate;

		public string Id => _id;

		public LToggle Toggle => _toggle;

		public void Init(PPManualEntryMeta entry, IPPManualThumbnailDelegate d)
		{
			_id = entry.Id;
			_delegate = d;
			if (_captionLoc != null)
			{
				_captionLoc.StringReference = PPExtension.GetUILocalizedString(entry.CaptionKey);
				_captionLoc.RefreshString();
			}
			if (_toggle != null)
			{
				_toggle.SetOnSwitchAction(HandleOnSwitch);
			}
		}

		public void SetBadge(bool hasUnread)
		{
			if (_badgeIcon != null)
			{
				_badgeIcon.SetActive(hasUnread);
			}
		}

		private void HandleOnSwitch(bool isOn)
		{
			if (isOn)
			{
				_delegate?.OnManualThumbnailClicked(_id);
			}
		}
	}
}
