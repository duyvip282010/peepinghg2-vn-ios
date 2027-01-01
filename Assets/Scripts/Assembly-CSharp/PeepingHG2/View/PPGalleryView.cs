using System;
using System.Collections.Generic;
using Common.Utilities;
using DG.Tweening;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPGalleryView : Singleton<PPGalleryView>, IPPGalleryFolderItemViewDelegate, IPPGalleryPreviewItemViewDelegate, IPPGalleryPaginationItemViewDelegate
	{
		[Header("Mode Select View")]
		[SerializeField]
		[FormerlySerializedAs("m_TypeFolderViewCanvasGroup")]
		private CanvasGroup m_ModeSelectViewCanvasGroup;

		[SerializeField]
		[FormerlySerializedAs("m_SpineFolderBadge")]
		private PPBadgeableViewBase m_CGModeBadge;

		[SerializeField]
		[FormerlySerializedAs("m_SpriteAnimFolderBadge")]
		private PPBadgeableViewBase m_SpriteModeBadge;

		[Header("Folder View")]
		[SerializeField]
		private CanvasGroup m_FolderViewCanvasGroup;

		[SerializeField]
		private RectTransform m_FolderContainer;

		[SerializeField]
		private ScrollRect m_FolderScrollRect;

		[SerializeField]
		private GameObject m_FolderItemPrefab;

		[Header("Gallery View")]
		[SerializeField]
		private CanvasGroup m_GalleryViewCanvasGroup;

		[SerializeField]
		private GameObject m_PreviewItemPrefab;

		[SerializeField]
		private GameObject m_PaginationItemPrefab;

		[Tooltip("CG 模式的縮圖清單（全寬版面）")]
		[SerializeField]
		private GameObject m_CGScrollView;

		[SerializeField]
		private RectTransform m_CGItemContainer;

		[Tooltip("換頁鈕，只有 CG 模式用")]
		[SerializeField]
		private RectTransform m_PaginationContainer;

		[Tooltip("動圖模式的縮圖清單（窄版，右邊留給動圖窗）")]
		[SerializeField]
		private GameObject m_SpriteScrollView;

		[SerializeField]
		[FormerlySerializedAs("m_ItemContainer")]
		private RectTransform m_SpriteItemContainer;

		private const int ITEMS_PER_PAGE = 8;

		private PPGalleryStoriesMeta m_GalleryStoriesMeta;

		private SaveService_Gallery m_GallerySave;

		private PPGalleryActorGroup m_CurrentActorGroup;

		private PPGalleryMode m_CurrentMode;

		private PPGalleryPage m_CurrentPage_Layer;

		private int m_CurrentPage;

		private int m_TotalPages;

		private List<PPGalleryEntry> m_CurrentEntries;

		private readonly Dictionary<int, PPGalleryPreviewItemView> m_PreviewItemViews = new Dictionary<int, PPGalleryPreviewItemView>();

		private int m_SelectedIndex = -1;

		private List<PPGalleryFolderItemView> m_FolderItemViews = new List<PPGalleryFolderItemView>();

		private bool IsSpriteMode => m_CurrentMode == PPGalleryMode.Sprite;

		public void Init(PPGalleryStoriesMeta galleryStoriesMeta, SaveService_Gallery gallerySave)
		{
			m_GalleryStoriesMeta = galleryStoriesMeta;
			m_GallerySave = gallerySave;
			ShowModeSelectView();
		}

		public void RefreshCurrentViewFromCheat()
		{
			RefreshModeSelectBadges();
			if (m_CurrentPage_Layer == PPGalleryPage.Folder)
			{
				ShowFolderView();
			}
			else if (m_CurrentPage_Layer == PPGalleryPage.Gallery && m_CurrentEntries != null)
			{
				RefreshGalleryPage();
			}
		}

		private void ShowModeSelectView()
		{
			m_CurrentPage_Layer = PPGalleryPage.ModeSelect;
			RefreshModeSelectBadges();
			m_ModeSelectViewCanvasGroup.SetInteract(active: true, 1f);
			m_FolderViewCanvasGroup.SetInteract(active: false, 0f);
			m_GalleryViewCanvasGroup.SetInteract(active: false, 0f);
		}

		private void RefreshModeSelectBadges()
		{
			if (m_CGModeBadge != null)
			{
				m_CGModeBadge.UpdateBadgeIcon(HasAnyNewForMode(PPGalleryMode.CG));
			}
			if (m_SpriteModeBadge != null)
			{
				m_SpriteModeBadge.UpdateBadgeIcon(HasAnyNewForMode(PPGalleryMode.Sprite));
			}
		}

		public void HandleCGModeClicked()
		{
			m_CurrentMode = PPGalleryMode.CG;
			FadeOut(m_ModeSelectViewCanvasGroup);
			ShowFolderView();
		}

		public void HandleSpriteModeClicked()
		{
			m_CurrentMode = PPGalleryMode.Sprite;
			FadeOut(m_ModeSelectViewCanvasGroup);
			ShowFolderView();
		}

		private void ShowFolderView()
		{
			m_CurrentPage_Layer = PPGalleryPage.Folder;
			ClearContainer(m_FolderContainer);
			m_FolderItemViews.Clear();
			PPGalleryApplication instance = Singleton<PPGalleryApplication>.Instance;
			PPCharacterDatabase characterDatabase = instance.CharacterDatabase;
			foreach (PPGalleryActorGroup actorGroup in m_GalleryStoriesMeta.ActorGroups)
			{
				if (GetStoryCountForMode(actorGroup, m_CurrentMode) != 0)
				{
					string characterName = GetCharacterName(characterDatabase, actorGroup);
					bool hasUnlocked = HasAnyUnlockedForMode(actorGroup, m_CurrentMode);
					bool hasNew = HasAnyNewForMode(actorGroup, m_CurrentMode);
					PPSpineSkeletonSettingsModel spineSettings = instance.GetSpineSettings(actorGroup.Actor);
					PPGalleryFolderItemView component = UnityEngine.Object.Instantiate(m_FolderItemPrefab, m_FolderContainer).GetComponent<PPGalleryFolderItemView>();
					component.UpdateView(actorGroup, characterName, hasNew, hasUnlocked, spineSettings, this);
					m_FolderItemViews.Add(component);
				}
			}
			if (m_FolderScrollRect != null)
			{
				m_FolderScrollRect.StopMovement();
				m_FolderScrollRect.horizontalNormalizedPosition = 0f;
			}
			FadeIn(m_FolderViewCanvasGroup);
		}

		private void SetSpinesVisible(bool visible)
		{
			foreach (PPGalleryFolderItemView folderItemView in m_FolderItemViews)
			{
				if (folderItemView != null)
				{
					folderItemView.SetSpineVisible(visible);
				}
			}
		}

		private void RefreshFolderBadges()
		{
			foreach (PPGalleryFolderItemView folderItemView in m_FolderItemViews)
			{
				if (!(folderItemView == null))
				{
					folderItemView.SetBadge(HasAnyNewForMode(folderItemView.ActorGroup, m_CurrentMode));
				}
			}
		}

		void IPPGalleryFolderItemViewDelegate.OnFolderClicked(PPGalleryActorGroup actorGroup)
		{
			if (TryGetEntryType(m_CurrentMode, out var entryType))
			{
				m_CurrentActorGroup = actorGroup;
				m_CurrentEntries = m_GalleryStoriesMeta.GetEntries(actorGroup, entryType);
				SetSpinesVisible(visible: false);
				FadeOut(m_FolderViewCanvasGroup);
				ShowGalleryView(GetCurrentItemCount());
			}
		}

		private void ShowGalleryView(int itemCount)
		{
			m_CurrentPage_Layer = PPGalleryPage.Gallery;
			m_CurrentPage = 0;
			bool isSpriteMode = IsSpriteMode;
			if (m_CGScrollView != null)
			{
				m_CGScrollView.SetActive(!isSpriteMode);
			}
			if (m_SpriteScrollView != null)
			{
				m_SpriteScrollView.SetActive(isSpriteMode);
			}
			m_TotalPages = (isSpriteMode ? 1 : Mathf.CeilToInt((float)itemCount / 8f));
			if (m_TotalPages == 0)
			{
				m_TotalPages = 1;
			}
			m_SelectedIndex = (isSpriteMode ? FindFirstUnlockedIndex() : (-1));
			if (m_SelectedIndex >= 0)
			{
				MarkAsViewed(m_CurrentEntries[m_SelectedIndex].Id);
			}
			RefreshGalleryPage();
			ResetScrollToTop(isSpriteMode ? m_SpriteScrollView : m_CGScrollView);
			FadeIn(m_GalleryViewCanvasGroup);
			if (isSpriteMode && Singleton<PPSpriteAnimationView>.Instance != null)
			{
				Singleton<PPSpriteAnimationView>.Instance.Show();
				Singleton<PPSpriteAnimationView>.Instance.Display((m_SelectedIndex >= 0) ? m_CurrentEntries[m_SelectedIndex] : null);
			}
		}

		private void RefreshGalleryPage()
		{
			RectTransform rectTransform = (IsSpriteMode ? m_SpriteItemContainer : m_CGItemContainer);
			ClearContainer(rectTransform);
			m_PreviewItemViews.Clear();
			int currentItemCount = GetCurrentItemCount();
			int num = ((!IsSpriteMode) ? (m_CurrentPage * 8) : 0);
			int num2 = (IsSpriteMode ? currentItemCount : Mathf.Min(num + 8, currentItemCount));
			for (int i = num; i < num2; i++)
			{
				PPGalleryPreviewItemView component = UnityEngine.Object.Instantiate(m_PreviewItemPrefab, rectTransform).GetComponent<PPGalleryPreviewItemView>();
				m_PreviewItemViews[i] = component;
				UpdatePreviewItem(i);
			}
			if (IsSpriteMode)
			{
				ClearContainer(m_PaginationContainer);
			}
			else
			{
				RefreshPagination();
			}
		}

		private void UpdatePreviewItem(int index)
		{
			if (m_PreviewItemViews.TryGetValue(index, out var value) && !(value == null))
			{
				PPGalleryEntry pPGalleryEntry = m_CurrentEntries[index];
				bool flag = m_GallerySave != null && m_GallerySave.IsUnlocked(pPGalleryEntry.Id);
				bool isNew = m_GallerySave != null && m_GallerySave.IsNew(pPGalleryEntry.Id);
				LocalizedString unlockHint = (flag ? null : m_GalleryStoriesMeta.GetUnlockHint(pPGalleryEntry));
				value.UpdateView(index, pPGalleryEntry.Thumbnail, flag, isNew, pPGalleryEntry.IsPartyInteractive, unlockHint, this);
				value.SetSelected(index == m_SelectedIndex);
			}
		}

		private void RefreshPagination()
		{
			ClearContainer(m_PaginationContainer);
			for (int i = 0; i < m_TotalPages; i++)
			{
				UnityEngine.Object.Instantiate(m_PaginationItemPrefab, m_PaginationContainer).GetComponent<PPGalleryPaginationItemView>().UpdateView(i, i == m_CurrentPage, this);
			}
		}

		void IPPGalleryPaginationItemViewDelegate.OnPaginationClicked(int pageIndex)
		{
			if (pageIndex != m_CurrentPage)
			{
				m_CurrentPage = pageIndex;
				RefreshGalleryPage();
			}
		}

		void IPPGalleryPreviewItemViewDelegate.OnPreviewItemClicked(int index)
		{
			if (m_CurrentEntries == null || index < 0 || index >= m_CurrentEntries.Count)
			{
				return;
			}
			PPGalleryEntry pPGalleryEntry = m_CurrentEntries[index];
			switch (m_CurrentMode)
			{
			case PPGalleryMode.CG:
				if (MarkAsViewed(pPGalleryEntry.Id))
				{
					UpdatePreviewItem(index);
				}
				Singleton<PPGalleryApplication>.Instance.StartReplayDialogue(pPGalleryEntry);
				break;
			case PPGalleryMode.Sprite:
				if (index != m_SelectedIndex)
				{
					SelectSpriteEntry(index);
				}
				break;
			}
		}

		void IPPGalleryPreviewItemViewDelegate.OnPreviewItemHovered(int index)
		{
			if (m_CurrentEntries != null && index >= 0 && index < m_CurrentEntries.Count && MarkAsViewed(m_CurrentEntries[index].Id))
			{
				UpdatePreviewItem(index);
			}
		}

		private void SelectSpriteEntry(int index)
		{
			int selectedIndex = m_SelectedIndex;
			m_SelectedIndex = index;
			MarkAsViewed(m_CurrentEntries[index].Id);
			UpdatePreviewItem(selectedIndex);
			UpdatePreviewItem(index);
			if (Singleton<PPSpriteAnimationView>.Instance != null)
			{
				Singleton<PPSpriteAnimationView>.Instance.Display(m_CurrentEntries[index]);
			}
		}

		private bool MarkAsViewed(string id)
		{
			if (m_GallerySave == null || string.IsNullOrEmpty(id))
			{
				return false;
			}
			if (!m_GallerySave.IsNew(id))
			{
				return false;
			}
			m_GallerySave.MarkAsViewed(id);
			return true;
		}

		private int GetCurrentItemCount()
		{
			return m_CurrentEntries?.Count ?? 0;
		}

		private int FindFirstUnlockedIndex()
		{
			if (m_CurrentEntries == null || m_GallerySave == null)
			{
				return -1;
			}
			for (int i = 0; i < m_CurrentEntries.Count; i++)
			{
				if (m_GallerySave.IsUnlocked(m_CurrentEntries[i].Id))
				{
					return i;
				}
			}
			return -1;
		}

		private static void ResetScrollToTop(GameObject scrollView)
		{
			if (!(scrollView == null))
			{
				ScrollRect component = scrollView.GetComponent<ScrollRect>();
				if (!(component == null))
				{
					component.StopMovement();
					component.verticalNormalizedPosition = 1f;
				}
			}
		}

		public bool TryGoBack()
		{
			switch (m_CurrentPage_Layer)
			{
			case PPGalleryPage.Gallery:
				HandleBackFromGalleryView();
				return true;
			case PPGalleryPage.Folder:
				HandleBackFromFolderView();
				return true;
			default:
				return false;
			}
		}

		public void HandleBackFromGalleryView()
		{
			if (IsSpriteMode && Singleton<PPSpriteAnimationView>.Instance != null)
			{
				Singleton<PPSpriteAnimationView>.Instance.Hide();
			}
			m_CurrentPage_Layer = PPGalleryPage.Folder;
			RefreshFolderBadges();
			SetSpinesVisible(visible: true);
			FadeOut(m_GalleryViewCanvasGroup);
			FadeIn(m_FolderViewCanvasGroup);
			m_CurrentEntries = null;
			m_CurrentActorGroup = null;
			m_SelectedIndex = -1;
			m_PreviewItemViews.Clear();
		}

		public void HandleBackFromFolderView()
		{
			m_CurrentPage_Layer = PPGalleryPage.ModeSelect;
			RefreshModeSelectBadges();
			SetSpinesVisible(visible: false);
			FadeOut(m_FolderViewCanvasGroup);
			FadeIn(m_ModeSelectViewCanvasGroup);
			m_CurrentMode = PPGalleryMode.None;
		}

		private static bool TryGetEntryType(PPGalleryMode mode, out PPGalleryEntryType entryType)
		{
			switch (mode)
			{
			case PPGalleryMode.CG:
				entryType = PPGalleryEntryType.CG;
				return true;
			case PPGalleryMode.Sprite:
				entryType = PPGalleryEntryType.Sprite;
				return true;
			default:
				entryType = PPGalleryEntryType.CG;
				return false;
			}
		}

		private bool HasAnyNewForMode(PPGalleryMode mode)
		{
			if (m_GalleryStoriesMeta == null || m_GalleryStoriesMeta.ActorGroups == null)
			{
				return false;
			}
			foreach (PPGalleryActorGroup actorGroup in m_GalleryStoriesMeta.ActorGroups)
			{
				if (HasAnyNewForMode(actorGroup, mode))
				{
					return true;
				}
			}
			return false;
		}

		private bool HasAnyNewForMode(PPGalleryActorGroup actorGroup, PPGalleryMode mode)
		{
			if (m_GallerySave == null)
			{
				return false;
			}
			return m_GallerySave.HasAnyNewIn(EnumerateStoryIds(actorGroup, mode));
		}

		private bool HasAnyUnlockedForMode(PPGalleryActorGroup actorGroup, PPGalleryMode mode)
		{
			if (m_GallerySave == null)
			{
				return false;
			}
			foreach (string item in EnumerateStoryIds(actorGroup, mode))
			{
				if (m_GallerySave.IsUnlocked(item))
				{
					return true;
				}
			}
			return false;
		}

		private int GetStoryCountForMode(PPGalleryActorGroup actorGroup, PPGalleryMode mode)
		{
			int num = 0;
			foreach (string item in EnumerateStoryIds(actorGroup, mode))
			{
				_ = item;
				num++;
			}
			return num;
		}

		private IEnumerable<string> EnumerateStoryIds(PPGalleryActorGroup actorGroup, PPGalleryMode mode)
		{
			if (m_GalleryStoriesMeta == null || !TryGetEntryType(mode, out var entryType))
			{
				return Array.Empty<string>();
			}
			return m_GalleryStoriesMeta.EnumerateEntryIds(actorGroup, entryType);
		}

		private void FadeIn(CanvasGroup canvasGroup)
		{
			canvasGroup.DOKill();
			canvasGroup.SetInteract(active: false, 0f);
			canvasGroup.DOFade(1f, 0.3f).OnComplete(() =>
			{
				canvasGroup.SetInteract(active: true);
			});
		}

		private void FadeOut(CanvasGroup canvasGroup)
		{
			canvasGroup.DOKill();
			canvasGroup.DOFade(0f, 0.3f).OnComplete(() =>
			{
				canvasGroup.SetInteract(active: false);
			});
		}

		private void ClearContainer(RectTransform container)
		{
			for (int num = container.childCount - 1; num >= 0; num--)
			{
				UnityEngine.Object.Destroy(container.GetChild(num).gameObject);
			}
		}

		private string GetCharacterName(PPCharacterDatabase database, PPGalleryActorGroup actorGroup)
		{
			if (database == null || database.Characters == null || actorGroup.Actor == null)
			{
				return actorGroup.Actor?.Id ?? "";
			}
			foreach (PPCharacterData character in database.Characters)
			{
				if (character.CharacterKey == actorGroup.Actor)
				{
					return character.CharacterName.GetLocalizedString();
				}
			}
			return actorGroup.Actor.Id;
		}
	}
}
