using System.Collections;
using Common.Utilities;
using PeepingHG2.Event;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPFadeInOutView : MonoBehaviour
	{
		[SerializeField]
		private Text m_DescText;

		public void ShowBlack()
		{
			m_DescText.text = "";
		}

		public void UpdateView(string desc, PPSimpleEvent onHideComplete = null)
		{
			m_DescText.text = desc;
			StartCoroutine(_DelayFadeOut(3f, onHideComplete));
		}

		private IEnumerator _DelayFadeOut(float duration, PPSimpleEvent onHideComplete)
		{
			yield return new WaitForSeconds(duration);
			Singleton<PPModalView>.Instance.Hide(onHideComplete);
		}
	}
}
