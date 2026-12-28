using System.Collections;
using UnityEngine;

namespace LuXuan.UI
{
	public abstract class ComboCanvas : CanvasOpenClose
	{
		private WaitUntil _WaitUntilComboUIShowed;

		private WaitUntil _WaitUntilComboUIHided;

		private IEnumerator iShowHideComboUI;

		public bool IsComboUIShowed { get; private set; }

		public bool IsComboUIShowing { get; private set; }

		public bool IsComboUIHiding { get; private set; }

		public WaitUntil WaitUntilComboUIShowed
		{
			get
			{
				if (_WaitUntilComboUIShowed == null)
				{
					_WaitUntilComboUIShowed = new WaitUntil(() => IsComboUIShowed);
				}
				return _WaitUntilComboUIShowed;
			}
		}

		public WaitUntil WaitUntilComboUIHided
		{
			get
			{
				if (_WaitUntilComboUIHided == null)
				{
					_WaitUntilComboUIHided = new WaitUntil(() => !IsComboUIShowed);
				}
				return _WaitUntilComboUIHided;
			}
		}

		public void ShowComboUI(bool instant = false, bool checkIfHided = true)
		{
			if (!checkIfHided || !IsComboUIShowed)
			{
				if (iShowHideComboUI != null)
				{
					StopCoroutine(iShowHideComboUI);
				}
				iShowHideComboUI = IShowComboUI(instant);
				StartCoroutine(iShowHideComboUI);
			}
		}

		private IEnumerator IShowComboUI(bool instant = false)
		{
			IsComboUIShowing = true;
			yield return IShowComboUIProcess(instant);
			IsComboUIShowed = true;
			IsComboUIShowing = false;
			iShowHideComboUI = null;
		}

		protected abstract IEnumerator IShowComboUIProcess(bool instant = false);

		public void HideComboUI(bool instant = false, bool checkIfShowed = true)
		{
			if (!checkIfShowed || IsComboUIShowed)
			{
				if (iShowHideComboUI != null)
				{
					StopCoroutine(iShowHideComboUI);
				}
				iShowHideComboUI = IHideComboUI(instant);
				StartCoroutine(iShowHideComboUI);
			}
		}

		private IEnumerator IHideComboUI(bool instant = false)
		{
			IsComboUIHiding = true;
			yield return IHideComboUIProcess();
			IsComboUIShowed = false;
			IsComboUIHiding = false;
			iShowHideComboUI = null;
		}

		protected abstract IEnumerator IHideComboUIProcess(bool instant = false);
	}
}
