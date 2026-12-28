using System;
using System.Collections.Generic;
using R3;
using R3.Triggers;
using TMPro;
using UnityEngine;

namespace LuXuan.UI
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class TMP_LinkShower : MonoBehaviour
	{
		public enum ColorUpdate
		{
			OnUpdate = 0,
			OnLateUpdate = 1,
			Script = 2
		}

		public enum FlowEffectMode
		{
			Default = 0,
			On = 1,
			Off = 2
		}

		[Tooltip("在 Start 後就開始更新顏色至 Link。")]
		[SerializeField]
		private bool _updateColorOnStart = true;

		[Tooltip("更新顏色的時機。")]
		[SerializeField]
		private ColorUpdate _colorUpdate;

		[Tooltip("閒置時 Link 的顏色。")]
		[SerializeField]
		private Color32 _linkColor_Idle = new Color(0.37f, 0.78f, 1f, 1f);

		[Tooltip("流光效果。Default＝跟隨全域設定（關鍵字收集器讀 game_design_config 的「關鍵字提示色」，其他元件不流光）；On／Off＝這個元件強制開／關。")]
		[SerializeField]
		private FlowEffectMode _flowEffectMode;

		private Color32 _linkColor_Origin = Color.white;

		private readonly List<TMP_LinkInfo> _currentLinkInfos = new List<TMP_LinkInfo>();

		private readonly List<string> _currentLinkIds = new List<string>();

		private int _lastLinkCount;

		private int _lastCharacterCount;

		private TMP_TextInfo _cTextInfo;

		private TMP_LinkInfo _cLinkInfo;

		private TMP_CharacterInfo _cCharacterInfo;

		private Color32[] _cVertexColors = new Color32[0];

		private TMP_Text _tmpText;

		private bool _isApplyingInPreRender;

		public bool UpdateColorOnStart
		{
			get
			{
				return _updateColorOnStart;
			}
			set
			{
				_updateColorOnStart = value;
			}
		}

		public Color32 LinkColor_Idle
		{
			get
			{
				return _linkColor_Idle;
			}
			set
			{
				_linkColor_Idle = value;
			}
		}

		public Color32 LinkColor_Origin => _linkColor_Origin;

		public FlowEffectMode FlowMode
		{
			get
			{
				return _flowEffectMode;
			}
			set
			{
				_flowEffectMode = value;
			}
		}

		protected virtual TMP_LinkFlowSettings LinkStyleSettings => null;

		public bool IsFlowEffectEnabled
		{
			get
			{
				if (_flowEffectMode == FlowEffectMode.On)
				{
					return true;
				}
				if (_flowEffectMode == FlowEffectMode.Off)
				{
					return false;
				}
				return LinkStyleSettings?.EnableFlow ?? false;
			}
		}

		public Color32 EffectiveIdleColor => LinkStyleSettings?.ResolveIdleColor(_linkColor_Idle) ?? _linkColor_Idle;

		public bool IsUpdatingColor { get; private set; }

		public TMP_Text TMPText
		{
			get
			{
				if (_tmpText == null)
				{
					_tmpText = GetComponent<TMP_Text>();
				}
				return _tmpText;
			}
		}

		protected virtual void Awake()
		{
			_linkColor_Origin = TMPText.color;
			TMPText.OnPreRenderText += OnTextPreRender;
		}

		protected virtual void OnDestroy()
		{
			if (_tmpText != null)
			{
				_tmpText.OnPreRenderText -= OnTextPreRender;
			}
		}

		private void OnTextPreRender(TMP_TextInfo textInfo)
		{
			if (!IsUpdatingColor || !isActiveAndEnabled)
			{
				return;
			}
			_isApplyingInPreRender = true;
			try
			{
				UpdateDectectingLinkChanged();
				UpdateColor();
			}
			finally
			{
				_isApplyingInPreRender = false;
			}
		}

		protected virtual void Start()
		{
			this.UpdateAsObservable().Subscribe((Unit _) =>
			{
				OnUpdate();
			});
			this.LateUpdateAsObservable().Subscribe((Unit _) =>
			{
				OnLateUpdate();
			});
			if (UpdateColorOnStart)
			{
				StartUpdateColor();
			}
		}

		protected virtual void OnDisable()
		{
			ResetLinkCaches();
		}

		protected virtual void OnUpdate()
		{
			UpdateDectectingLinkChanged();
			if (_colorUpdate == ColorUpdate.OnUpdate)
			{
				UpdateColor();
			}
		}

		private void OnLateUpdate()
		{
			if (_colorUpdate == ColorUpdate.OnLateUpdate)
			{
				UpdateColor();
			}
		}

		protected virtual void UpdateColor()
		{
			if (IsUpdatingColor)
			{
				UpdateAllLinkColor();
			}
		}

		public void StartUpdateColor()
		{
			if (!IsUpdatingColor)
			{
				IsUpdatingColor = true;
				UpdateDectectingLinkChanged();
				UpdateAllLinkColor();
			}
		}

		public void StopUpdateColor()
		{
			if (IsUpdatingColor)
			{
				IsUpdatingColor = false;
			}
		}

		public void UpdateDectectingLinkChanged()
		{
			if (TMPText.textInfo != null && (_lastLinkCount != TMPText.textInfo.linkCount || _lastCharacterCount != TMPText.textInfo.characterCount))
			{
				_lastLinkCount = TMPText.textInfo.linkCount;
				_lastCharacterCount = TMPText.textInfo.characterCount;
				_currentLinkInfos.Clear();
				for (int i = 0; i < TMPText.textInfo.linkCount; i++)
				{
					_currentLinkInfos.Add(TMPText.textInfo.linkInfo[i]);
				}
				_currentLinkIds.Clear();
				for (int j = 0; j < _currentLinkInfos.Count; j++)
				{
					_currentLinkIds.Add(_currentLinkInfos[j].GetLinkID());
				}
			}
		}

		public void ResetLinkCaches()
		{
			_currentLinkInfos.Clear();
			_currentLinkIds.Clear();
			_lastLinkCount = 0;
			_lastCharacterCount = 0;
		}

		public TMP_LinkInfo GetCurrentLinkInfo(int linkIndex)
		{
			if (linkIndex < 0 || linkIndex >= _currentLinkInfos.Count)
			{
				return default;
			}
			return _currentLinkInfos[linkIndex];
		}

		public TMP_LinkInfo[] GetAllCurrentLinkInfo()
		{
			return _currentLinkInfos.ToArray();
		}

		public string GetCurrentLinkID(int linkIndex)
		{
			if (linkIndex < 0 || linkIndex >= _currentLinkIds.Count)
			{
				return string.Empty;
			}
			return _currentLinkIds[linkIndex];
		}

		public void UpdateAllLinkColor()
		{
			if (TMPText.textInfo == null)
			{
				return;
			}
			bool isFlowEffectEnabled = IsFlowEffectEnabled;
			Color32 effectiveIdleColor = EffectiveIdleColor;
			TMP_LinkFlowSettings settings = LinkStyleSettings ?? TMP_LinkFlowSettings.Fallback;
			for (int i = 0; i < TMPText.textInfo.linkCount; i++)
			{
				if (!IsLinkShowable(i))
				{
					SetLinkToColor(i, LinkColor_Origin);
				}
				else if (isFlowEffectEnabled)
				{
					SetLinkToFlowColor(i, effectiveIdleColor, settings);
				}
				else
				{
					SetLinkToColor(i, effectiveIdleColor);
				}
			}
		}

		protected virtual bool IsLinkShowable(int linkIndex)
		{
			return true;
		}

		protected void SetLinkToColor(int linkIndex, Color32 color)
		{
			_cTextInfo = TMPText.textInfo;
			_cLinkInfo = _cTextInfo.linkInfo[linkIndex];
			for (int i = 0; i < _cLinkInfo.linkTextLength; i++)
			{
				_cCharacterInfo = _cTextInfo.characterInfo[_cLinkInfo.linkTextfirstCharacterIndex + i];
				_cVertexColors = _cTextInfo.meshInfo[_cCharacterInfo.materialReferenceIndex].colors32;
				if (_cCharacterInfo.isVisible)
				{
					int vertexIndex = _cCharacterInfo.vertexIndex;
					_cVertexColors[vertexIndex] = color;
					_cVertexColors[vertexIndex + 1] = color;
					_cVertexColors[vertexIndex + 2] = color;
					_cVertexColors[vertexIndex + 3] = color;
				}
			}
			if (!_isApplyingInPreRender)
			{
				TMPText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
			}
		}

		protected void SetLinkToFlowColor(int linkIndex, Color32 idleColor, TMP_LinkFlowSettings settings)
		{
			_cTextInfo = TMPText.textInfo;
			_cLinkInfo = _cTextInfo.linkInfo[linkIndex];
			float num = ((TMPText.fontSize > 0f) ? TMPText.fontSize : 1f);
			float num2 = Mathf.Max(0.5f, settings.BandSpacing) * num;
			float num3 = Mathf.Max(0.05f, settings.BandWidth * 0.5f) * num;
			float slant = settings.Slant;
			float bandStrength = settings.BandStrength;
			Color32 highlightColor = settings.HighlightColor;
			float unscaledTime = Time.unscaledTime;
			float num4 = unscaledTime * settings.Speed * num;
			float num5 = settings.PulseStrength * (0.5f - 0.5f * Mathf.Cos(unscaledTime * settings.PulseFrequency * MathF.PI * 2f));
			for (int i = 0; i < _cLinkInfo.linkTextLength; i++)
			{
				_cCharacterInfo = _cTextInfo.characterInfo[_cLinkInfo.linkTextfirstCharacterIndex + i];
				if (_cCharacterInfo.isVisible)
				{
					TMP_MeshInfo tMP_MeshInfo = _cTextInfo.meshInfo[_cCharacterInfo.materialReferenceIndex];
					_cVertexColors = tMP_MeshInfo.colors32;
					Vector3[] vertices = tMP_MeshInfo.vertices;
					int vertexIndex = _cCharacterInfo.vertexIndex;
					for (int j = 0; j < 4; j++)
					{
						Vector3 vector = vertices[vertexIndex + j];
						float num6 = Mathf.Abs(Mathf.Repeat(vector.x + vector.y * slant - num4, num2) - num2 * 0.5f);
						float num7 = Mathf.Clamp01(1f - num6 / num3);
						num7 = num7 * num7 * (3f - 2f * num7) * bandStrength;
						float t = 1f - (1f - num7) * (1f - num5);
						_cVertexColors[vertexIndex + j] = Color32.Lerp(idleColor, highlightColor, t);
					}
				}
			}
			if (!_isApplyingInPreRender)
			{
				TMPText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
			}
		}
	}
}
