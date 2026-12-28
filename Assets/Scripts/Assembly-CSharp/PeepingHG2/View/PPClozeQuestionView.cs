using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Cysharp.Threading.Tasks;
using PeepingHG2.Keyword;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPClozeQuestionView : MonoBehaviour
	{
		private class BlankState
		{
			public string Keyword;

			public bool IsCorrect;

			public int FillOrder;
		}

		private static readonly Regex BlankTokenRegex = new Regex("\\[\\[(\\d+)\\]\\]", RegexOptions.Compiled);

		[Header("UI")]
		[SerializeField]
		private PPClozeBlankText m_ClozeText;

		[Tooltip("（選填）填充題專用的調查視窗 Prefab Variant（客製化大小 / 位置），未指定則用預設調查視窗")]
		[SerializeField]
		private GameObject m_InvestigationMenuOverride;

		[Header("顏色（可在 Editor 調整）")]
		[Tooltip("空格未填入時的顏色")]
		[SerializeField]
		private Color m_EmptyColor = new Color(0.6f, 0.6f, 0.6f, 1f);

		[Tooltip("填入錯誤 / 尚未完成時的顏色")]
		[SerializeField]
		private Color m_FilledWrongColor = Color.red;

		[Tooltip("填入正確時的顏色")]
		[SerializeField]
		private Color m_CorrectColor = Color.black;

		[Header("空格顯示")]
		[Tooltip("空格未填入時顯示的占位文字")]
		[SerializeField]
		private string m_EmptyPlaceholder = "\uff3f\uff3f\uff3f";

		[Header("滑鼠 hover")]
		[Tooltip("滑鼠停在空格時的 highlight 顏色")]
		[SerializeField]
		private Color m_HoverColor = new Color(0.28f, 0.59f, 0.75f, 1f);

		[Tooltip("hover 時是否在文字下加底線")]
		[SerializeField]
		private bool m_UnderlineOnHover = true;

		[Tooltip("hover 任一空格時，是否讓本題所有空格一起 highlight（關閉則只 highlight 停到的那一格）")]
		[SerializeField]
		private bool m_HighlightAllBlanksOnHover;

		[Header("成功特效（整題答對時的金色掃光）")]
		[SerializeField]
		private Color m_SuccessShineColor = new Color(1f, 0.85f, 0.3f, 1f);

		[Tooltip("掃光總時長（秒）")]
		[SerializeField]
		private float m_SuccessEffectDuration = 2f;

		[Tooltip("掃光亮帶寬度（相對句子寬度 0~1，越小越銳利）")]
		[SerializeField]
		[Range(0.05f, 1f)]
		private float m_SuccessEffectBandWidth = 0.25f;

		private PPClozeQuestionMeta m_Question;

		private string m_Template;

		private readonly List<BlankState> m_Blanks = new List<BlankState>();

		private int m_FillCounter;

		private bool m_IsCompleted;

		private int m_HoveredBlankIndex = -1;

		public PPClozeQuestionMeta Question => m_Question;

		public bool IsCompleted => m_IsCompleted;

		public event Action<PPClozeQuestionMeta> OnSolved;

		public event Action<PPClozeQuestionMeta> OnCompleted;

		public event Action<PPClozeQuestionView> OnSuccessEffectStarted;

		public event Action<PPClozeQuestionView> OnSuccessEffectFinished;

		public event Action<PPClozeQuestionView> OnFilledWrong;

		public event Action<PPClozeQuestionMeta, int, string> OnBlankLocked;

		public void Setup(PPClozeQuestionMeta question)
		{
			m_Question = question;
			m_IsCompleted = false;
			m_Blanks.Clear();
			m_FillCounter = 0;
			m_Template = PPExtension.GetLocalizedText("Web", question.SentenceKey);
			int num = 0;
			foreach (Match item in BlankTokenRegex.Matches(m_Template))
			{
				int num2 = int.Parse(item.Groups[1].Value);
				num = Mathf.Max(num, num2 + 1);
			}
			for (int i = 0; i < num; i++)
			{
				m_Blanks.Add(new BlankState());
			}
			m_HoveredBlankIndex = -1;
			if (m_ClozeText != null)
			{
				m_ClozeText.OnBlankClicked -= HandleBlankClicked;
				m_ClozeText.OnBlankClicked += HandleBlankClicked;
				m_ClozeText.OnHoverBlankChanged -= HandleHoverChanged;
				m_ClozeText.OnHoverBlankChanged += HandleHoverChanged;
			}
			RestoreSavedBlanks();
			if (PPClozeNoteProgress.IsQuestionCompleted(question.SentenceKey))
			{
				PrefillAsCompleted();
				return;
			}
			if (AreAllBlanksCorrect())
			{
				ClearBlank(m_Blanks[m_Blanks.Count - 1]);
			}
			Rebuild();
		}

		private void RestoreSavedBlanks()
		{
			for (int i = 0; i < m_Blanks.Count; i++)
			{
				string blankAnswer = PPClozeNoteProgress.GetBlankAnswer(m_Question.SentenceKey, i);
				if (!string.IsNullOrEmpty(blankAnswer))
				{
					m_Blanks[i].Keyword = blankAnswer;
					m_Blanks[i].FillOrder = ++m_FillCounter;
				}
			}
			for (int j = 0; j < m_Blanks.Count; j++)
			{
				if (!string.IsNullOrEmpty(m_Blanks[j].Keyword))
				{
					RecalculateCorrectness(j);
				}
			}
			foreach (BlankState blank in m_Blanks)
			{
				if (!blank.IsCorrect)
				{
					ClearBlank(blank);
				}
			}
		}

		private static void ClearBlank(BlankState blank)
		{
			blank.Keyword = null;
			blank.IsCorrect = false;
			blank.FillOrder = 0;
		}

		private void PrefillAsCompleted()
		{
			if (!AreAllBlanksCorrect())
			{
				for (int i = 0; i < m_Blanks.Count; i++)
				{
					if (i < m_Question.AnswerKeywords.Count)
					{
						m_Blanks[i].Keyword = m_Question.AnswerKeywords[i];
						m_Blanks[i].IsCorrect = true;
					}
				}
			}
			m_IsCompleted = true;
			Rebuild();
		}

		private bool IsBlankLocked(int blankIndex)
		{
			if (blankIndex >= 0 && blankIndex < m_Blanks.Count)
			{
				return m_Blanks[blankIndex].IsCorrect;
			}
			return false;
		}

		private void OnDestroy()
		{
			if (m_ClozeText != null)
			{
				m_ClozeText.OnBlankClicked -= HandleBlankClicked;
				m_ClozeText.OnHoverBlankChanged -= HandleHoverChanged;
			}
		}

		private void HandleHoverChanged(int blankIndex)
		{
			if (m_IsCompleted)
			{
				blankIndex = -1;
			}
			if (blankIndex != m_HoveredBlankIndex)
			{
				m_HoveredBlankIndex = blankIndex;
				Rebuild();
			}
		}

		private void HandleBlankClicked(int blankIndex)
		{
			if (!m_IsCompleted && blankIndex >= 0 && blankIndex < m_Blanks.Count && !IsBlankLocked(blankIndex))
			{
				PPMenu.Instance.ShowInvestigationMenu((string selectedKeyword) =>
				{
					Fill(blankIndex, selectedKeyword);
				}, null, m_InvestigationMenuOverride);
			}
		}

		private void Fill(int blankIndex, string keyword)
		{
			if (!m_IsCompleted && blankIndex >= 0 && blankIndex < m_Blanks.Count && !IsBlankLocked(blankIndex))
			{
				BlankState blankState = m_Blanks[blankIndex];
				blankState.Keyword = keyword;
				blankState.FillOrder = ++m_FillCounter;
				RecalculateCorrectness(blankIndex);
				Rebuild();
				if (blankState.IsCorrect)
				{
					OnBlankLocked?.Invoke(m_Question, blankIndex, keyword);
				}
				else
				{
					OnFilledWrong?.Invoke(this);
				}
				if (AreAllBlanksCorrect())
				{
					CompleteQuestion();
				}
			}
		}

		private void RecalculateCorrectness(int blankIndex)
		{
			BlankState blankState = m_Blanks[blankIndex];
			if (m_Question == null)
			{
				blankState.IsCorrect = false;
				return;
			}
			int answerGroup = m_Question.GetAnswerGroup(blankIndex);
			if (answerGroup <= 0)
			{
				blankState.IsCorrect = m_Question.IsAcceptable(blankIndex, blankState.Keyword);
				return;
			}
			List<int> list = new List<int>();
			for (int i = 0; i < m_Blanks.Count; i++)
			{
				if (m_Question.GetAnswerGroup(i) == answerGroup)
				{
					list.Add(i);
				}
			}
			list.Sort((int a, int b) => m_Blanks[a].FillOrder.CompareTo(m_Blanks[b].FillOrder));
			List<(int, string)> list2 = new List<(int, string)>();
			foreach (int item in list)
			{
				if (!string.IsNullOrEmpty(m_Blanks[item].Keyword))
				{
					list2.Add((item, m_Blanks[item].Keyword));
				}
			}
			HashSet<int> hashSet = m_Question.MatchSwapGroup(answerGroup, list2);
			foreach (int item2 in list)
			{
				m_Blanks[item2].IsCorrect = hashSet.Contains(item2);
			}
		}

		private bool AreAllBlanksCorrect()
		{
			if (m_Blanks.Count == 0)
			{
				return false;
			}
			foreach (BlankState blank in m_Blanks)
			{
				if (!blank.IsCorrect)
				{
					return false;
				}
			}
			return true;
		}

		private void Rebuild()
		{
			if (!(m_ClozeText == null))
			{
				string text = BlankTokenRegex.Replace(m_Template, (Match match) =>
				{
					int index = int.Parse(match.Groups[1].Value);
					return BuildBlankMarkup(index);
				});
				m_ClozeText.Text.text = text;
			}
		}

		private string BuildBlankMarkup(int index)
		{
			string value;
			Color color;
			if (index < 0 || index >= m_Blanks.Count || string.IsNullOrEmpty(m_Blanks[index].Keyword))
			{
				value = m_EmptyPlaceholder;
				color = m_EmptyColor;
			}
			else
			{
				BlankState blankState = m_Blanks[index];
				value = PPExtension.GetLocalizedText("ClozeNote", blankState.Keyword);
				if (string.IsNullOrEmpty(value))
				{
					value = GetKeywordFallbackText(blankState.Keyword);
				}
				color = (blankState.IsCorrect ? m_CorrectColor : m_FilledWrongColor);
			}
			bool flag = IsBlankHighlighted(index);
			if (flag)
			{
				color = m_HoverColor;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<link=\"").Append(index).Append("\">");
			stringBuilder.Append("<color=#").Append(ColorUtility.ToHtmlStringRGBA(color)).Append('>');
			if (flag && m_UnderlineOnHover)
			{
				stringBuilder.Append("<u>");
			}
			stringBuilder.Append(value);
			if (flag && m_UnderlineOnHover)
			{
				stringBuilder.Append("</u>");
			}
			stringBuilder.Append("</color></link>");
			return stringBuilder.ToString();
		}

		private static string GetKeywordFallbackText(string keywordId)
		{
			string text = KeywordCollectUtil.StripRichTextTags(PPExtension.GetKeywordHighlightText(keywordId));
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return keywordId;
		}

		private bool IsBlankHighlighted(int index)
		{
			if (m_HoveredBlankIndex < 0)
			{
				return false;
			}
			if (IsBlankLocked(index))
			{
				return false;
			}
			if (!m_HighlightAllBlanksOnHover)
			{
				return index == m_HoveredBlankIndex;
			}
			return true;
		}

		private void CompleteQuestion()
		{
			if (!m_IsCompleted)
			{
				m_IsCompleted = true;
				m_HoveredBlankIndex = -1;
				Rebuild();
				OnSolved?.Invoke(m_Question);
				PlaySuccessFlow().Forget();
			}
		}

		private async UniTaskVoid PlaySuccessFlow()
		{
			OnSuccessEffectStarted?.Invoke(this);
			try
			{
				await PlayShineSweepAsync(this.GetCancellationTokenOnDestroy());
			}
			finally
			{
				OnSuccessEffectFinished?.Invoke(this);
			}
			OnCompleted?.Invoke(m_Question);
		}

		private async UniTask PlayShineSweepAsync(CancellationToken token)
		{
			TMP_Text tmp = ((m_ClozeText != null) ? m_ClozeText.Text : null);
			if (tmp == null)
			{
				return;
			}
			tmp.ForceMeshUpdate();
			TMP_TextInfo textInfo = tmp.textInfo;
			Color32[][] original = new Color32[textInfo.meshInfo.Length][];
			for (int i = 0; i < textInfo.meshInfo.Length; i++)
			{
				original[i] = (Color32[])textInfo.meshInfo[i].colors32.Clone();
			}
			float minX = float.MaxValue;
			float maxX = float.MinValue;
			for (int j = 0; j < textInfo.characterCount; j++)
			{
				TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[j];
				if (tMP_CharacterInfo.isVisible)
				{
					minX = Mathf.Min(minX, tMP_CharacterInfo.bottomLeft.x);
					maxX = Mathf.Max(maxX, tMP_CharacterInfo.topRight.x);
				}
			}
			if (maxX <= minX)
			{
				return;
			}
			float band = Mathf.Max(0.0001f, m_SuccessEffectBandWidth);
			float elapsed = 0f;
			while (elapsed < m_SuccessEffectDuration)
			{
				elapsed += Time.deltaTime;
				float t = Mathf.Clamp01(elapsed / m_SuccessEffectDuration);
				float num = Mathf.Lerp(0f - band, 1f + band, t);
				for (int k = 0; k < textInfo.characterCount; k++)
				{
					TMP_CharacterInfo tMP_CharacterInfo2 = textInfo.characterInfo[k];
					if (tMP_CharacterInfo2.isVisible)
					{
						int materialReferenceIndex = tMP_CharacterInfo2.materialReferenceIndex;
						int vertexIndex = tMP_CharacterInfo2.vertexIndex;
						float num2 = ((tMP_CharacterInfo2.bottomLeft.x + tMP_CharacterInfo2.topRight.x) * 0.5f - minX) / (maxX - minX);
						float num3 = Mathf.Clamp01(1f - Mathf.Abs(num2 - num) / band);
						num3 = num3 * num3 * (3f - 2f * num3);
						Color32[] colors = textInfo.meshInfo[materialReferenceIndex].colors32;
						for (int l = 0; l < 4; l++)
						{
							Color a = original[materialReferenceIndex][vertexIndex + l];
							colors[vertexIndex + l] = Color.Lerp(a, m_SuccessShineColor, num3);
						}
					}
				}
				tmp.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
				await UniTask.Yield(PlayerLoopTiming.Update, token);
			}
			for (int m = 0; m < textInfo.meshInfo.Length; m++)
			{
				original[m].CopyTo(textInfo.meshInfo[m].colors32, 0);
			}
			tmp.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
		}
	}
}
