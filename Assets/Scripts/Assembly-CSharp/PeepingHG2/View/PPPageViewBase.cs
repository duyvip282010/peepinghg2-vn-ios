using Common.Utilities;
using FMODUnity;
using LuXuan.UI;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	[RequireComponent(typeof(CanvasGroup))]
	public class PPPageViewBase : CanvasOpenClose
	{
		[Space]
		[SerializeField]
		protected GameObject m_FirstFocusWhenInteractable;

		[Header("頁面專屬 BGM")]
		[SerializeField]
		[Tooltip("開頁到關頁期間把 BGM 換成這支（小遊戲用）。留空 = 不換曲，沿用 bgm_settings 的解析結果。\n有填時壓過劇情 condition 音軌；關頁後回到當下解析出的那支（從頭播，淡入用該條目自己的秒數）。\nevent 要放在全域載入的 BGM bank。由 PPPage 依 page stack 頂端的頁面套用，不進存檔")]
		private EventReference m_PageBgm;

		[SerializeField]
		[Tooltip("頁面 BGM 的淡入秒數。0 = 全音量直接進場；與上一支 BGM 的淡出同時進行（crossfade）")]
		private float m_PageBgmFadeInDuration = 1f;

		private ISingletonViewRootDelegate m_Delegate;

		public override GameObject FirstFocusWhenInteractable => m_FirstFocusWhenInteractable;

		public bool HasPageBgm => !m_PageBgm.IsNull;

		public EventReference PageBgm => m_PageBgm;

		public float PageBgmFadeInDuration => m_PageBgmFadeInDuration;

		public bool LockInteractable { get; set; }

		protected virtual bool LocksPlayerControl => false;

		public override void SetInteractable(bool interactable)
		{
			if (LockInteractable)
			{
				base.SetInteractable(interactable: false);
				if (_canvasGroup != null)
				{
					_canvasGroup.blocksRaycasts = true;
				}
			}
			else
			{
				base.SetInteractable(interactable);
			}
		}

		public virtual void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			m_Delegate = d;
			base.Initialize(uILayerManager);
		}

		public virtual void OpenPage()
		{
			Open(instant: false);
			if (LocksPlayerControl)
			{
				Singleton<PPMainApplication>.Instance?.InteractableManager?.SetComputerPageOpen(open: true);
			}
		}

		protected override void OnDestroy()
		{
			if (LocksPlayerControl)
			{
				Singleton<PPMainApplication>.Instance?.InteractableManager?.SetComputerPageOpen(open: false);
			}
			base.OnDestroy();
		}

		public override void OnCancel()
		{
			Close();
			if (Singleton<PPCursor>.Instance != null)
			{
				Singleton<PPCursor>.Instance.SetCursor(PeepingHG2.PPBaseCursorType.Normal);
			}
			m_Delegate.OnHide();
		}
	}
}
