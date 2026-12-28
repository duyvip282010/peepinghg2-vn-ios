using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LuXuan.UI
{
	public class NestedScrollRect : ScrollRect
	{
		private bool _routeToParent;

		private void DoForParents<T>(Action<T> action) where T : IEventSystemHandler
		{
			Transform parent = transform.parent;
			while (parent != null)
			{
				Component[] components = parent.GetComponents<Component>();
				foreach (Component component in components)
				{
					if (component is T)
					{
						action((T)(IEventSystemHandler)component);
					}
				}
				parent = parent.parent;
			}
		}

		public override void OnInitializePotentialDrag(PointerEventData eventData)
		{
			DoForParents((IInitializePotentialDragHandler parent) =>
			{
				parent.OnInitializePotentialDrag(eventData);
			});
			base.OnInitializePotentialDrag(eventData);
		}

		public override void OnDrag(PointerEventData eventData)
		{
			if (_routeToParent)
			{
				DoForParents((IDragHandler parent) =>
				{
					parent.OnDrag(eventData);
				});
			}
			else
			{
				base.OnDrag(eventData);
			}
		}

		public override void OnBeginDrag(PointerEventData eventData)
		{
			if (!horizontal && System.Math.Abs(eventData.delta.x) > System.Math.Abs(eventData.delta.y))
			{
				_routeToParent = true;
			}
			else if (!vertical && System.Math.Abs(eventData.delta.x) < System.Math.Abs(eventData.delta.y))
			{
				_routeToParent = true;
			}
			else
			{
				_routeToParent = false;
			}
			if (_routeToParent)
			{
				DoForParents((IBeginDragHandler parent) =>
				{
					parent.OnBeginDrag(eventData);
				});
			}
			else
			{
				base.OnBeginDrag(eventData);
			}
		}

		public override void OnEndDrag(PointerEventData eventData)
		{
			if (_routeToParent)
			{
				DoForParents((IEndDragHandler parent) =>
				{
					parent.OnEndDrag(eventData);
				});
			}
			else
			{
				base.OnEndDrag(eventData);
			}
			_routeToParent = false;
		}
	}
}
