using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Common.Utilities;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPCheatHCGTrackTool : MonoBehaviour
	{
		private enum Target
		{
			Main = 0,
			Secondary = 1
		}

		[Serializable]
		private class TrackRow
		{
			public bool Enabled = true;

			public string Animation;

			public bool Loop = true;
		}

		private class Picker
		{
			public string Title;

			public List<string> Options;

			public string Current;

			public Action<string> OnPick;

			public Vector2 Scroll;
		}

		private const float ReferenceHeight = 720f;

		private const float WindowWidth = 440f;

		private const int WindowId = 1212368724;

		private const float TrackRowHeight = 28f;

		private const float TrackListMaxHeight = 260f;

		private const string EmptyLabel = "（無）";

		private const string KeepSkinLabel = "（不更換）";

		private bool m_IsOpen;

		private bool m_IsCollapsed;

		private Rect m_WindowRect = new Rect(20f, 20f, 440f, 10f);

		private Target m_Target;

		private PPSpinePlayer m_BoundPlayer;

		private string m_Skin;

		private string m_MainAnimation;

		private bool m_MainLoop = true;

		private readonly List<TrackRow> m_Tracks = new List<TrackRow>();

		private bool m_RestartOnApply = true;

		private bool m_AutoApply;

		private float m_SecScale = 1f;

		private Vector2 m_SecOffset;

		private bool m_SecUseMask;

		private Rect m_SecMaskRect = new Rect(0f, 0f, 640f, 360f);

		private readonly Dictionary<string, string> m_FieldTexts = new Dictionary<string, string>();

		private string m_Message = string.Empty;

		private float m_MessageAt = float.NegativeInfinity;

		private Vector2 m_TrackScroll;

		private Picker m_Picker;

		private Canvas m_BlockerCanvas;

		private RectTransform m_BlockerRect;

		private GUIStyle m_LeftButtonStyle;

		private GUIStyle m_SelectedButtonStyle;

		private GUIStyle m_MessageStyle;

		public bool IsOpen => m_IsOpen;

		public void Toggle()
		{
			if (m_IsOpen)
			{
				Close();
			}
			else
			{
				Open();
			}
		}

		public void Open()
		{
			m_IsOpen = true;
			m_Picker = null;
			m_BoundPlayer = null;
			EnsureBlocker();
		}

		public void Close()
		{
			m_IsOpen = false;
			m_Picker = null;
			if (m_BlockerCanvas != null)
			{
				m_BlockerCanvas.gameObject.SetActive(value: false);
			}
		}

		private void OnDestroy()
		{
			if (m_BlockerCanvas != null)
			{
				UnityEngine.Object.Destroy(m_BlockerCanvas.gameObject);
			}
		}

		private PPSpinePlayer GetPlayer()
		{
			if (m_Target == Target.Secondary)
			{
				PPSecondaryCGView instance = Singleton<PPSecondaryCGView>.Instance;
				if (!(instance != null))
				{
					return null;
				}
				return instance.CurrentPlayer;
			}
			PPCharacterCGView instance2 = Singleton<PPCharacterCGView>.Instance;
			if (!(instance2 != null))
			{
				return null;
			}
			return instance2.CurrentPlayer;
		}

		private string GetTargetStatus()
		{
			if (m_Target == Target.Secondary)
			{
				PPSecondaryCGView instance = Singleton<PPSecondaryCGView>.Instance;
				if (instance == null)
				{
					return "場景裡沒有次要 HCG";
				}
				if (instance.CurrentPlayer == null)
				{
					return "次要 HCG 未顯示";
				}
				return instance.CurrentCGId ?? "";
			}
			PPCharacterCGView instance2 = Singleton<PPCharacterCGView>.Instance;
			if (instance2 == null)
			{
				return "場景裡沒有 HCG 畫面";
			}
			if (instance2.CurrentPlayer == null)
			{
				return "HCG 未顯示";
			}
			if (!instance2.IsShowing)
			{
				return instance2.CurrentCGId + "（已關閉，播放器保留中）";
			}
			return instance2.CurrentCGId;
		}

		private void ReadFromPlayer(PPSpinePlayer player)
		{
			m_BoundPlayer = player;
			m_Tracks.Clear();
			m_Picker = null;
			if (player == null)
			{
				return;
			}
			m_Skin = player.GetCurrentSkinName();
			if (m_Skin == "None")
			{
				m_Skin = null;
			}
			player.TryGetTrackState(0, out m_MainAnimation, out m_MainLoop);
			m_FieldTexts.Clear();
			PPSecondaryCGView instance = Singleton<PPSecondaryCGView>.Instance;
			if (m_Target == Target.Secondary && instance != null)
			{
				m_SecScale = instance.TargetScale;
				m_SecOffset = instance.TargetOffset;
				m_SecUseMask = instance.CurrentUseMask;
				m_SecMaskRect = instance.CurrentMaskRect;
			}
			for (int i = 1; i < player.TrackCount; i++)
			{
				bool flag = player.TryGetTrackState(i, out var animationName, out var loop);
				m_Tracks.Add(new TrackRow
				{
					Enabled = flag,
					Animation = animationName,
					Loop = (!flag || loop)
				});
			}
			while (m_Tracks.Count > 0)
			{
				List<TrackRow> tracks = m_Tracks;
				if (string.IsNullOrEmpty(tracks[tracks.Count - 1].Animation))
				{
					m_Tracks.RemoveAt(m_Tracks.Count - 1);
					continue;
				}
				break;
			}
		}

		private void Apply()
		{
			PPSpinePlayer player = GetPlayer();
			if (player == null)
			{
				SetMessage("沒有可套用的 HCG");
				return;
			}
			if (m_RestartOnApply)
			{
				player.RestartFromSetupPose();
			}
			if (!string.IsNullOrEmpty(m_Skin))
			{
				player.ApplySkin(m_Skin);
			}
			if (!string.IsNullOrEmpty(m_MainAnimation))
			{
				player.PlayMainAnimation(m_MainAnimation, m_MainLoop);
			}
			else
			{
				player.ClearTrackIfPlaying(0);
			}
			PPSpineTrackApplier.Apply(player, BuildTrackSettings());
			ApplySecondaryLayout();
			SetMessage("已套用");
		}

		private void ApplySecondaryLayout()
		{
			if (m_Target == Target.Secondary)
			{
				PPSecondaryCGView instance = Singleton<PPSecondaryCGView>.Instance;
				if (!(instance == null) && !(instance.CurrentPlayer == null))
				{
					instance.SetLayout(m_SecScale, m_SecOffset, new PPSecondaryCGMaskSetting
					{
						Enabled = m_SecUseMask,
						Rect = m_SecMaskRect
					});
				}
			}
		}

		private List<PPAnimationTrack> BuildTrackSettings()
		{
			List<PPAnimationTrack> list = new List<PPAnimationTrack>(m_Tracks.Count);
			foreach (TrackRow track in m_Tracks)
			{
				list.Add(new PPAnimationTrack
				{
					AnimationName = (track.Enabled ? track.Animation : null),
					IsLoop = track.Loop
				});
			}
			return list;
		}

		private void CopyToClipboard()
		{
			PPSpinePlayer player = GetPlayer();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("CGId: " + ((m_Target != Target.Main) ? Singleton<PPSecondaryCGView>.Instance?.CurrentCGId : Singleton<PPCharacterCGView>.Instance?.CurrentCGId));
			stringBuilder.AppendLine("Skin: " + (m_Skin ?? "（不更換）"));
			if (m_Target == Target.Secondary)
			{
				stringBuilder.AppendLine("Scale: " + F(m_SecScale) + "\u3000Offset: (" + F(m_SecOffset.x) + ", " + F(m_SecOffset.y) + ")");
				stringBuilder.AppendLine(m_SecUseMask ? ("遮罩: 開\u3000範圍 x=" + F(m_SecMaskRect.x) + " y=" + F(m_SecMaskRect.y) + " w=" + F(m_SecMaskRect.width) + " h=" + F(m_SecMaskRect.height)) : "遮罩: 關");
			}
			stringBuilder.AppendLine("主動畫: " + (m_MainAnimation ?? "（無）") + (m_MainLoop ? "（循環）" : ""));
			for (int i = 0; i < m_Tracks.Count; i++)
			{
				TrackRow trackRow = m_Tracks[i];
				string text;
				if (trackRow.Enabled)
				{
					text = (trackRow.Loop ? "（循環）" : "");
				}
				else
				{
					text = "（停用）";
				}
				stringBuilder.AppendLine(string.Format("疊加 {0}（Track {1}）: {2}{3}", i + 1, 1 + i, trackRow.Animation ?? "（無）", text));
			}
			GUIUtility.systemCopyBuffer = stringBuilder.ToString();
			SetMessage((player != null) ? "已複製到剪貼簿" : "已複製（目前沒有 HCG）");
		}

		private void MarkChanged()
		{
			if (m_AutoApply)
			{
				Apply();
			}
		}

		private void SetMessage(string message)
		{
			m_Message = message;
			m_MessageAt = Time.unscaledTime;
		}

		private void Update()
		{
			if (m_IsOpen)
			{
				PPSpinePlayer player = GetPlayer();
				if (player != m_BoundPlayer)
				{
					ReadFromPlayer(player);
				}
			}
		}

		private void OnGUI()
		{
			if (m_IsOpen)
			{
				EnsureStyles();
				float num = Mathf.Max(0.5f, (float)Screen.height / 720f);
				Matrix4x4 matrix = GUI.matrix;
				GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(num, num, 1f));
				m_WindowRect.height = 10f;
				m_WindowRect.width = 440f;
				m_WindowRect = GUILayout.Window(1212368724, m_WindowRect, DrawWindow, "HCG 軌道工具");
				float max = (float)Screen.width / num - 40f;
				float max2 = (float)Screen.height / num - 20f;
				m_WindowRect.x = Mathf.Clamp(m_WindowRect.x, 40f - m_WindowRect.width, max);
				m_WindowRect.y = Mathf.Clamp(m_WindowRect.y, 0f, max2);
				GUI.matrix = matrix;
				if (UnityEngine.Event.current.type == EventType.Repaint)
				{
					UpdateBlocker(num);
				}
			}
		}

		private void DrawWindow(int id)
		{
			if (UnityEngine.Event.current.type == EventType.Repaint)
			{
				Rect position = new Rect(0f, 0f, m_WindowRect.width, m_WindowRect.height);
				GUI.Box(position, GUIContent.none);
				GUI.Box(position, GUIContent.none);
			}
			using (new GUILayout.HorizontalScope())
			{
				GUILayout.FlexibleSpace();
				if (GUILayout.Button(m_IsCollapsed ? "展開" : "收合", GUILayout.Width(48f)))
				{
					m_IsCollapsed = !m_IsCollapsed;
				}
				if (GUILayout.Button("關閉", GUILayout.Width(48f)))
				{
					Close();
				}
			}
			if (!m_IsCollapsed && m_IsOpen)
			{
				if (m_Picker != null)
				{
					DrawPicker();
				}
				else
				{
					DrawEditor();
				}
			}
			GUI.DragWindow(new Rect(0f, 0f, 10000f, 20f));
		}

		private void DrawEditor()
		{
			using (new GUILayout.HorizontalScope())
			{
				GUILayout.Label("目標", GUILayout.Width(52f));
				Target target = (Target)GUILayout.Toolbar((int)m_Target, new string[2] { "主 HCG", "次要 HCG" });
				if (target != m_Target)
				{
					m_Target = target;
					ReadFromPlayer(GetPlayer());
				}
			}
			using (new GUILayout.HorizontalScope())
			{
				GUILayout.Label("CG", GUILayout.Width(52f));
				GUILayout.Label(GetTargetStatus());
			}
			PPSpinePlayer player = GetPlayer();
			if (player == null)
			{
				GUILayout.Label("等 HCG 顯示後會自動讀取目前狀態。");
				DrawMessage();
				return;
			}
			List<string> allAnimationNames = player.GetAllAnimationNames();
			if (GUILayout.Button("讀取目前播放狀態（放棄這裡的修改）"))
			{
				ReadFromPlayer(player);
				SetMessage("已讀取");
			}
			GUILayout.Space(4f);
			using (new GUILayout.HorizontalScope())
			{
				GUILayout.Label("Skin", GUILayout.Width(52f));
				if (GUILayout.Button(m_Skin ?? "（不更換）", m_LeftButtonStyle))
				{
					List<string> list = new List<string> { "（不更換）" };
					list.AddRange(player.SkinNames);
					OpenPicker("選擇 Skin", list, m_Skin ?? "（不更換）", (string value) =>
					{
						m_Skin = ((value == "（不更換）") ? null : value);
						MarkChanged();
					});
				}
			}
			using (new GUILayout.HorizontalScope())
			{
				GUILayout.Label("主動畫", GUILayout.Width(52f));
				if (GUILayout.Button(m_MainAnimation ?? "（無）", m_LeftButtonStyle))
				{
					OpenPicker("選擇主動畫（Track 0）", allAnimationNames, m_MainAnimation, (string value) =>
					{
						m_MainAnimation = value;
						MarkChanged();
					});
				}
				bool flag = StateToggle(m_MainLoop, "循環", "單次", 44f);
				if (flag != m_MainLoop)
				{
					m_MainLoop = flag;
					MarkChanged();
				}
			}
			GUILayout.Space(4f);
			GUILayout.Label($"疊加軌道（{m_Tracks.Count}）\u3000上面的軌道編號小，下面的蓋在上面");
			float height = Mathf.Min(260f, (float)m_Tracks.Count * 28f + 4f);
			m_TrackScroll = GUILayout.BeginScrollView(m_TrackScroll, GUILayout.Height(height));
			int num = -1;
			int num2 = -1;
			int num3 = -1;
			for (int num4 = 0; num4 < m_Tracks.Count; num4++)
			{
				TrackRow row = m_Tracks[num4];
				using (new GUILayout.HorizontalScope())
				{
					bool flag2 = StateToggle(row.Enabled, "開", "關", 28f);
					if (flag2 != row.Enabled)
					{
						row.Enabled = flag2;
						MarkChanged();
					}
					GUILayout.Label($"T{1 + num4}", GUILayout.Width(26f));
					Color color = GUI.color;
					if (!row.Enabled)
					{
						GUI.color = new Color(1f, 1f, 1f, 0.45f);
					}
					int num5 = num4;
					if (GUILayout.Button(row.Animation ?? "（無）", m_LeftButtonStyle))
					{
						OpenPicker($"選擇疊加動畫（Track {1 + num5}）", allAnimationNames, row.Animation, (string value) =>
						{
							row.Animation = value;
							MarkChanged();
						});
					}
					bool flag3 = StateToggle(row.Loop, "循環", "單次", 44f);
					if (flag3 != row.Loop)
					{
						row.Loop = flag3;
						MarkChanged();
					}
					GUI.color = color;
					GUI.enabled = num4 > 0;
					if (GUILayout.Button("▲", GUILayout.Width(24f)))
					{
						num = num4;
						num2 = num4 - 1;
					}
					GUI.enabled = num4 < m_Tracks.Count - 1;
					if (GUILayout.Button("▼", GUILayout.Width(24f)))
					{
						num = num4;
						num2 = num4 + 1;
					}
					GUI.enabled = true;
					if (GUILayout.Button("×", GUILayout.Width(24f)))
					{
						num3 = num4;
					}
				}
			}
			GUILayout.EndScrollView();
			if (num >= 0)
			{
				List<TrackRow> tracks = m_Tracks;
				int index = num;
				List<TrackRow> tracks2 = m_Tracks;
				int index2 = num2;
				TrackRow trackRow = m_Tracks[num2];
				TrackRow trackRow2 = m_Tracks[num];
				TrackRow trackRow3 = (tracks[index] = trackRow);
				trackRow3 = (tracks2[index2] = trackRow2);
				MarkChanged();
			}
			else if (num3 >= 0)
			{
				m_Tracks.RemoveAt(num3);
				MarkChanged();
			}
			if (GUILayout.Button("＋ 新增疊加軌道"))
			{
				TrackRow row2 = new TrackRow();
				m_Tracks.Add(row2);
				OpenPicker($"選擇疊加動畫（Track {1 + m_Tracks.Count - 1}）", allAnimationNames, null, (string value) =>
				{
					row2.Animation = value;
					MarkChanged();
				});
			}
			if (m_Target == Target.Secondary)
			{
				DrawSecondaryLayout();
			}
			GUILayout.Space(6f);
			using (new GUILayout.HorizontalScope())
			{
				m_RestartOnApply = StateToggle(m_RestartOnApply, "套用時全部從頭播：開", "套用時全部從頭播：關", 0f);
				m_AutoApply = StateToggle(m_AutoApply, "改了就自動套用：開", "改了就自動套用：關", 0f);
			}
			using (new GUILayout.HorizontalScope())
			{
				if (GUILayout.Button("刷新套用", GUILayout.Height(30f)))
				{
					Apply();
				}
				if (GUILayout.Button("複製設定", GUILayout.Height(30f), GUILayout.Width(90f)))
				{
					CopyToClipboard();
				}
			}
			DrawMessage();
		}

		private void DrawSecondaryLayout()
		{
			PPSecondaryCGView instance = Singleton<PPSecondaryCGView>.Instance;
			GUILayout.Space(4f);
			GUILayout.Label("次要 HCG 版面（同節點欄位；數字改了立即套用）");
			bool flag = false;
			using (new GUILayout.HorizontalScope())
			{
				GUILayout.Label("Scale", GUILayout.Width(40f));
				flag |= FloatField("scale", ref m_SecScale, 52f);
				GUILayout.Label("Offset X", GUILayout.Width(56f));
				flag |= FloatField("offx", ref m_SecOffset.x, 52f);
				GUILayout.Label("Y", GUILayout.Width(14f));
				flag |= FloatField("offy", ref m_SecOffset.y, 52f);
				GUILayout.FlexibleSpace();
				if (instance != null)
				{
					bool flag2 = StateToggle(instance.IsVisible, "顯示", "隱藏", 56f);
					if (flag2 != instance.IsVisible)
					{
						instance.SetVisible(flag2);
					}
				}
			}
			using (new GUILayout.HorizontalScope())
			{
				GUI.enabled = instance != null && instance.SupportsMask;
				bool flag3 = StateToggle(m_SecUseMask, "遮罩：開", "遮罩：關", 70f);
				if (flag3 != m_SecUseMask)
				{
					m_SecUseMask = flag3;
					flag = true;
				}
				GUI.enabled = true;
				float value = m_SecMaskRect.x;
				float value2 = m_SecMaskRect.y;
				float value3 = m_SecMaskRect.width;
				float value4 = m_SecMaskRect.height;
				GUILayout.Label("x", GUILayout.Width(10f));
				flag |= FloatField("mx", ref value, 44f);
				GUILayout.Label("y", GUILayout.Width(10f));
				flag |= FloatField("my", ref value2, 44f);
				GUILayout.Label("寬", GUILayout.Width(16f));
				flag |= FloatField("mw", ref value3, 44f);
				GUILayout.Label("高", GUILayout.Width(16f));
				flag |= FloatField("mh", ref value4, 44f);
				m_SecMaskRect = new Rect(value, value2, Mathf.Max(1f, value3), Mathf.Max(1f, value4));
			}
			if (instance != null && !instance.SupportsMask)
			{
				GUILayout.Label("cg-view 沒有接遮罩（m_Mask），遮罩無效");
			}
			if (flag)
			{
				ApplySecondaryLayout();
			}
		}

		private bool FloatField(string key, ref float value, float width)
		{
			if (!m_FieldTexts.TryGetValue(key, out var value2))
			{
				value2 = F(value);
			}
			string text = GUILayout.TextField(value2, GUILayout.Width(width));
			if (text == value2)
			{
				return false;
			}
			m_FieldTexts[key] = text;
			if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				return false;
			}
			if (Mathf.Approximately(result, value))
			{
				return false;
			}
			value = result;
			return true;
		}

		private static string F(float value)
		{
			return value.ToString("0.###", CultureInfo.InvariantCulture);
		}

		private void DrawPicker()
		{
			GUILayout.Label(m_Picker.Title);
			m_Picker.Scroll = GUILayout.BeginScrollView(m_Picker.Scroll, GUILayout.Height(380f));
			string obj = null;
			bool flag = false;
			foreach (string option in m_Picker.Options)
			{
				GUIStyle style = ((option == m_Picker.Current) ? m_SelectedButtonStyle : m_LeftButtonStyle);
				if (GUILayout.Button(option, style))
				{
					obj = option;
					flag = true;
				}
			}
			GUILayout.EndScrollView();
			if (GUILayout.Button("取消"))
			{
				m_Picker = null;
			}
			if (flag)
			{
				Action<string> onPick = m_Picker.OnPick;
				m_Picker = null;
				onPick?.Invoke(obj);
			}
		}

		private static bool StateToggle(bool value, string onText, string offText, float width)
		{
			Color backgroundColor = GUI.backgroundColor;
			GUI.backgroundColor = (value ? new Color(0.35f, 0.9f, 0.45f) : new Color(0.55f, 0.55f, 0.55f));
			bool flag = ((width > 0f) ? GUILayout.Button(value ? onText : offText, GUILayout.Width(width)) : GUILayout.Button(value ? onText : offText));
			GUI.backgroundColor = backgroundColor;
			if (!flag)
			{
				return value;
			}
			return !value;
		}

		private void OpenPicker(string title, List<string> options, string current, Action<string> onPick)
		{
			m_Picker = new Picker
			{
				Title = title,
				Options = options,
				Current = current,
				OnPick = onPick
			};
		}

		private void DrawMessage()
		{
			if (!string.IsNullOrEmpty(m_Message) && !(Time.unscaledTime - m_MessageAt > 2.5f))
			{
				GUILayout.Label(m_Message, m_MessageStyle);
			}
		}

		private void EnsureStyles()
		{
			if (m_LeftButtonStyle == null)
			{
				m_LeftButtonStyle = new GUIStyle(GUI.skin.button)
				{
					alignment = TextAnchor.MiddleLeft,
					clipping = TextClipping.Clip
				};
				m_SelectedButtonStyle = new GUIStyle(m_LeftButtonStyle)
				{
					fontStyle = FontStyle.Bold
				};
				m_SelectedButtonStyle.normal.textColor = new Color(1f, 0.85f, 0.3f);
				m_SelectedButtonStyle.hover.textColor = new Color(1f, 0.85f, 0.3f);
				m_MessageStyle = new GUIStyle(GUI.skin.label);
				m_MessageStyle.normal.textColor = new Color(1f, 0.85f, 0.3f);
			}
		}

		private void EnsureBlocker()
		{
			if (m_BlockerCanvas == null)
			{
				GameObject gameObject = new GameObject("hcg-track-tool-blocker", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
				m_BlockerCanvas = gameObject.GetComponent<Canvas>();
				m_BlockerCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
				m_BlockerCanvas.sortingOrder = 32000;
				GameObject gameObject2 = new GameObject("blocker", typeof(RectTransform), typeof(Image));
				gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
				Image component = gameObject2.GetComponent<Image>();
				component.color = new Color(0f, 0f, 0f, 0f);
				component.raycastTarget = true;
				m_BlockerRect = (RectTransform)gameObject2.transform;
				m_BlockerRect.anchorMin = Vector2.zero;
				m_BlockerRect.anchorMax = Vector2.zero;
				m_BlockerRect.pivot = Vector2.zero;
			}
			m_BlockerCanvas.gameObject.SetActive(value: true);
		}

		private void UpdateBlocker(float scale)
		{
			if (!(m_BlockerRect == null))
			{
				float num = ((m_BlockerCanvas.scaleFactor > 0f) ? m_BlockerCanvas.scaleFactor : 1f);
				float x = m_WindowRect.x * scale;
				float num2 = m_WindowRect.y * scale;
				float x2 = m_WindowRect.width * scale;
				float num3 = m_WindowRect.height * scale;
				m_BlockerRect.anchoredPosition = new Vector2(x, (float)Screen.height - num2 - num3) / num;
				m_BlockerRect.sizeDelta = new Vector2(x2, num3) / num;
			}
		}
	}
}
