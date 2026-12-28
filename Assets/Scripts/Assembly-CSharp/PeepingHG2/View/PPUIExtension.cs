using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public static class PPUIExtension
	{
		public static Regex SpaceRegex = new Regex(" ");

		public static string NonBreakingSpace = "\u00a0";

		public static float GetWidth(this RectTransform rect)
		{
			return rect.sizeDelta.x;
		}

		public static float GetHeight(this RectTransform rect)
		{
			return rect.sizeDelta.y;
		}

		public static void SetWidth(this RectTransform rect, float width)
		{
			Vector2 sizeDelta = rect.sizeDelta;
			sizeDelta.x = width;
			rect.sizeDelta = sizeDelta;
		}

		public static void SetHeight(this RectTransform rect, float height)
		{
			Vector2 sizeDelta = rect.sizeDelta;
			sizeDelta.y = height;
			rect.sizeDelta = sizeDelta;
		}

		public static void SetSize(this RectTransform rect, float size)
		{
			rect.sizeDelta = Vector2.one * size;
		}

		public static void SetSize(this RectTransform rect, float width, float height)
		{
			rect.sizeDelta = new Vector2(width, height);
		}

		public static void SetAnchoredPosition(this RectTransform rect, Vector2 pos)
		{
			rect.anchoredPosition = pos;
		}

		public static void SetAnchoredPosition(this RectTransform rect, float newX, float newY)
		{
			rect.anchoredPosition = new Vector2(newX, newY);
		}

		public static void SetAnchoredPositionX(this RectTransform rect, float newX)
		{
			Vector2 anchoredPosition = rect.anchoredPosition;
			anchoredPosition.x = newX;
			rect.anchoredPosition = anchoredPosition;
		}

		public static void SetAnchoredPositionY(this RectTransform rect, float newY)
		{
			Vector2 anchoredPosition = rect.anchoredPosition;
			anchoredPosition.y = newY;
			rect.anchoredPosition = anchoredPosition;
		}

		public static void SetAnchoredPositionOffsetX(this RectTransform rect, float offsetX)
		{
			Vector2 anchoredPosition = rect.anchoredPosition;
			anchoredPosition.x += offsetX;
			rect.anchoredPosition = anchoredPosition;
		}

		public static void SetAnchoredPositionOffsetY(this RectTransform rect, float offsetY)
		{
			Vector2 anchoredPosition = rect.anchoredPosition;
			anchoredPosition.y += offsetY;
			rect.anchoredPosition = anchoredPosition;
		}

		public static void SetScale(this RectTransform rect, float scale)
		{
			rect.localScale = Vector3.one * scale;
		}

		public static void SetInteract(this CanvasGroup canvasGroup, bool active)
		{
			canvasGroup.interactable = active;
			canvasGroup.blocksRaycasts = active;
		}

		public static void SetInteract(this CanvasGroup canvasGroup, bool active, float alpha)
		{
			canvasGroup.alpha = alpha;
			canvasGroup.SetInteract(active);
		}

		public static void SetAlpha(this Graphic image, float alpha)
		{
			Color color = image.color;
			color.a = alpha;
			image.color = color;
		}

		public static bool IsPointerOverUIObject()
		{
			return EventSystem.current.IsPointerOverGameObject();
		}

		public static bool IsPointerOverUIElement()
		{
			PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
			pointerEventData.position = Input.mousePosition;
			List<RaycastResult> list = new List<RaycastResult>();
			EventSystem.current.RaycastAll(pointerEventData, list);
			foreach (RaycastResult item in list)
			{
				if (item.gameObject.layer == LayerMask.NameToLayer("UI"))
				{
					return true;
				}
			}
			return false;
		}

		public static Sprite ToSprite(this Texture2D texture)
		{
			return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), Vector2.zero);
		}

		public static string ReplaceSpaceWithUnicode(this string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return "";
			}
			return SpaceRegex.Replace(str, NonBreakingSpace);
		}
	}
}
