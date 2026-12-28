using DG.Tweening;
using PeepingHG2.Event;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPFullActionView : MonoBehaviour
	{
		[SerializeField]
		private Text m_DescText;

		[SerializeField]
		private Button m_Button;

		private PPSimpleEvent OnClick;

		public void Show(string desc, PPSimpleEvent onClick = null)
		{
			OnClick = onClick;
			m_Button.interactable = false;
			m_DescText.DOText(desc, 2f).OnComplete(() =>
			{
				m_Button.interactable = true;
			});
		}

		public void HandleClick()
		{
			OnClick?.Invoke();
		}
	}
}
