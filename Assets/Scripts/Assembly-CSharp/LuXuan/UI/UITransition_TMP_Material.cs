using System;
using TMPro;
using UnityEngine;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("TextMeshPro/Material", 0)]
	public class UITransition_TMP_Material : IUITransition
	{
		public TMP_Text text;

		public Material normalMaterial;

		public Material hightlightedMaterial;

		public Material pressedMaterial;

		public Material selectedMaterial;

		public Material disabledMaterial;

		private Material toMaterial;

		public void DoTransition(Selectable_LuXuan selectable, UITranstionState state, bool instant)
		{
			switch (state)
			{
			case UITranstionState.Normal:
				toMaterial = normalMaterial;
				break;
			case UITranstionState.Highlighted:
				toMaterial = hightlightedMaterial;
				break;
			case UITranstionState.Pressed:
				toMaterial = pressedMaterial;
				break;
			case UITranstionState.Selected:
				toMaterial = selectedMaterial;
				break;
			case UITranstionState.Disabled:
				toMaterial = disabledMaterial;
				break;
			}
			if (text.fontMaterial != toMaterial)
			{
				text.fontMaterial = toMaterial;
			}
		}

		public void KillTransition(bool killAfterCompleted)
		{
		}
	}
}
