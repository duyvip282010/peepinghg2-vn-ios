using System;
using LuXuan.Localization;
using UnityEngine;

namespace LuXuan.NotificationTip
{
	public interface INotificationTipTab
	{
		NotificationTipParams CurrentParams { get; }

		bool IsShowed { get; }

		bool IsShowing { get; }

		bool IsHiding { get; }

		float ShowingTime { get; }

		event Action OnShowed;

		event Action OnHid;

		void Activate(bool active);

		void ResetContent();

		bool IsIdle();

		void Show(ILocalizationService localizationService, NotificationTipParams tParams, float showDuration);

		void Hide();

		void SetDuration(float duration);

		void ResetDuration();

		bool IsStackable();

		void AddStack(int stackNumbers);

		void ResetStack();

		void Move(Vector3 pos, float duration, bool snapping);
	}
}
