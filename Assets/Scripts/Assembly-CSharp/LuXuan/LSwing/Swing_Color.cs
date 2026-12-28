using LuXuan.Swing;
using UnityEngine;

namespace LuXuan.LSwing
{
	public class Swing_Color : Swing
	{
		[SerializeField]
		private Renderer _renderer;

		[SerializeField]
		private string _propertyName = "_Color";

		[SerializeField]
		private SwingParamsWithEnabled _swingRed;

		[SerializeField]
		private SwingParamsWithEnabled _swingGreen;

		[SerializeField]
		private SwingParamsWithEnabled _swingBlue;

		[SerializeField]
		private SwingParamsWithEnabled _swingAlpha;

		[ColorUsage(true, true)]
		[SerializeField]
		private Color _centerColor;

		private MaterialPropertyBlock _mpb;

		public string PropertyName
		{
			get
			{
				return _propertyName;
			}
			set
			{
				_propertyName = value;
			}
		}

		public SwingParamsWithEnabled SwingRed
		{
			get
			{
				return _swingRed;
			}
			set
			{
				_swingRed = value;
			}
		}

		public SwingParamsWithEnabled SwingGreen
		{
			get
			{
				return _swingGreen;
			}
			set
			{
				_swingGreen = value;
			}
		}

		public SwingParamsWithEnabled SwingBlue
		{
			get
			{
				return _swingBlue;
			}
			set
			{
				_swingBlue = value;
			}
		}

		public SwingParamsWithEnabled SwingAlpha
		{
			get
			{
				return _swingAlpha;
			}
			set
			{
				_swingAlpha = value;
			}
		}

		public Color CenterColor
		{
			get
			{
				return _centerColor;
			}
			set
			{
				_centerColor = value;
			}
		}

		private void Awake()
		{
			_mpb = new MaterialPropertyBlock();
			_renderer.GetPropertyBlock(_mpb);
			_centerColor = _mpb.GetColor(_propertyName);
		}

		private void OnWillRenderObject()
		{
			_renderer.GetPropertyBlock(_mpb);
			Color color = _mpb.GetColor(_propertyName);
			if (_swingRed.Enabled)
			{
				color.r = Mathf.Clamp(_centerColor.r + SwingValue(_swingRed.Params), 0f, 1f);
			}
			if (_swingGreen.Enabled)
			{
				color.g = Mathf.Clamp(_centerColor.g + SwingValue(_swingGreen.Params), 0f, 1f);
			}
			if (_swingBlue.Enabled)
			{
				color.b = Mathf.Clamp(_centerColor.b + SwingValue(_swingBlue.Params), 0f, 1f);
			}
			if (_swingAlpha.Enabled)
			{
				color.a = Mathf.Clamp(_centerColor.a + SwingValue(_swingAlpha.Params), 0f, 1f);
			}
			_mpb.SetColor(_propertyName, color);
			_renderer.SetPropertyBlock(_mpb);
		}
	}
}
