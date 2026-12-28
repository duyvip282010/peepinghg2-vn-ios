using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	[RequireComponent(typeof(RectTransform))]
	public class PPSpriteRendererImageBridge : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer m_Source;

		[SerializeField]
		private Image m_Target;

		private RectTransform m_RectTransform;

		private Sprite m_LastSprite;

		private void Awake()
		{
			m_RectTransform = (RectTransform)transform;
		}

		private void OnEnable()
		{
			m_LastSprite = null;
			Sync();
		}

		private void LateUpdate()
		{
			Sync();
		}

		private void Sync()
		{
			if (m_Source == null || m_Target == null)
			{
				return;
			}
			Sprite sprite = m_Source.sprite;
			if (!(sprite == m_LastSprite))
			{
				m_LastSprite = sprite;
				m_Target.sprite = sprite;
				m_Target.enabled = sprite != null;
				if (!(sprite == null))
				{
					Vector2 size = sprite.rect.size;
					m_RectTransform.sizeDelta = size;
					m_RectTransform.pivot = new Vector2(sprite.pivot.x / size.x, sprite.pivot.y / size.y);
				}
			}
		}
	}
}
