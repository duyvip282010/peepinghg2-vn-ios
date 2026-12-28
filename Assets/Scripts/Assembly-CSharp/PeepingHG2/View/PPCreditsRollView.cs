using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using LuXuan.SceneManagement;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPCreditsRollView : MonoBehaviour
	{
		[Header("資料")]
		[SerializeField]
		private PPCreditsMeta m_Meta;

		[Header("生成")]
		[Tooltip("列的父物件。需掛 VerticalLayoutGroup + ContentSizeFitter（Vertical: Preferred），\nanchor 設為貼齊 viewport 頂端、pivot (0.5, 1)")]
		[SerializeField]
		private RectTransform m_Content;

		[Tooltip("可視範圍。不指定就用 Content 的父物件")]
		[SerializeField]
		private RectTransform m_Viewport;

		[Tooltip("標題列 prefab（大字置中）")]
		[SerializeField]
		private PPCreditsRowView m_HeaderRowPrefab;

		[Tooltip("職稱列 prefab（中線雙欄、強調色）")]
		[SerializeField]
		private PPCreditsRowView m_RoleRowPrefab;

		[Tooltip("名單列 prefab（中線雙欄）")]
		[SerializeField]
		private PPCreditsRowView m_NameRowPrefab;

		[Tooltip("圖片列 prefab。根物件需有 Image（preserveAspect）與 LayoutElement")]
		[SerializeField]
		private GameObject m_ImageRowPrefab;

		[Header("捲動")]
		[Tooltip("基礎捲速（px/秒）")]
		[SerializeField]
		private float m_ScrollSpeed = 70f;

		[Tooltip("長按加速倍率")]
		[SerializeField]
		private float m_FastForwardMultiplier = 7f;

		[Tooltip("內容完全捲出畫面後，停留幾秒才自動回主選單")]
		[SerializeField]
		private float m_EndHoldDuration = 1f;

		[Header("互動")]
		[SerializeField]
		private Button m_ExitButton;

		[SerializeField]
		private PPHoldToFastForwardView m_FastForwardView;

		[Tooltip("背景立繪輪播。沒有指定就不播")]
		[SerializeField]
		private PPCreditsPortraitShowcaseView m_ShowcaseView;

		private ISceneBuilder m_SceneBuilder;

		private ISceneService m_SceneService;

		private float m_ContentHeight;

		private float m_ViewportHeight;

		private float m_ScrollY;

		private float m_EndTimer;

		private bool m_IsInitialized;

		private bool m_IsLeaving;

		private readonly Dictionary<int, RectTransform> m_SpawnedRowRects = new Dictionary<int, RectTransform>();

		private readonly Dictionary<int, float> m_RowTriggers = new Dictionary<int, float>();

		public static PPCreditsRollView Instance { get; private set; }

		private void Awake()
		{
			Instance = this;
			if (m_ExitButton != null)
			{
				m_ExitButton.onClick.AddListener(GoToMainMenu);
			}
		}

		private void OnDestroy()
		{
			if (Instance == this)
			{
				Instance = null;
			}
			if (m_ExitButton != null)
			{
				m_ExitButton.onClick.RemoveListener(GoToMainMenu);
			}
		}

		public void Initialize(ISceneBuilder sceneBuilder, ISceneService sceneService)
		{
			m_SceneBuilder = sceneBuilder;
			m_SceneService = sceneService;
			BuildRows();
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
			m_ContentHeight = m_Content.rect.height;
			RectTransform rectTransform = ((m_Viewport != null) ? m_Viewport : (m_Content.parent as RectTransform));
			m_ViewportHeight = ((rectTransform != null) ? rectTransform.rect.height : 0f);
			BuildRowTriggers();
			m_ScrollY = 0f - m_ViewportHeight;
			ApplyScroll();
			m_EndTimer = 0f;
			m_IsInitialized = true;
			if (m_ShowcaseView != null)
			{
				m_ShowcaseView.Initialize(this);
			}
		}

		private void BuildRowTriggers()
		{
			m_RowTriggers.Clear();
			foreach (KeyValuePair<int, RectTransform> spawnedRowRect in m_SpawnedRowRects)
			{
				RectTransform value = spawnedRowRect.Value;
				Vector3 position = value.TransformPoint(new Vector3(0f, value.rect.yMax, 0f));
				float num = 0f - m_Content.InverseTransformPoint(position).y;
				m_RowTriggers[spawnedRowRect.Key] = num - m_ViewportHeight;
			}
		}

		public bool TryGetRowTriggerScrollY(int sheetRow, out float scrollY)
		{
			return m_RowTriggers.TryGetValue(sheetRow, out scrollY);
		}

		private void Update()
		{
			if (!m_IsInitialized || m_IsLeaving)
			{
				return;
			}
			float num = ((m_FastForwardView != null && m_FastForwardView.IsHolding) ? m_FastForwardMultiplier : 1f);
			m_ScrollY += m_ScrollSpeed * num * Time.deltaTime;
			ApplyScroll();
			if (m_ShowcaseView != null)
			{
				m_ShowcaseView.UpdateScroll(m_ScrollY);
			}
			if (!(m_ContentHeight <= 0f) && !(m_ScrollY < m_ContentHeight))
			{
				m_EndTimer += Time.deltaTime;
				if (m_EndTimer >= m_EndHoldDuration)
				{
					GoToMainMenu();
				}
			}
		}

		private void ApplyScroll()
		{
			Vector2 anchoredPosition = m_Content.anchoredPosition;
			anchoredPosition.y = m_ScrollY;
			m_Content.anchoredPosition = anchoredPosition;
		}

		private void BuildRows()
		{
			m_SpawnedRowRects.Clear();
			if (m_Meta == null || m_Meta.Entries == null)
			{
				PPLog.Warning("[PPCreditsRollView] 沒有指定 PPCreditsMeta 或名單是空的");
				return;
			}
			foreach (PPCreditsEntryMeta entry in m_Meta.Entries)
			{
				if (entry != null)
				{
					switch (entry.Type)
					{
					case PPCreditsEntryType.Header:
						SpawnTextRow(m_HeaderRowPrefab, entry);
						break;
					case PPCreditsEntryType.Role:
						SpawnTextRow(m_RoleRowPrefab, entry);
						break;
					case PPCreditsEntryType.Name:
						SpawnTextRow(m_NameRowPrefab, entry);
						break;
					case PPCreditsEntryType.Image:
						SpawnImageRow(entry);
						break;
					case PPCreditsEntryType.Spacer:
						SpawnSpacer(entry);
						break;
					}
				}
			}
		}

		private void SpawnTextRow(PPCreditsRowView prefab, PPCreditsEntryMeta entry)
		{
			if (prefab == null)
			{
				PPLog.Warning(string.Format("[{0}] {1} 列的 prefab 未指定，略過：{2}", "PPCreditsRollView", entry.Type, entry.En));
				return;
			}
			PPCreditsRowView pPCreditsRowView = Object.Instantiate(prefab, m_Content);
			pPCreditsRowView.SetTexts(entry.En, entry.Native);
			RegisterRow(entry, pPCreditsRowView.transform);
		}

		private void RegisterRow(PPCreditsEntryMeta entry, Transform row)
		{
			if (entry.SheetRow > 0)
			{
				m_SpawnedRowRects[entry.SheetRow] = (RectTransform)row;
			}
		}

		private void SpawnImageRow(PPCreditsEntryMeta entry)
		{
			if (m_ImageRowPrefab == null)
			{
				PPLog.Warning("[PPCreditsRollView] 圖片列的 prefab 未指定，略過：" + entry.ImageKey);
				return;
			}
			if (!m_Meta.TryGetImage(entry.ImageKey, out var image) || image.Sprite == null)
			{
				PPLog.Warning("[PPCreditsRollView] Images 登記表找不到圖片 key：" + entry.ImageKey);
				return;
			}
			GameObject gameObject = Object.Instantiate(m_ImageRowPrefab, m_Content);
			Image componentInChildren = gameObject.GetComponentInChildren<Image>();
			if (componentInChildren != null)
			{
				componentInChildren.sprite = image.Sprite;
				componentInChildren.preserveAspect = true;
			}
			LayoutElement component = gameObject.GetComponent<LayoutElement>();
			if (component != null)
			{
				component.preferredHeight = image.Height;
			}
			RegisterRow(entry, gameObject.transform);
		}

		private void SpawnSpacer(PPCreditsEntryMeta entry)
		{
			GameObject gameObject = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
			gameObject.transform.SetParent(m_Content, worldPositionStays: false);
			gameObject.layer = m_Content.gameObject.layer;
			gameObject.GetComponent<LayoutElement>().preferredHeight = entry.SpacerHeight;
			RegisterRow(entry, gameObject.transform);
		}

		private void GoToMainMenu()
		{
			if (!m_IsLeaving && m_SceneBuilder != null && !m_SceneBuilder.IsLoadAndBuilding)
			{
				m_IsLeaving = true;
				m_SceneBuilder.LoadAndBuildAsync(m_SceneService.GetSingleSceneName(SceneType.MainMenu)).Forget();
			}
		}
	}
}
