using System.Collections.Generic;
using Common.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PeepingHG2.View
{
	public class PPCursorView : Singleton<PPCursorView>
	{
		[Header("Cursor 設定")]
		[SerializeField]
		private RectTransform m_CursorCanvasRect;

		[SerializeField]
		private PPBaseCursor[] m_Cursors;

		[SerializeField]
		private PPBaseCursorType m_DefaultCursorType;

		[SerializeField]
		private bool m_AutoUpdatePerFrame = true;

		private readonly Dictionary<PPBaseCursorType, PPBaseCursor> m_CursorLookup = new Dictionary<PPBaseCursorType, PPBaseCursor>();

		private PPBaseCursor m_CurrentCursor;

		private bool m_IsInitialized;

		public PPBaseCursor CurrentCursor => m_CurrentCursor;

		public PPBaseCursorType CurrentCursorType
		{
			get
			{
				if (!(m_CurrentCursor != null))
				{
					return m_DefaultCursorType;
				}
				return m_CurrentCursor.CursorType;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			InitializeCursors();
		}

		private void OnEnable()
		{
			EnsureCursorReady();
		}

		private void OnDisable()
		{
			if (m_CurrentCursor != null)
			{
				m_CurrentCursor.Visible = false;
			}
		}

		private void LateUpdate()
		{
			if (m_AutoUpdatePerFrame)
			{
				UpdateCursor();
			}
		}

		public void UpdateCursor()
		{
			if (EnsureCursorReady() && Mouse.current != null)
			{
				if (m_CursorCanvasRect == null)
				{
					PPLog.Warning("PPCursor: 未指定 Cursor Canvas RectTransform。", this);
					return;
				}
				RectTransformUtility.ScreenPointToWorldPointInRectangle(m_CursorCanvasRect, Mouse.current.position.ReadValue(), null, out var worldPoint);
				m_CurrentCursor.Position = worldPoint;
				m_CurrentCursor.UpdateCursor();
			}
		}

		public void SetCursorType(PPBaseCursorType type, bool force = false)
		{
			if (!TryGetCursor(type, out var cursor))
			{
				PPLog.Warning($"PPCursor: 找不到游標類型 {type}。", this);
			}
			else if (force || !(m_CurrentCursor == cursor))
			{
				ActivateCursor(cursor, refreshStyle: true);
				if (!m_AutoUpdatePerFrame)
				{
					UpdateCursor();
				}
			}
		}

		public void SetCursorVisibility(bool visible)
		{
			if (EnsureCursorReady() && m_CurrentCursor != null)
			{
				m_CurrentCursor.Visible = visible;
			}
		}

		public void SetCursorAvailability(bool available, bool forceRefresh = false)
		{
			if (EnsureCursorReady())
			{
				m_CurrentCursor?.SetAvailable(available, forceRefresh);
			}
		}

		public void SetCursorAvailability(PPBaseCursorType type, bool available, bool forceRefresh = false)
		{
			if (TryGetCursor(type, out var cursor))
			{
				cursor.SetAvailable(available, forceRefresh);
				if (cursor == m_CurrentCursor && !m_AutoUpdatePerFrame)
				{
					cursor.UpdateCursor();
				}
			}
		}

		public void RefreshAllCursorStyles()
		{
			EnsureCursorReady();
			foreach (PPBaseCursor value in m_CursorLookup.Values)
			{
				value?.RefreshAvailabilityStyle();
			}
		}

		private void InitializeCursors()
		{
			m_CursorLookup.Clear();
			if (m_Cursors != null)
			{
				for (int i = 0; i < m_Cursors.Length; i++)
				{
					PPBaseCursor pPBaseCursor = m_Cursors[i];
					if (!(pPBaseCursor == null))
					{
						PPBaseCursorType cursorType = pPBaseCursor.CursorType;
						if (m_CursorLookup.TryGetValue(cursorType, out var value) && value != pPBaseCursor)
						{
							PPLog.Warning($"PPCursor: 遇到重複的游標類型 {cursorType}，索引 {i} 將被忽略。", this);
							continue;
						}
						m_CursorLookup[cursorType] = pPBaseCursor;
						pPBaseCursor.Visible = false;
						pPBaseCursor.RefreshAvailabilityStyle();
					}
				}
			}
			m_CurrentCursor = null;
			m_IsInitialized = true;
		}

		private bool EnsureCursorReady()
		{
			if (!m_IsInitialized)
			{
				InitializeCursors();
			}
			if (m_CurrentCursor == null)
			{
				PPBaseCursor cursorOrFallback = GetCursorOrFallback(m_DefaultCursorType);
				if (cursorOrFallback != null)
				{
					ActivateCursor(cursorOrFallback, refreshStyle: true);
				}
			}
			return m_CurrentCursor != null;
		}

		private void ActivateCursor(PPBaseCursor cursor, bool refreshStyle)
		{
			if (!(cursor == null))
			{
				if (m_CurrentCursor != null && m_CurrentCursor != cursor)
				{
					m_CurrentCursor.Visible = false;
				}
				m_CurrentCursor = cursor;
				m_CurrentCursor.Visible = true;
				if (refreshStyle)
				{
					m_CurrentCursor.RefreshAvailabilityStyle();
				}
			}
		}

		private bool TryGetCursor(PPBaseCursorType type, out PPBaseCursor cursor)
		{
			if (!m_IsInitialized)
			{
				InitializeCursors();
			}
			if (!m_CursorLookup.TryGetValue(type, out cursor))
			{
				cursor = null;
				return false;
			}
			return cursor != null;
		}

		private PPBaseCursor GetCursorOrFallback(PPBaseCursorType type)
		{
			if (m_CursorLookup.TryGetValue(type, out var value) && value != null)
			{
				return value;
			}
			foreach (PPBaseCursor value2 in m_CursorLookup.Values)
			{
				if (value2 != null)
				{
					return value2;
				}
			}
			return null;
		}
	}
}
