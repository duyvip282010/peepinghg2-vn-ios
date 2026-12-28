using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPClickMoveVfx : Singleton<PPClickMoveVfx>
	{
		private class Slot
		{
			public SpriteRenderer Renderer;

			public float Elapsed;

			public bool IsPlaying;
		}

		[Header("序列圖（依序播放一次）")]
		[SerializeField]
		private Sprite[] m_Frames;

		[SerializeField]
		[Min(1f)]
		private float m_Fps = 20f;

		[Header("俯視傾斜")]
		[Tooltip("特效物件的 rotation X（度），讓圓形看起來平躺在地上。正交鏡頭下圓形高度會變成 cos(角度) 倍，例如 60＝壓成一半高。每次播放時套用，Play 中調整下一次點擊就生效。")]
		[SerializeField]
		[Range(-89f, 89f)]
		private float m_RotationX;

		[Header("範本：子物件上的 SpriteRenderer，排序圖層／順序／顏色照它；執行時會複製成物件池")]
		[SerializeField]
		private SpriteRenderer m_Template;

		[SerializeField]
		[Min(1f)]
		private int m_PoolSize = 4;

		private readonly List<Slot> m_Pool = new List<Slot>();

		private int m_NextIndex;

		public static bool PlayerEnabled { get; set; } = true;

		protected override void Awake()
		{
			base.Awake();
			BuildPool();
		}

		private void BuildPool()
		{
			if (m_Template == null)
			{
				PPLog.Warning("[PPClickMoveVfx] 沒有指定範本 SpriteRenderer，點擊特效不會播。");
				return;
			}
			m_Template.gameObject.SetActive(value: false);
			m_Pool.Add(new Slot
			{
				Renderer = m_Template
			});
			for (int i = 1; i < m_PoolSize; i++)
			{
				SpriteRenderer spriteRenderer = Object.Instantiate(m_Template, m_Template.transform.parent);
				spriteRenderer.name = $"{m_Template.name}_{i}";
				m_Pool.Add(new Slot
				{
					Renderer = spriteRenderer
				});
			}
		}

		public bool CanPlay()
		{
			if (!PlayerEnabled)
			{
				return false;
			}
			if (m_Pool.Count == 0 || m_Frames == null || m_Frames.Length == 0)
			{
				return false;
			}
			PPGameDesignConfig pPGameDesignConfig = ((Singleton<PPSceneFinder>.Instance != null) ? Singleton<PPSceneFinder>.Instance.DesignConfig : null);
			if (pPGameDesignConfig != null)
			{
				if (!pPGameDesignConfig.EnableClickMoveVfx)
				{
					return false;
				}
				if (pPGameDesignConfig.HideClickMoveVfxDuringHCG && IsHCGShowing())
				{
					return false;
				}
			}
			return true;
		}

		private static bool IsHCGShowing()
		{
			if (Singleton<PPCharacterCGView>.Instance != null && Singleton<PPCharacterCGView>.Instance.IsShowing)
			{
				return true;
			}
			if (Singleton<PPDualCharacterCGView>.Instance != null && Singleton<PPDualCharacterCGView>.Instance.IsShowing)
			{
				return true;
			}
			return false;
		}

		public void TryPlay(Vector2 worldPosition)
		{
			if (CanPlay())
			{
				Slot slot = m_Pool[m_NextIndex];
				m_NextIndex = (m_NextIndex + 1) % m_Pool.Count;
				Transform transform = slot.Renderer.transform;
				transform.position = new Vector3(worldPosition.x, worldPosition.y, m_Template.transform.position.z);
				transform.rotation = Quaternion.Euler(m_RotationX, 0f, 0f);
				slot.Elapsed = 0f;
				slot.IsPlaying = true;
				slot.Renderer.sprite = m_Frames[0];
				slot.Renderer.gameObject.SetActive(value: true);
			}
		}

		private void Update()
		{
			float num = 1f / m_Fps;
			foreach (Slot item in m_Pool)
			{
				if (item.IsPlaying)
				{
					item.Elapsed += Time.deltaTime;
					int num2 = (int)(item.Elapsed / num);
					if (num2 >= m_Frames.Length)
					{
						item.IsPlaying = false;
						item.Renderer.gameObject.SetActive(value: false);
					}
					else
					{
						item.Renderer.sprite = m_Frames[num2];
					}
				}
			}
		}
	}
}
