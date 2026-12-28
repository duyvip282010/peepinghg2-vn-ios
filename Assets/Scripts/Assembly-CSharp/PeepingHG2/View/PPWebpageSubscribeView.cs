using Common.Utilities;
using DG.Tweening;
using LuXuan.UI;
using PeepingHG2.Manager;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPWebpageSubscribeView : MonoBehaviour
	{
		[Tooltip("存檔用的唯一 Id，每個網頁自訂一個，上線後不要改（改了舊存檔的訂閱狀態會遺失）")]
		[SerializeField]
		private string _subscriptionId;

		[Tooltip("未訂閱時顯示，按下＝訂閱")]
		[SerializeField]
		private LButton _subscribeBtn;

		[Tooltip("已訂閱時顯示，按下＝取消訂閱")]
		[SerializeField]
		private LButton _unsubscribeBtn;

		[Tooltip("切換時淡入淡出秒數，0 = 瞬間切換")]
		[SerializeField]
		private float _fadeDuration = 0.15f;

		[Header("Subscriber Count（選填）")]
		[Tooltip("顯示訂閱數的文字；留空就不顯示人數")]
		[SerializeField]
		private TMP_Text _subscriberCountText;

		[Tooltip("玩家未訂閱時的人數；玩家訂閱後顯示 +1")]
		[SerializeField]
		private int _baseSubscriberCount;

		private PPXManager _manager;

		private CanvasGroup _subscribeGroup;

		private CanvasGroup _unsubscribeGroup;

		private void Awake()
		{
			_manager = ((Singleton<PPMainApplication>.Instance != null) ? Singleton<PPMainApplication>.Instance.XManager : null);
			_subscribeGroup = GetOrAddCanvasGroup(_subscribeBtn);
			_unsubscribeGroup = GetOrAddCanvasGroup(_unsubscribeBtn);
			if (_subscribeBtn != null)
			{
				_subscribeBtn.SetOnClickAction(() =>
				{
					SetSubscribed(isSubscribed: true);
				});
			}
			if (_unsubscribeBtn != null)
			{
				_unsubscribeBtn.SetOnClickAction(() =>
				{
					SetSubscribed(isSubscribed: false);
				});
			}
			Refresh(animate: false);
		}

		private void SetSubscribed(bool isSubscribed)
		{
			if (_manager != null)
			{
				_manager.SetWebpageSubscribed(_subscriptionId, isSubscribed);
				Refresh(animate: true);
			}
		}

		private void Refresh(bool animate)
		{
			bool flag = _manager != null && _manager.IsWebpageSubscribed(_subscriptionId);
			bool fade = animate && _fadeDuration > 0f;
			SetButtonVisible(_subscribeGroup, !flag, fade);
			SetButtonVisible(_unsubscribeGroup, flag, fade);
			if (_subscriberCountText != null)
			{
				_subscriberCountText.text = (_baseSubscriberCount + (flag ? 1 : 0)).ToString();
			}
		}

		private void SetButtonVisible(CanvasGroup group, bool visible, bool fade)
		{
			if (group == null)
			{
				return;
			}
			group.DOKill();
			GameObject go = group.gameObject;
			if (!fade)
			{
				group.alpha = (visible ? 1f : 0f);
				group.blocksRaycasts = visible;
				go.SetActive(visible);
				return;
			}
			group.blocksRaycasts = false;
			if (visible)
			{
				if (!go.activeSelf)
				{
					group.alpha = 0f;
					go.SetActive(value: true);
				}
				group.DOFade(1f, _fadeDuration).SetUpdate(isIndependentUpdate: true).SetLink(go)
					.OnComplete(() =>
					{
						group.blocksRaycasts = true;
					});
			}
			else if (go.activeSelf)
			{
				group.DOFade(0f, _fadeDuration).SetUpdate(isIndependentUpdate: true).SetLink(go)
					.OnComplete(() =>
					{
						go.SetActive(value: false);
					});
			}
		}

		private static CanvasGroup GetOrAddCanvasGroup(LButton button)
		{
			if (button == null)
			{
				return null;
			}
			CanvasGroup component = button.GetComponent<CanvasGroup>();
			if (!(component != null))
			{
				return button.gameObject.AddComponent<CanvasGroup>();
			}
			return component;
		}
	}
}
