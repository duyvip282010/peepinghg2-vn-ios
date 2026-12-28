using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.Messenger
{
	public class PPPortraitItemView : MonoBehaviour
	{
		[SerializeField]
		private Image _portraitImage;

		[SerializeField]
		private LButton _selectButton;

		private IPPPPPortraitItemViewDelegate m_delegate;

		private string _portraitId;

		public void Init(string id, IPPPPPortraitItemViewDelegate d, bool isSelected)
		{
			_portraitId = id;
			m_delegate = d;
			_portraitImage.sprite = Singleton<PPMainApplication>.Instance.MessengerManager.UserProfileModel.PortraitDatabase.GetSpriteById(id);
		}

		public void HandleOnClick()
		{
			m_delegate.OnItemClicked(_portraitId);
		}
	}
}
