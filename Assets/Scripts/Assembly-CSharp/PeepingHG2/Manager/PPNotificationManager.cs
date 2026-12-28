using System;
using Common.Utilities;
using LuXuan.NotificationTip;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using UnityEngine.Localization;

namespace PeepingHG2.Manager
{
	public class PPNotificationManager : PPMangerBase
	{
		private readonly INotificationTip _notificationTip;

		public static PPNotificationManager Create(INotificationTip notificationTip)
		{
			return new PPNotificationManager(notificationTip);
		}

		private PPNotificationManager(INotificationTip notificationTip)
		{
			_notificationTip = notificationTip;
			Singleton<PPMainApplication>.Instance.GameManager.OnItemAdded += HandleItemAdded;
			Singleton<PPMainApplication>.Instance.GameManager.OnItemRemoved += HandleItemRemoved;
			Singleton<PPMainApplication>.Instance.KeywordManager.OnShameValueChanged += HandleShameValueChanged;
		}

		private void HandleItemAdded(string itemId, int count)
		{
			AddItemToast("Toast_GetItem", itemId, count);
		}

		private void HandleItemRemoved(string itemId, int count)
		{
			AddItemToast("Toast_LostItem", itemId, count);
		}

		private void AddItemToast(string localizationKey, string itemId, int count)
		{
			PPItemModel itemModel = Singleton<PPMainApplication>.Instance.GameManager.GetItemModel(itemId);
			if (itemModel != null)
			{
				LocalizedString locString = PPExtension.GetUILocalizedString(localizationKey);
				string itemName = PPExtension.GetItemLocalizedText(itemId, itemModel.ItemName);
				_notificationTip.Add(NotificationTipTabStyle.Normal, localizationKey + ":" + itemId, (int total) => locString.GetLocalizedString(total, itemName), count);
				PlayToastSfx();
			}
		}

		public void AddGoldToast(int delta)
		{
			if (delta != 0)
			{
				bool flag = delta > 0;
				string text = (flag ? "Toast_GetGold" : "Toast_LostGold");
				string fallbackFormat = (flag ? "獲得 <color=#8FFCFB>{0} 金幣</color>" : "失去 <color=#8FFCFB>{0} 金幣</color>");
				LocalizedString locString = PPExtension.GetUILocalizedString(text);
				_notificationTip.Add(NotificationTipTabStyle.Normal, text, (int total) =>
				{
					string localizedString = locString.GetLocalizedString(total);
					return (!PPExtension.IsMissingLocalizedText(localizedString)) ? localizedString : string.Format(fallbackFormat, total);
				}, Math.Abs(delta), int.MaxValue);
				PlayToastSfx();
			}
		}

		private void PlayToastSfx()
		{
			PPGameDesignConfig pPGameDesignConfig = ((Singleton<PPSceneFinder>.Instance != null) ? Singleton<PPSceneFinder>.Instance.DesignConfig : null);
			if (!(pPGameDesignConfig == null) && !pPGameDesignConfig.ToastSfx.IsNull)
			{
				Singleton<PPMainApplication>.Instance.AudioManager?.PlayOneShot(pPGameDesignConfig.ToastSfx);
			}
		}

		public void AddGalleryUnlockedToast()
		{
			LocalizedString uILocalizedString = PPExtension.GetUILocalizedString("Gallery_Toast");
			string message = uILocalizedString.GetLocalizedString();
			_notificationTip.Add(NotificationTipTabStyle.Normal, "Gallery_Toast", (int _) => message);
			PlayToastSfx();
		}

		public void AddSkillNotEnoughGoldToast()
		{
			string skillLocalizedText = PPExtension.GetSkillLocalizedText("skill_not_enough_gold", "金錢不足");
			_notificationTip.Add(NotificationTipTabStyle.Normal, skillLocalizedText);
			PlayToastSfx();
		}

		private void HandleShameValueChanged(int value)
		{
			string localizedString = PPExtension.GetUILocalizedString("rin_ShameValue_Update").GetLocalizedString(value);
			_notificationTip.Add(NotificationTipTabStyle.Normal, localizedString);
			PlayToastSfx();
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			base.Reload(data, finish);
		}
	}
}
