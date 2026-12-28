using System.Collections;
using Common.Utilities;
using UnityEngine;

namespace PeepingHG2
{
	public class PPCursor : Singleton<PPCursor>
	{
		[SerializeField]
		[ParamLabel("")]
		private UnityEngine.Camera m_Camera;

		[SerializeField]
		private LayerMask m_RaycastMask = -1;

		[SerializeField]
		private float m_RayDistance = 100f;

		[SerializeField]
		private PPCursorSpritesMeta m_Cursors;

		private PPBaseCursorType m_CurrentType = (PPBaseCursorType)(-1);

		private Coroutine m_AnimCo;

		protected override void Awake()
		{
			base.Awake();
			SetCursor(PPBaseCursorType.Normal);
		}

		public void SetCursor(PPBaseCursorType type)
		{
			if (m_CurrentType == type)
			{
				return;
			}
			m_CurrentType = type;
			PPCursorSprite cursorData = GetCursorData(type);
			if (cursorData != null)
			{
				if (m_AnimCo != null)
				{
					StopCoroutine(m_AnimCo);
				}
				if (cursorData.IsAnimated)
				{
					m_AnimCo = StartCoroutine(AnimateCursor(cursorData));
				}
				else
				{
					Cursor.SetCursor(cursorData.StaticTexture, cursorData.Hotspot, cursorData.Mode);
				}
			}
		}

		private IEnumerator AnimateCursor(PPCursorSprite data)
		{
			Texture2D[] frames = data.Frames;
			float delay = 1f / Mathf.Max(1f, data.Fps);
			int i = 0;
			while (m_CurrentType == data.Type)
			{
				Cursor.SetCursor(frames[i], data.Hotspot, data.Mode);
				i = (i + 1) % frames.Length;
				yield return new WaitForSecondsRealtime(delay);
			}
		}

		private PPCursorSprite GetCursorData(PPBaseCursorType type)
		{
			foreach (PPCursorSprite sprite in m_Cursors.Sprites)
			{
				if (sprite.Type == type)
				{
					return sprite;
				}
			}
			return null;
		}
	}
}
