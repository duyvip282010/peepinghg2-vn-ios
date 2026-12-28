using System;
using UnityEngine;

namespace LuXuan.UI
{
	public class SpriteRepeatButton : LButton
	{
		[Serializable]
		public class SpriteSetter
		{
			[SerializeField]
			private SpriteRenderer _renderer;

			[Tooltip("起始要從清單中的哪個值開始循環。")]
			[SerializeField]
			private int _startIndex;

			[Tooltip("要循環切換的 Spirte 清單。")]
			[SerializeField]
			private Sprite[] _sprites;

			public int StartIndex
			{
				get
				{
					return _startIndex;
				}
				set
				{
					_startIndex = value;
				}
			}

			public int CurrentIndex { get; protected set; }

			public void Init()
			{
				SetSprite(_startIndex);
			}

			public void Next()
			{
				CurrentIndex++;
				if (CurrentIndex >= _sprites.Length)
				{
					CurrentIndex = 0;
				}
				SetSprite(CurrentIndex);
			}

			public void SetSprite(int index)
			{
				_renderer.sprite = _sprites[index];
				CurrentIndex = index;
			}
		}

		[Tooltip("要控制的 SpriteRenderer。")]
		[SerializeField]
		private SpriteSetter[] _spriteSetters;

		protected override void AwakeIfApplicationPlaying()
		{
			for (int i = 0; i < _spriteSetters.Length; i++)
			{
				_spriteSetters[i].Init();
			}
		}

		public override void Press(bool notifyEvent, bool playAudio = true)
		{
			base.Press(notifyEvent, playAudio);
			for (int i = 0; i < _spriteSetters.Length; i++)
			{
				_spriteSetters[i].Next();
			}
		}
	}
}
