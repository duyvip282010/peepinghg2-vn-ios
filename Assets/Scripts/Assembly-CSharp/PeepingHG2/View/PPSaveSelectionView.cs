using System.Collections.Generic;
using Common.Utilities;
using DG.Tweening;
using FMODUnity;
using PeepingHG2.SaveSystem;
using UnityEngine;
using UnityEngine.Events;

namespace PeepingHG2.View
{
	public class PPSaveSelectionView : Singleton<PPSaveSelectionView>, IPPSaveSelectionItemViewDelegate
	{
		[SerializeField]
		private RectTransform m_SlotRoot;

		[SerializeField]
		private GameObject m_SlotPrefab;

		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		[Space]
		[SerializeField]
		private List<int> m_ProgressIndexList = new List<int>();

		[Header("Delete Confirmation")]
		[SerializeField]
		private CanvasGroup m_DeleteConfirmPopup;

		[Header("Overwrite Confirmation")]
		[SerializeField]
		private CanvasGroup m_OverwriteConfirmPopup;

		[Header("SFX")]
		[Tooltip("（選填）面板開啟時播放的 FMOD 音效。")]
		[SerializeField]
		private EventReference m_SfxRef_Open;

		[Tooltip("（選填）面板關閉時播放的 FMOD 音效。")]
		[SerializeField]
		private EventReference m_SfxRef_Close;

		private UnityAction<int> m_SlotSelectedCallback;

		private UnityAction<int> m_DeleteCallback;

		private int m_PendingDeleteIndex = -1;

		private PPSaveSelectionMode m_Mode;

		private Dictionary<int, SavedRecordData_Game> m_CurrentSaveDatas;

		private int m_PendingOverwriteIndex = -1;

		public bool IsShowing { get; private set; }

		public void Init(PPSaveSelectionMode mode, UnityAction<int> slotSelectedCallback, UnityAction<int> deleteCallback, Dictionary<int, SavedRecordData_Game> saveDatas)
		{
			m_Mode = mode;
			m_SlotSelectedCallback = slotSelectedCallback;
			m_DeleteCallback = deleteCallback;
			m_CurrentSaveDatas = saveDatas;
			if (m_DeleteConfirmPopup != null && m_DeleteConfirmPopup.gameObject != null)
			{
				m_DeleteConfirmPopup.gameObject.SetActive(value: false);
			}
			if (m_OverwriteConfirmPopup != null && m_OverwriteConfirmPopup.gameObject != null)
			{
				m_OverwriteConfirmPopup.gameObject.SetActive(value: false);
			}
			m_PendingDeleteIndex = -1;
			m_PendingOverwriteIndex = -1;
			for (int num = m_SlotRoot.childCount - 1; num >= 0; num--)
			{
				Object.Destroy(m_SlotRoot.GetChild(num).gameObject);
			}
			for (int i = 0; i < m_ProgressIndexList.Count; i++)
			{
				PPSaveSelectionItemView component = Object.Instantiate(m_SlotPrefab, m_SlotRoot).GetComponent<PPSaveSelectionItemView>();
				int num2 = m_ProgressIndexList[i];
				SavedRecordData_Game value = null;
				saveDatas?.TryGetValue(num2, out value);
				bool flag = num2 == 0;
				bool flag2 = (m_Mode == PPSaveSelectionMode.Save) & flag;
				component.UpdateView(i, num2, value, this, !flag2, !flag2);
			}
		}

		public void Reload(Dictionary<int, SavedRecordData_Game> saveDatas)
		{
			Init(m_Mode, m_SlotSelectedCallback, m_DeleteCallback, saveDatas);
		}

		public void Show()
		{
			if (!IsShowing && !m_SfxRef_Open.IsNull)
			{
				RuntimeManager.PlayOneShot(m_SfxRef_Open);
			}
			IsShowing = true;
			m_CanvasGroup.DOFade(1f, 0.3f).OnComplete(() =>
			{
				m_CanvasGroup.SetInteract(active: true);
			});
		}

		public void Hide()
		{
			if (IsShowing && !m_SfxRef_Close.IsNull)
			{
				RuntimeManager.PlayOneShot(m_SfxRef_Close);
			}
			IsShowing = false;
			m_CanvasGroup.SetInteract(active: false);
			m_CanvasGroup.DOFade(0f, 0.2f);
		}

		void IPPSaveSelectionItemViewDelegate.OnSaveSelectionItemViewClick(int progressIndex)
		{
			bool flag = false;
			if (m_CurrentSaveDatas != null)
			{
				flag = m_CurrentSaveDatas.ContainsKey(progressIndex);
			}
			if (m_Mode == PPSaveSelectionMode.Save)
			{
				if (progressIndex != 0)
				{
					if (flag)
					{
						m_PendingOverwriteIndex = progressIndex;
						ShowPopup(m_OverwriteConfirmPopup);
					}
					else
					{
						m_SlotSelectedCallback?.Invoke(progressIndex);
					}
				}
			}
			else if (flag)
			{
				m_SlotSelectedCallback?.Invoke(progressIndex);
			}
		}

		void IPPSaveSelectionItemViewDelegate.OnDeleteSave(int progressIndex)
		{
			m_PendingDeleteIndex = progressIndex;
			ShowPopup(m_DeleteConfirmPopup);
		}

		public void HandleOnDeleteConfirmOkButtonClick()
		{
			if (m_PendingDeleteIndex != -1)
			{
				m_DeleteCallback?.Invoke(m_PendingDeleteIndex);
				HidePopup(m_DeleteConfirmPopup);
				m_PendingDeleteIndex = -1;
			}
		}

		public void HandleOnDeleteConfirmCancelButtonClick()
		{
			HidePopup(m_DeleteConfirmPopup);
			m_PendingDeleteIndex = -1;
		}

		public void HandleOnOverwriteConfirmOkButton()
		{
			if (m_PendingOverwriteIndex != -1)
			{
				int pendingOverwriteIndex = m_PendingOverwriteIndex;
				m_PendingOverwriteIndex = -1;
				HidePopup(m_OverwriteConfirmPopup);
				m_SlotSelectedCallback?.Invoke(pendingOverwriteIndex);
			}
		}

		public void HandleOnOverwriteConfirmCancelButton()
		{
			HidePopup(m_OverwriteConfirmPopup);
			m_PendingOverwriteIndex = -1;
		}

		private void ShowPopup(CanvasGroup popup)
		{
			if (popup != null)
			{
				popup.gameObject.SetActive(value: true);
				popup.alpha = 0f;
				popup.DOFade(1f, 0.3f);
				popup.SetInteract(active: true);
			}
		}

		private void HidePopup(CanvasGroup popup)
		{
			if (popup != null)
			{
				popup.SetInteract(active: false);
				popup.DOFade(0f, 0.2f).OnComplete(() =>
				{
					popup.gameObject.SetActive(value: false);
				});
			}
		}
	}
}
