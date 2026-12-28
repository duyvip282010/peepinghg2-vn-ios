using Common.Utilities;
using PeepingHG2.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;

namespace PeepingHG2.CG
{
	public class CGTypewriterMixerBehavior : PlayableBehaviour
	{
		private TMP_Text _text;

		private string _cachedText;

		private int _totalCharacters;

		private int _lastShownCharacters;

		private float _lastSfxTime = float.NegativeInfinity;

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			TMP_Text tMP_Text = playerData as TMP_Text;
			if (tMP_Text == null)
			{
				return;
			}
			_text = tMP_Text;
			int inputCount = playable.GetInputCount();
			for (int i = 0; i < inputCount; i++)
			{
				if (!(playable.GetInputWeight(i) <= 0f))
				{
					ScriptPlayable<CGTypewriterPlayableBehavior> playable2 = (ScriptPlayable<CGTypewriterPlayableBehavior>)playable.GetInput(i);
					ApplyTyping(tMP_Text, playable2.GetBehaviour(), playable2.GetTime(), playable2.GetDuration());
					return;
				}
			}
			SetVisibleCharacters(tMP_Text, 0, null);
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			if (!Application.isPlaying && _text != null)
			{
				_text.maxVisibleCharacters = int.MaxValue;
			}
		}

		private void ApplyTyping(TMP_Text text, CGTypewriterPlayableBehavior settings, double time, double duration)
		{
			int totalCharacters = GetTotalCharacters(text);
			if (totalCharacters > 0)
			{
				float num = Mathf.Clamp01(settings.TypeWindowRatio) * (float)duration;
				float num2 = num;
				if (settings.CharactersPerSecond > 0f)
				{
					num2 = Mathf.Min(num, (float)totalCharacters / settings.CharactersPerSecond);
				}
				int shown = ((num2 <= 0f) ? totalCharacters : Mathf.Clamp(Mathf.CeilToInt((float)totalCharacters * (float)(time / (double)num2)), 0, totalCharacters));
				SetVisibleCharacters(text, shown, settings);
			}
		}

		private void SetVisibleCharacters(TMP_Text text, int shown, CGTypewriterPlayableBehavior settings)
		{
			if (shown > _lastShownCharacters && settings != null)
			{
				PlayTypeSfx(settings);
			}
			_lastShownCharacters = shown;
			if (text.maxVisibleCharacters != shown)
			{
				text.maxVisibleCharacters = shown;
			}
		}

		private void PlayTypeSfx(CGTypewriterPlayableBehavior settings)
		{
			if (Application.isPlaying && !settings.TypeSfx.IsNull && !(Time.unscaledTime - _lastSfxTime < settings.SfxCooldown) && !(Singleton<PPMainApplication>.Instance == null))
			{
				_lastSfxTime = Time.unscaledTime;
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(settings.TypeSfx);
			}
		}

		private int GetTotalCharacters(TMP_Text text)
		{
			if (_cachedText == text.text)
			{
				return _totalCharacters;
			}
			int maxVisibleCharacters = text.maxVisibleCharacters;
			text.maxVisibleCharacters = int.MaxValue;
			text.ForceMeshUpdate();
			_totalCharacters = text.textInfo.characterCount;
			text.maxVisibleCharacters = maxVisibleCharacters;
			_cachedText = text.text;
			return _totalCharacters;
		}
	}
}
