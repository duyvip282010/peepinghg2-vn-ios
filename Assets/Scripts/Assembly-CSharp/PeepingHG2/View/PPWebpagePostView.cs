using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPWebpagePostView : MonoBehaviour
	{
		[Header("Like")]
		[Tooltip("存檔用的唯一 Id，每篇貼文自訂一個，上線後不要改（改了舊存檔的按讚狀態會遺失）")]
		[SerializeField]
		private string _likeId;

		[SerializeField]
		private LButton _likeBtn;

		[Tooltip("顯示讚數的文字；留空就不顯示")]
		[SerializeField]
		private TMP_Text _likeCountText;

		[Tooltip("玩家沒按讚時的讚數；按讚後顯示 +1")]
		[SerializeField]
		private int _baseLikeCount;

		[Tooltip("按讚後顯示的圖示（疊在原本的愛心上）")]
		[SerializeField]
		private GameObject _likedIcon;

		[Header("Reply")]
		[SerializeField]
		private LButton _replyBtn;

		[Tooltip("顯示留言數的文字；留空就不顯示，有填就顯示下方留言物件的數量")]
		[SerializeField]
		private TMP_Text _replyCountText;

		[Tooltip("這篇貼文的留言物件；回覆鈕會一起收合／展開")]
		[SerializeField]
		private GameObject[] _replyObjects = new GameObject[0];

		private PPXManager _manager;

		private bool _isRepliesExpanded = true;

		private int ReplyCount
		{
			get
			{
				int num = 0;
				GameObject[] replyObjects = _replyObjects;
				for (int i = 0; i < replyObjects.Length; i++)
				{
					if (replyObjects[i] != null)
					{
						num++;
					}
				}
				return num;
			}
		}

		private bool IsLiked
		{
			get
			{
				if (_manager != null)
				{
					return _manager.IsWebpagePostLiked(_likeId);
				}
				return false;
			}
		}

		private void Awake()
		{
			_manager = ((Singleton<PPMainApplication>.Instance != null) ? Singleton<PPMainApplication>.Instance.XManager : null);
			if (_likeBtn != null)
			{
				_likeBtn.SetOnClickAction(HandleOnLikeClick);
			}
			if (_replyBtn != null)
			{
				_replyBtn.SetOnClickAction(HandleOnReplyClick);
				_replyBtn.interactable = ReplyCount > 0;
			}
			if (_replyCountText != null)
			{
				_replyCountText.text = ReplyCount.ToString();
			}
			SetRepliesExpanded(isExpanded: true);
			RefreshLike();
		}

		private void HandleOnLikeClick()
		{
			if (_manager != null)
			{
				_manager.SetWebpagePostLiked(_likeId, !IsLiked);
				RefreshLike();
			}
		}

		private void HandleOnReplyClick()
		{
			SetRepliesExpanded(!_isRepliesExpanded);
		}

		private void RefreshLike()
		{
			bool isLiked = IsLiked;
			if (_likedIcon != null)
			{
				_likedIcon.SetActive(isLiked);
			}
			if (_likeCountText != null)
			{
				_likeCountText.text = (_baseLikeCount + (isLiked ? 1 : 0)).ToString();
			}
		}

		private void SetRepliesExpanded(bool isExpanded)
		{
			_isRepliesExpanded = isExpanded;
			GameObject[] replyObjects = _replyObjects;
			foreach (GameObject gameObject in replyObjects)
			{
				if (gameObject != null)
				{
					gameObject.SetActive(isExpanded);
				}
			}
		}
	}
}
