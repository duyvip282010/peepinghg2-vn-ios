using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;

namespace PeepingHG2.View
{
	public static class PPCameraShake
	{
		private const float Frequency = 22f;

		private const float PerlinScale = 4f;

		private static bool s_Registered;

		private static bool s_Active;

		private static float s_Amplitude;

		private static Vector2 s_Direction;

		private static float s_SeedX;

		private static float s_SeedY;

		private static DG.Tweening.Sequence s_Envelope;

		private static Vector3 s_CurrentOffset;

		private static int s_OffsetFrame = -1;

		public static Vector3 CurrentOffset => s_CurrentOffset;

		public static bool IsShaking => s_Active;

		public static float Play(float amplitude, Vector2 direction, float fadeIn, float duration, float fadeOut)
		{
			Stop();
			EnsureRegistered();
			amplitude = Mathf.Max(0f, amplitude);
			fadeIn = Mathf.Max(0f, fadeIn);
			duration = Mathf.Max(0f, duration);
			fadeOut = Mathf.Max(0f, fadeOut);
			float num = fadeIn + duration + fadeOut;
			if (amplitude <= 0f || num <= 0f)
			{
				return 0f;
			}
			s_Direction = ((direction.sqrMagnitude > 0.0001f) ? direction.normalized : Vector2.zero);
			s_SeedX = Random.Range(0f, 1000f);
			s_SeedY = Random.Range(0f, 1000f);
			s_Amplitude = ((fadeIn > 0f) ? 0f : amplitude);
			s_Active = true;
			DG.Tweening.Sequence sequence = DOTween.Sequence();
			if (fadeIn > 0f)
			{
				sequence.Append(DOTween.To(() => s_Amplitude, (float v) =>
				{
					s_Amplitude = v;
				}, amplitude, fadeIn).SetEase(Ease.Linear));
			}
			if (duration > 0f)
			{
				sequence.AppendInterval(duration);
			}
			if (fadeOut > 0f)
			{
				sequence.Append(DOTween.To(() => s_Amplitude, (float v) =>
				{
					s_Amplitude = v;
				}, 0f, fadeOut).SetEase(Ease.Linear));
			}
			sequence.AppendCallback(() =>
			{
				s_Envelope = null;
				Stop();
			});
			s_Envelope = sequence;
			sequence.Play();
			return num;
		}

		public static void Stop()
		{
			if (s_Envelope != null && s_Envelope.IsActive())
			{
				s_Envelope.Kill();
			}
			s_Envelope = null;
			s_Active = false;
			s_Amplitude = 0f;
			s_CurrentOffset = Vector3.zero;
			s_OffsetFrame = -1;
		}

		private static void EnsureRegistered()
		{
			if (!s_Registered)
			{
				s_Registered = true;
				CinemachineCore.CameraUpdatedEvent.AddListener(HandleCameraUpdated);
			}
		}

		private static void HandleCameraUpdated(CinemachineBrain brain)
		{
			if (s_Active && !(s_Amplitude <= 0f) && !(brain == null))
			{
				if (s_OffsetFrame != Time.frameCount)
				{
					s_OffsetFrame = Time.frameCount;
					s_CurrentOffset = SampleOffset();
				}
				((brain.OutputCamera != null) ? brain.OutputCamera.transform : brain.transform).position += s_CurrentOffset;
			}
		}

		private static Vector3 SampleOffset()
		{
			float y = Time.time * 22f;
			float num = Mathf.Clamp((Mathf.PerlinNoise(s_SeedX, y) - 0.5f) * 4f, -1f, 1f);
			float y2 = Mathf.Clamp((Mathf.PerlinNoise(s_SeedY, y) - 0.5f) * 4f, -1f, 1f);
			Vector2 vector = ((s_Direction == Vector2.zero) ? new Vector2(num, y2) : (s_Direction * num));
			return new Vector3(vector.x * s_Amplitude, vector.y * s_Amplitude, 0f);
		}
	}
}
