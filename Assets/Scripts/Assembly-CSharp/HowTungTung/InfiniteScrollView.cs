using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HowTungTung
{
	[RequireComponent(typeof(ScrollRect))]
	public abstract class InfiniteScrollView : UIBehaviour
	{
		public int cellPoolSize = 20;

		public float spacing;

		public Vector2 padding;

		public float extendVisibleRange;

		public InfiniteCell cellPrefab;

		public ScrollRect scrollRect;

		public List<InfiniteCellData> dataList = new List<InfiniteCellData>();

		public List<InfiniteCell> cellList = new List<InfiniteCell>();

		protected Queue<InfiniteCell> cellPool = new Queue<InfiniteCell>();

		protected YieldInstruction waitEndOfFrame = new WaitForEndOfFrame();

		private Coroutine snappingProcesser;

		public Action onRefresh;

		public bool IsInitialized { get; private set; }

		public event Action onRectTransformUpdate;

		public event Action<InfiniteCell> onCellSelected;

		public virtual void Initialize()
		{
			if (!IsInitialized)
			{
				scrollRect = GetComponent<ScrollRect>();
				scrollRect.onValueChanged.AddListener(OnValueChanged);
				for (int i = 0; i < cellPoolSize; i++)
				{
					InfiniteCell infiniteCell = UnityEngine.Object.Instantiate(cellPrefab, scrollRect.content);
					infiniteCell.gameObject.SetActive(value: false);
					cellPool.Enqueue(infiniteCell);
				}
				IsInitialized = true;
			}
		}

		protected abstract void OnValueChanged(Vector2 normalizedPosition);

		public abstract void Refresh();

		public virtual void Add(InfiniteCellData data)
		{
			if (!IsInitialized)
			{
				Initialize();
			}
			data.index = dataList.Count;
			dataList.Add(data);
			cellList.Add(null);
		}

		public virtual void Remove(int index)
		{
			if (!IsInitialized)
			{
				Initialize();
			}
			if (dataList.Count != 0)
			{
				dataList.RemoveAt(index);
				Refresh();
			}
		}

		public abstract void Snap(int index, float duration);

		public void SnapLast(float duration)
		{
			Snap(dataList.Count - 1, duration);
		}

		protected void DoSnapping(Vector2 target, float duration)
		{
			if (gameObject.activeInHierarchy)
			{
				StopSnapping();
				snappingProcesser = StartCoroutine(ProcessSnapping(target, duration));
			}
		}

		public void StopSnapping()
		{
			if (snappingProcesser != null)
			{
				StopCoroutine(snappingProcesser);
				snappingProcesser = null;
			}
		}

		private IEnumerator ProcessSnapping(Vector2 target, float duration)
		{
			scrollRect.velocity = Vector2.zero;
			Vector2 startPos = scrollRect.content.anchoredPosition;
			float t = 0f;
			while (t < 1f)
			{
				t = ((!(duration <= 0f)) ? (t + Time.deltaTime / duration) : 1f);
				scrollRect.content.anchoredPosition = Vector2.Lerp(startPos, target, t);
				Vector2 normalizedPosition = scrollRect.normalizedPosition;
				if (normalizedPosition.y < 0f || normalizedPosition.x > 1f)
				{
					break;
				}
				yield return null;
			}
			if (duration <= 0f)
			{
				OnValueChanged(scrollRect.normalizedPosition);
			}
			snappingProcesser = null;
		}

		protected void SetupCell(int index, Vector2 pos)
		{
			if (cellList[index] == null)
			{
				InfiniteCell infiniteCell = cellPool.Dequeue();
				infiniteCell.gameObject.SetActive(value: true);
				infiniteCell.CellData = dataList[index];
				infiniteCell.RectTransform.anchoredPosition = pos;
				cellList[index] = infiniteCell;
				infiniteCell.onSelected += OnCellSelected;
			}
		}

		protected void RecycleCell(int index)
		{
			if (cellList[index] != null)
			{
				InfiniteCell infiniteCell = cellList[index];
				cellList[index] = null;
				cellPool.Enqueue(infiniteCell);
				infiniteCell.gameObject.SetActive(value: false);
				infiniteCell.onSelected -= OnCellSelected;
			}
		}

		private void OnCellSelected(InfiniteCell selectedCell)
		{
			onCellSelected?.Invoke(selectedCell);
		}

		public virtual void Clear()
		{
			if (!IsInitialized)
			{
				Initialize();
			}
			scrollRect.velocity = Vector2.zero;
			scrollRect.content.anchoredPosition = Vector2.zero;
			dataList.Clear();
			for (int i = 0; i < cellList.Count; i++)
			{
				RecycleCell(i);
			}
			cellList.Clear();
			Refresh();
		}

		protected override void OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
			if ((bool)scrollRect)
			{
				onRectTransformUpdate?.Invoke();
			}
		}
	}
}
