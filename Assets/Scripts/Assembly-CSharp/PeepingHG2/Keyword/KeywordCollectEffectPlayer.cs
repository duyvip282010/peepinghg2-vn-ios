using System;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using FMODUnity;
using LuXuan.Localization;
using LuXuan.ObjectPool.Unity;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PeepingHG2.Keyword
{
	public class KeywordCollectEffectPlayer : MonoBehaviour, IKeywordCollectEffectPlayer
	{
		private struct EffectSpawnParams
		{
			public LocalizedTextProperty LocalizedTextProperty;

			public float FontSize;

			public Vector2 StartPosition;

			public Vector2 TargetPosition;
		}

		[SerializeField]
		private Canvas _collectEffectCanvas;

		[SerializeField]
		private SimpleGameObjectPoolMono _collectEffectPool;

		[SerializeField]
		private float _effectCollectingDuration = 0.75f;

		[SerializeField]
		private Vector3 _effectFinalScale = new Vector3(0.5f, 0.5f, 0.5f);

		[SerializeField]
		private AnimationCurve _effectCollectingCurve_Pos = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		[SerializeField]
		private AnimationCurve _effectCollectingCurve_Scale = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		[Header("Burst")]
		[Tooltip("同一批連續收集時，特效（含音效）之間的最小間隔（秒，unscaled）。0 = 不錯開。")]
		[SerializeField]
		private float m_BurstInterval = 0.12f;

		[Tooltip("同一批最多往後錯開多久（秒，unscaled），超過的都貼齊此上限，避免一次收很多時尾巴拖太長。")]
		[SerializeField]
		private float m_BurstMaxDelay = 1f;

		[Header("Audio")]
		[Tooltip("關鍵字被收集的瞬間播放的音效。")]
		[SerializeField]
		private EventReference m_SfxRef_Collect;

		private float _nextEffectTime;

		private PPAudioManager AudioManager
		{
			get
			{
				if (Singleton<PPMainApplication>.Instance != null)
				{
					return Singleton<PPMainApplication>.Instance.AudioManager;
				}
				if (Singleton<PPGalleryApplication>.Instance != null)
				{
					return Singleton<PPGalleryApplication>.Instance.AudioManager;
				}
				return null;
			}
		}

		public void Play(KeywordCollectedEffectDto dto)
		{
			EffectSpawnParams spawnParams = new EffectSpawnParams
			{
				LocalizedTextProperty = dto.LocalizedTextProperty,
				FontSize = dto.FontSize,
				StartPosition = ResolveStartPosition(dto),
				TargetPosition = dto.TargetPostion
			};
			float num = ReserveBurstSlot();
			if (num <= 0f)
			{
				SpawnEffect(spawnParams);
			}
			else
			{
				SpawnEffectDelayed(spawnParams, num).Forget();
			}
		}

		private Vector2 ResolveStartPosition(KeywordCollectedEffectDto dto)
		{
			if (!dto.UseMouseAsStartPosition)
			{
				return dto.StartPositon;
			}
			RectTransformUtility.ScreenPointToWorldPointInRectangle(_collectEffectCanvas.transform as RectTransform, PPPointerUtil.GetPointerScreenPosition(), null, out var worldPoint);
			return worldPoint;
		}

		private float ReserveBurstSlot()
		{
			float unscaledTime = Time.unscaledTime;
			if (unscaledTime >= _nextEffectTime)
			{
				_nextEffectTime = unscaledTime;
			}
			float num = _nextEffectTime - unscaledTime;
			if (num > m_BurstMaxDelay)
			{
				num = m_BurstMaxDelay;
				_nextEffectTime = unscaledTime + m_BurstMaxDelay;
			}
			_nextEffectTime += Mathf.Max(0f, m_BurstInterval);
			return num;
		}

		private async UniTaskVoid SpawnEffectDelayed(EffectSpawnParams spawnParams, float delay)
		{
			if (!(await UniTask.Delay(TimeSpan.FromSeconds(delay), DelayType.UnscaledDeltaTime, PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow()))
			{
				SpawnEffect(spawnParams);
			}
		}

		private void SpawnEffect(EffectSpawnParams spawnParams)
		{
			KeywordCollectEffect component = _collectEffectPool.Get().GetComponent<KeywordCollectEffect>();
			component.transform.position = spawnParams.StartPosition;
			component.TakeOffToTarget(spawnParams.LocalizedTextProperty, spawnParams.FontSize, spawnParams.TargetPosition, _effectFinalScale, _effectCollectingDuration, _effectCollectingCurve_Pos, _effectCollectingCurve_Scale);
			if (!m_SfxRef_Collect.IsNull)
			{
				AudioManager?.PlayOneShot(m_SfxRef_Collect);
			}
		}
	}
}
