using UnityEngine;

namespace LuXuan.UI
{
	public abstract class HUD : CanvasOpenClose, IHUD
	{
		[Header("HUD")]
		[Tooltip("這個 HUD 的 ID，需要獨一無二，否則會出現判別錯誤導致出 Bugs。")]
		[SerializeField]
		private string _id = "";

		public string Id => _id;

		public bool IsShowing => IsOpened;

		public override GameObject FirstFocusWhenInteractable => null;

		public void Show(bool instant)
		{
			Open(instant);
		}

		public void Hide(bool instant)
		{
			Close(instant);
		}

		public override void OnCancel()
		{
		}
	}
}
