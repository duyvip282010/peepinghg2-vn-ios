using PeepingHG2.Model;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPGalleryFolderItemView : MonoBehaviour
	{
		[SerializeField]
		private Image m_ThumbnailImage;

		[SerializeField]
		private TextMeshProUGUI m_NameText;

		[SerializeField]
		private GameObject m_BadgeIcon;

		[SerializeField]
		private Sprite m_UnknownSprite;

		[SerializeField]
		private RectTransform m_SpineContainer;

		private PPGalleryActorGroup m_ActorGroup;

		private IPPGalleryFolderItemViewDelegate m_Delegate;

		private bool m_HasUnlocked;

		private AsyncOperationHandle<GameObject> m_PrefabHandle;

		public PPGalleryActorGroup ActorGroup => m_ActorGroup;

		public void SetBadge(bool hasNew)
		{
			if (m_BadgeIcon != null)
			{
				m_BadgeIcon.SetActive(hasNew && m_HasUnlocked);
			}
		}

		public void UpdateView(PPGalleryActorGroup actorGroup, string characterName, bool hasNew, bool hasUnlocked, PPSpineSkeletonSettingsModel spineSettings, IPPGalleryFolderItemViewDelegate d)
		{
			m_ActorGroup = actorGroup;
			m_Delegate = d;
			m_HasUnlocked = hasUnlocked;
			bool flag = hasUnlocked && TrySetupSpine(actorGroup, spineSettings);
			if (m_ThumbnailImage != null)
			{
				m_ThumbnailImage.enabled = !flag;
				if (!flag)
				{
					Sprite sprite = (hasUnlocked ? actorGroup.FolderThumbnail : m_UnknownSprite);
					if (sprite != null)
					{
						m_ThumbnailImage.sprite = sprite;
					}
				}
			}
			if (m_NameText != null)
			{
				m_NameText.gameObject.SetActive(hasUnlocked);
				if (hasUnlocked)
				{
					m_NameText.text = characterName;
				}
			}
			SetBadge(hasNew);
		}

		private bool TrySetupSpine(PPGalleryActorGroup actorGroup, PPSpineSkeletonSettingsModel spineSettings)
		{
			if (m_SpineContainer == null || spineSettings == null || !PPSpinePrefabLoader.HasValidReference(spineSettings.PrefabReference))
			{
				return false;
			}
			ClearSpineContainer();
			if (!PPSpinePrefabLoader.TryLoad(spineSettings.PrefabReference, spineSettings.Actor?.Id, out m_PrefabHandle))
			{
				return false;
			}
			GameObject gameObject = Object.Instantiate(m_PrefabHandle.Result, m_SpineContainer);
			PPSpinePlayer component = gameObject.GetComponent<PPSpinePlayer>();
			if (component == null)
			{
				Object.Destroy(gameObject);
				PPSpinePrefabLoader.Release(ref m_PrefabHandle);
				return false;
			}
			bool flag = spineSettings.MainAnimations != null && spineSettings.MainAnimations.Count > 0;
			if (actorGroup.HasCustomSpineAnimation)
			{
				if (!string.IsNullOrEmpty(actorGroup.SpineAnimation))
				{
					component.PlayMainAnimation(actorGroup.SpineAnimation, actorGroup.SpineAnimationLoop);
				}
				else if (flag)
				{
					component.PlayMainAnimation(spineSettings.MainAnimations[0]);
				}
				PPSpineTrackApplier.Apply(component, actorGroup.SpineAdditionalAnimations);
			}
			else
			{
				if (flag)
				{
					component.PlayMainAnimation(spineSettings.MainAnimations[0]);
				}
				if (spineSettings.Emotions != null && spineSettings.Emotions.Count > 0)
				{
					component.PlayEmotion(spineSettings.Emotions[0]);
				}
			}
			string text;
			if (string.IsNullOrEmpty(actorGroup.SpineSkin))
			{
				text = ((spineSettings.Skins != null && spineSettings.Skins.Count > 0) ? spineSettings.Skins[0] : null);
			}
			else
			{
				text = actorGroup.SpineSkin;
			}
			if (!string.IsNullOrEmpty(text))
			{
				component.ApplySkin(text);
			}
			component.SetPosition(actorGroup.SpineOffset);
			gameObject.transform.localScale *= actorGroup.SpineScale;
			SkeletonGraphic component2 = gameObject.GetComponent<SkeletonGraphic>();
			if (component2 != null)
			{
				component2.raycastTarget = false;
				if (component2.layoutScaleMode == SkeletonGraphic.LayoutMode.None && gameObject.transform is RectTransform rectTransform)
				{
					rectTransform.sizeDelta = new Vector2(8000f, 8000f);
				}
			}
			return true;
		}

		public void SetSpineVisible(bool visible)
		{
			if (m_SpineContainer != null)
			{
				m_SpineContainer.gameObject.SetActive(visible);
			}
		}

		private void ClearSpineContainer()
		{
			for (int num = m_SpineContainer.childCount - 1; num >= 0; num--)
			{
				Object.Destroy(m_SpineContainer.GetChild(num).gameObject);
			}
			PPSpinePrefabLoader.Release(ref m_PrefabHandle);
		}

		private void OnDestroy()
		{
			PPSpinePrefabLoader.Release(ref m_PrefabHandle);
		}

		public void HandleClick()
		{
			if (m_HasUnlocked)
			{
				m_Delegate.OnFolderClicked(m_ActorGroup);
			}
		}
	}
}
