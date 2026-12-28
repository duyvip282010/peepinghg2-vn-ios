using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PeepingHG2.View.TouchGame
{
	public class PPTouchGameTypingMechanic : PPTouchGameLevelMechanic
	{
		[Serializable]
		public struct TypingTempo
		{
			[Tooltip("每個字元的基礎間隔")]
			public float BaseCharInterval;

			[Tooltip("打完空白後額外停頓")]
			public float WhitespacePause;

			[Tooltip("打完標點 ( . , ? ! ; : … ) 後額外停頓")]
			public float PunctuationPause;

			[Tooltip("換行（一行打完）後的停頓")]
			public float LinePause;

			[Tooltip("整份內容打完、繞回第一行前的停頓")]
			public float LoopPause;

			[Tooltip("每個字元間隔的隨機抖動上限（0 = 完全規律）")]
			public float CharIntervalJitter;
		}

		private class Cursor
		{
			public int LineIndex;

			public int CharIndex;
		}

		[Header("文字視窗")]
		[Tooltip("顯示打字內容的 TextMeshProUGUI（底部錨點 + RectMask2D 視窗）")]
		[SerializeField]
		private TextMeshProUGUI m_TextDisplay;

		[Tooltip("畫面上最多保留幾行已完成的內容（超過會從最舊的一行開始丟棄）。設成略大於視窗可容納的行數，讓最上面那行剛好被遮罩裁掉。")]
		[SerializeField]
		private int m_MaxBufferedLines = 12;

		[Header("腳本內容")]
		[Tooltip("預設腳本：未按 LMB 時持續打的內容（每一行 = 一行）")]
		[TextArea(4, 12)]
		[SerializeField]
		private string m_DefaultContent;

		[Tooltip("觸摸腳本：按住 LMB 時改打的內容，例如 \"what........do ..  you ...mean by tHat? ...\"")]
		[TextArea(4, 12)]
		[SerializeField]
		private string m_TouchedContent;

		[Tooltip("高潮腳本：遊戲成功時改打的內容（在結果畫面期間持續打字）")]
		[TextArea(4, 12)]
		[SerializeField]
		private string m_ClimaxContent;

		[Header("打字節奏 (秒)")]
		[Tooltip("預設腳本的打字節奏")]
		[SerializeField]
		private TypingTempo m_DefaultTempo = new TypingTempo
		{
			BaseCharInterval = 0.05f,
			WhitespacePause = 0.12f,
			PunctuationPause = 0.3f,
			LinePause = 0.25f,
			LoopPause = 1f,
			CharIntervalJitter = 0.03f
		};

		[Tooltip("觸摸腳本的打字節奏：按住 LMB 時改用，模擬被觸摸後失神/語無倫次的打字感")]
		[SerializeField]
		private TypingTempo m_TouchedTempo = new TypingTempo
		{
			BaseCharInterval = 0.08f,
			WhitespacePause = 0.25f,
			PunctuationPause = 0.5f,
			LinePause = 0.4f,
			LoopPause = 1f,
			CharIntervalJitter = 0.12f
		};

		[Tooltip("高潮腳本的打字節奏：成功時改用")]
		[SerializeField]
		private TypingTempo m_ClimaxTempo = new TypingTempo
		{
			BaseCharInterval = 0.04f,
			WhitespacePause = 0.1f,
			PunctuationPause = 0.2f,
			LinePause = 0.2f,
			LoopPause = 0.8f,
			CharIntervalJitter = 0.05f
		};

		private string[] m_DefaultLines;

		private string[] m_TouchedLines;

		private string[] m_ClimaxLines;

		private readonly Cursor m_DefaultCursor = new Cursor();

		private readonly Cursor m_TouchedCursor = new Cursor();

		private readonly Cursor m_ClimaxCursor = new Cursor();

		private string[] m_ActiveLines;

		private Cursor m_ActiveCursor;

		private TypingTempo m_ActiveTempo;

		private readonly Queue<string> m_Committed = new Queue<string>();

		private readonly StringBuilder m_Current = new StringBuilder();

		private readonly StringBuilder m_Builder = new StringBuilder();

		private float m_Timer;

		private bool m_IsRunning;

		private bool m_IsPressed;

		private bool m_ClimaxMode;

		public override bool BlocksNormalInput => false;

		public override void OnGameStart(RectTransform touchZoneRect)
		{
			m_ClimaxMode = false;
			m_DefaultLines = SplitLines(m_DefaultContent);
			m_TouchedLines = SplitLines(m_TouchedContent);
			m_ClimaxLines = SplitLines(m_ClimaxContent);
			m_DefaultCursor.LineIndex = (m_DefaultCursor.CharIndex = 0);
			m_TouchedCursor.LineIndex = (m_TouchedCursor.CharIndex = 0);
			m_ClimaxCursor.LineIndex = (m_ClimaxCursor.CharIndex = 0);
			m_Committed.Clear();
			m_Current.Clear();
			m_Timer = 0f;
			m_IsPressed = false;
			m_ActiveLines = m_DefaultLines;
			m_ActiveCursor = m_DefaultCursor;
			m_ActiveTempo = m_DefaultTempo;
			m_IsRunning = true;
			RebuildText();
		}

		private void Update()
		{
			if (!m_IsRunning)
			{
				return;
			}
			if (!m_ClimaxMode)
			{
				bool flag = Mouse.current != null && Mouse.current.leftButton.isPressed;
				if (flag != m_IsPressed)
				{
					m_IsPressed = flag;
					SetActiveScript(flag);
				}
			}
			m_Timer -= Time.deltaTime;
			int num = 0;
			while (m_Timer <= 0f && num++ < 256)
			{
				Step();
			}
		}

		public override void OnGameEnd(bool success)
		{
			if (success && m_ClimaxLines != null && m_ClimaxLines.Length != 0)
			{
				m_ClimaxMode = true;
				if (m_Current.Length > 0)
				{
					CommitCurrentLine();
				}
				m_ClimaxCursor.LineIndex = (m_ClimaxCursor.CharIndex = 0);
				m_ActiveLines = m_ClimaxLines;
				m_ActiveCursor = m_ClimaxCursor;
				m_ActiveTempo = m_ClimaxTempo;
				m_Timer = 0f;
			}
			else
			{
				m_IsRunning = false;
			}
		}

		private void Step()
		{
			if (m_ActiveLines == null || m_ActiveLines.Length == 0)
			{
				m_Timer += ((m_ActiveTempo.LinePause > 0f) ? m_ActiveTempo.LinePause : 0.1f);
				return;
			}
			string text = m_ActiveLines[m_ActiveCursor.LineIndex];
			AppendRichTextTags(text, closingOnly: false);
			if (m_ActiveCursor.CharIndex >= text.Length)
			{
				CommitCurrentLine();
				bool flag = AdvanceActiveLine();
				m_Timer += m_ActiveTempo.LinePause + (flag ? m_ActiveTempo.LoopPause : 0f);
				return;
			}
			char c = text[m_ActiveCursor.CharIndex];
			m_Current.Append(c);
			m_ActiveCursor.CharIndex++;
			AppendRichTextTags(text, closingOnly: true);
			RebuildText();
			m_Timer += DelayFor(c);
		}

		private void AppendRichTextTags(string line, bool closingOnly)
		{
			while (m_ActiveCursor.CharIndex < line.Length && line[m_ActiveCursor.CharIndex] == '<' && (!closingOnly || (m_ActiveCursor.CharIndex + 1 < line.Length && line[m_ActiveCursor.CharIndex + 1] == '/')))
			{
				int num = line.IndexOf('>', m_ActiveCursor.CharIndex);
				if (num < 0)
				{
					break;
				}
				m_Current.Append(line, m_ActiveCursor.CharIndex, num - m_ActiveCursor.CharIndex + 1);
				m_ActiveCursor.CharIndex = num + 1;
			}
		}

		private void CommitCurrentLine()
		{
			m_Committed.Enqueue(m_Current.ToString());
			while (m_Committed.Count > Mathf.Max(1, m_MaxBufferedLines))
			{
				m_Committed.Dequeue();
			}
			m_Current.Clear();
			RebuildText();
		}

		private bool AdvanceActiveLine()
		{
			m_ActiveCursor.CharIndex = 0;
			m_ActiveCursor.LineIndex++;
			if (m_ActiveCursor.LineIndex >= m_ActiveLines.Length)
			{
				m_ActiveCursor.LineIndex = 0;
				return true;
			}
			return false;
		}

		private void SetActiveScript(bool touched)
		{
			if (touched)
			{
				m_ActiveLines = m_TouchedLines;
				m_ActiveCursor = m_TouchedCursor;
				m_ActiveTempo = m_TouchedTempo;
			}
			else
			{
				m_ActiveLines = m_DefaultLines;
				m_ActiveCursor = m_DefaultCursor;
				m_ActiveTempo = m_DefaultTempo;
			}
		}

		private float DelayFor(char c)
		{
			float num = m_ActiveTempo.BaseCharInterval;
			switch (c)
			{
			case '\t':
			case ' ':
				num += m_ActiveTempo.WhitespacePause;
				break;
			case '!':
			case ',':
			case '.':
			case ':':
			case ';':
			case '?':
			case '…':
				num += m_ActiveTempo.PunctuationPause;
				break;
			}
			if (m_ActiveTempo.CharIntervalJitter > 0f)
			{
				num += UnityEngine.Random.Range(0f, m_ActiveTempo.CharIntervalJitter);
			}
			return Mathf.Max(0.001f, num);
		}

		private void RebuildText()
		{
			if (m_TextDisplay == null)
			{
				return;
			}
			m_Builder.Clear();
			foreach (string item in m_Committed)
			{
				m_Builder.Append(item);
				m_Builder.Append('\n');
			}
			m_Builder.Append(m_Current);
			m_TextDisplay.text = m_Builder.ToString();
		}

		private static string[] SplitLines(string content)
		{
			if (string.IsNullOrEmpty(content))
			{
				return new string[0];
			}
			return content.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
		}
	}
}
