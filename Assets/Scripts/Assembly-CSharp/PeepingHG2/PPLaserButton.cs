using FMODUnity;
using PeepingHG2.Event;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Playables;

namespace PeepingHG2
{
	public class PPLaserButton : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		public int ButtonIndex;

		public LocalizedString ButtonLabel;

		public PlayableAsset JumpTimeline;

		[Tooltip("貓按下這顆按鈕（Timeline 撞擊點）時播的音效；留空就不播")]
		public EventReference PressSfx;

		public PPDataEvent<int> OnHoverEnter;

		public PPSimpleEvent OnHoverExit;

		public void OnPointerEnter(PointerEventData eventData)
		{
			OnHoverEnter?.Invoke(ButtonIndex);
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			OnHoverExit?.Invoke();
		}
	}
}
