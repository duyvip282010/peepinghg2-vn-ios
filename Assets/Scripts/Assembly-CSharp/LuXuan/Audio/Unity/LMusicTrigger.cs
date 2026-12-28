using LuXuan.Extensions;
using UnityEngine;

namespace LuXuan.Audio.Unity
{
	public class LMusicTrigger : MonoBehaviour
	{
		public enum Mode
		{
			None = 0,
			OnInitialize = 1,
			OnDispose = 2,
			OnEnable = 3,
			OnDisable = 4,
			OnTriggerEnter = 5,
			OnTriggerExit = 6,
			OnTriggerEnter2D = 7,
			OnTriggerExit2D = 8,
			OnCollisionEnter = 9,
			OnCollisionExit = 10,
			OnCollisionEnter2D = 11,
			OnCollisionExit2D = 12
		}

		private ILMusicPlayer _lMusicPlayer;

		[Header("Collider")]
		[Tooltip("如果有設置碰撞偵測的話，要偵測的物件 Layer。")]
		public LayerMask ColliderLayer = 0;

		[Header("Play")]
		[Tooltip("播放音樂的觸發時機。")]
		public Mode PlayTiming;

		[Tooltip("要播放的音樂。")]
		public LAudio Music;

		[Header("Stop")]
		[Tooltip("停止現在播放的音樂的觸發時機。")]
		public Mode StopTiming;

		[Header("Pause")]
		[Tooltip("暫停現在播放的音樂的觸發時機。")]
		public Mode PauseTiming;

		[Header("Resume")]
		[Tooltip("繼續播放現在暫停的音樂的觸發時機。")]
		public Mode ResumeTiming;

		public void SetMusicPlayer(ILMusicPlayer lMusicPlayer)
		{
			_lMusicPlayer = lMusicPlayer;
		}

		public void Initialize()
		{
			EvaluateMode(Mode.OnInitialize);
		}

		public void Dispose()
		{
			EvaluateMode(Mode.OnDispose);
		}

		private void OnEnable()
		{
			EvaluateMode(Mode.OnEnable);
		}

		private void OnDisable()
		{
			EvaluateMode(Mode.OnDisable);
		}

		private void OnTriggerEnter(Collider other)
		{
			if (ColliderLayer.CotainLayerMask(other.gameObject.layer))
			{
				EvaluateMode(Mode.OnTriggerEnter);
			}
		}

		private void OnTriggerExit(Collider other)
		{
			if (ColliderLayer.CotainLayerMask(other.gameObject.layer))
			{
				EvaluateMode(Mode.OnTriggerExit);
			}
		}

		private void OnTriggerEnter2D(Collider2D other)
		{
			if (ColliderLayer.CotainLayerMask(other.gameObject.layer))
			{
				EvaluateMode(Mode.OnTriggerEnter2D);
			}
		}

		private void OnTriggerExit2D(Collider2D other)
		{
			if (ColliderLayer.CotainLayerMask(other.gameObject.layer))
			{
				EvaluateMode(Mode.OnTriggerExit2D);
			}
		}

		private void OnCollisionEnter(Collision collision)
		{
			if (ColliderLayer.CotainLayerMask(collision.gameObject.layer))
			{
				EvaluateMode(Mode.OnCollisionEnter);
			}
		}

		private void OnCollisionExit(Collision collision)
		{
			if (ColliderLayer.CotainLayerMask(collision.gameObject.layer))
			{
				EvaluateMode(Mode.OnCollisionExit);
			}
		}

		private void OnCollisionEnter2D(Collision2D collision)
		{
			if (ColliderLayer.CotainLayerMask(collision.gameObject.layer))
			{
				EvaluateMode(Mode.OnCollisionEnter2D);
			}
		}

		private void OnCollisionExit2D(Collision2D collision)
		{
			if (ColliderLayer.CotainLayerMask(collision.gameObject.layer))
			{
				EvaluateMode(Mode.OnCollisionExit2D);
			}
		}

		public void EvaluateMode(Mode mode)
		{
			if (PlayTiming == mode)
			{
				Play();
			}
			if (StopTiming == mode)
			{
				Stop();
			}
			if (PauseTiming == mode)
			{
				Pause();
			}
			if (ResumeTiming == mode)
			{
				Resume();
			}
		}

		public void Play()
		{
			_lMusicPlayer.Play(Music);
		}

		public void Stop()
		{
			_lMusicPlayer.Stop();
		}

		public void Pause()
		{
			_lMusicPlayer.Pause();
		}

		public void Resume()
		{
			_lMusicPlayer.Resume();
		}
	}
}
