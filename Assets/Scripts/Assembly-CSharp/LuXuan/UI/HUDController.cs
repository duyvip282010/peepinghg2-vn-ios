using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.UI
{
	public class HUDController : MonoBehaviour, IHUDController
	{
		[SerializeField]
		private List<HUD> _huds = new List<HUD>();

		public virtual void Initialize(IUILayerManager uILayerManager)
		{
			for (int i = 0; i < _huds.Count; i++)
			{
				_huds[i].Initialize(uILayerManager);
			}
		}

		public virtual void ShowAll(bool instant = false)
		{
			for (int i = 0; i < _huds.Count; i++)
			{
				_huds[i].Show(instant);
			}
		}

		public virtual void Show(bool instant, params string[] Ids)
		{
			int i;
			for (i = 0; i < Ids.Length; i++)
			{
				((IHUD)(_huds.Find((HUD x) => x.Id == Ids[i]) ?? throw new Exception("[HUDManager.Show] 找不到 ID 為 " + Ids[i] + " 的 HUD！"))).Show(instant);
			}
		}

		public virtual bool IsShowing(string Id)
		{
			return ((IHUD)(_huds.Find((HUD x) => x.Id == Id) ?? throw new Exception("[HUDManager.IsShowing] 找不到 ID 為 " + Id + " 的 HUD！"))).IsShowing;
		}

		public virtual void HideAll(bool instant = false)
		{
			for (int i = 0; i < _huds.Count; i++)
			{
				_huds[i].Hide(instant);
			}
		}

		public virtual void Hide(bool instant, params string[] Ids)
		{
			int i;
			for (i = 0; i < Ids.Length; i++)
			{
				((IHUD)(_huds.Find((HUD x) => x.Id == Ids[i]) ?? throw new Exception("[HUDManager.Hide] 找不到 ID 為 " + Ids[i] + " 的 HUD！"))).Hide(instant);
			}
		}

		public virtual T GetHUD<T>() where T : IHUD
		{
			return (T)(object)(_huds.Find((HUD x) => x is T) ?? throw new Exception($"[HUDManager.GetHUD] 找不到 Type 為 {typeof(T)} 的 HUD，！"));
		}
	}
}
