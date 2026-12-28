using System.Collections;
using UnityEngine;

namespace HowTungTung
{
	public class VerticalInfiniteScrollView : InfiniteScrollView
	{
		public bool isAtTop = true;

		public bool isAtBottom = true;

		public override void Initialize()
		{
			base.Initialize();
			isAtTop = true;
			isAtBottom = true;
		}

		protected override void OnValueChanged(Vector2 normalizedPosition)
		{
			if (dataList.Count == 0)
			{
				return;
			}
			float height = scrollRect.viewport.rect.height;
			float y = scrollRect.content.anchoredPosition.y;
			Vector2 vector = new Vector2(y - extendVisibleRange, y + height + extendVisibleRange);
			float num = padding.x;
			for (int i = 0; i < dataList.Count; i++)
			{
				Vector2 vector2 = new Vector2(num, num + dataList[i].cellSize.y);
				if (vector2.y < vector.x || vector2.x > vector.y)
				{
					RecycleCell(i);
				}
				num += dataList[i].cellSize.y + spacing;
			}
			num = padding.x;
			for (int j = 0; j < dataList.Count; j++)
			{
				Vector2 vector3 = new Vector2(num, num + dataList[j].cellSize.y);
				if (vector3.y >= vector.x && vector3.x <= vector.y)
				{
					SetupCell(j, new Vector2(0f, 0f - num));
					if (vector3.y >= vector.x)
					{
						cellList[j].transform.SetAsLastSibling();
					}
					else
					{
						cellList[j].transform.SetAsFirstSibling();
					}
				}
				num += dataList[j].cellSize.y + spacing;
			}
			if (scrollRect.content.sizeDelta.y > height)
			{
				isAtTop = vector.x + extendVisibleRange <= 0.001f;
				isAtBottom = scrollRect.content.sizeDelta.y - vector.y + extendVisibleRange <= 0.001f;
			}
			else
			{
				isAtTop = true;
				isAtBottom = true;
			}
		}

		public sealed override void Refresh()
		{
			if (!IsInitialized)
			{
				Initialize();
			}
			if (scrollRect.viewport.rect.height == 0f)
			{
				StartCoroutine(DelayToRefresh());
			}
			else
			{
				DoRefresh();
			}
		}

		private void DoRefresh()
		{
			float num = padding.x;
			for (int i = 0; i < dataList.Count; i++)
			{
				num += dataList[i].cellSize.y + spacing;
			}
			for (int j = 0; j < cellList.Count; j++)
			{
				RecycleCell(j);
			}
			num += padding.y;
			scrollRect.content.sizeDelta = new Vector2(scrollRect.content.sizeDelta.x, num);
			OnValueChanged(scrollRect.normalizedPosition);
			onRefresh?.Invoke();
		}

		private IEnumerator DelayToRefresh()
		{
			yield return waitEndOfFrame;
			DoRefresh();
		}

		public override void Snap(int index, float duration)
		{
			if (IsInitialized && index < dataList.Count && !(scrollRect.content.rect.height < scrollRect.viewport.rect.height))
			{
				float num = padding.x;
				for (int i = 0; i < index; i++)
				{
					num += dataList[i].cellSize.y + spacing;
				}
				num = Mathf.Min(scrollRect.content.rect.height - scrollRect.viewport.rect.height, num);
				if (scrollRect.content.anchoredPosition.y != num)
				{
					DoSnapping(new Vector2(0f, num), duration);
				}
			}
		}

		public override void Remove(int index)
		{
			InfiniteCellData infiniteCellData = dataList[index];
			base.Remove(index);
			scrollRect.content.anchoredPosition -= new Vector2(0f, infiniteCellData.cellSize.y + spacing);
		}
	}
}
