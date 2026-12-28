using LuXuan.UI;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace LuXuan.Spine2D
{
	public class SpineSkinRepeatButton : AnimatorButton_FloatRepeat
	{
		[Tooltip("要切換 Skin 的骨架 Mecanim。")]
		[SerializeField]
		private SkeletonMecanim _skeletonMecanim;

		[Tooltip("（選填）切換 skin 時要參照哪個 Float 參數。")]
		[SerializeField]
		private string _skinRefFloatName;

		[Tooltip("要切換的 skin 列表，預設會從 0 開始循環。所以這陣列的順序會決定切換的順序。")]
		[SerializeField]
		private string[] _skinName = new string[0];

		public int CurrentSkinIndex { get; private set; }

		public override void Press(bool notifyEvent, bool playAudio = true)
		{
			base.Press(notifyEvent, playAudio);
			if (!string.IsNullOrEmpty(_skinRefFloatName))
			{
				CurrentSkinIndex = (int)Mathf.Round(FindAnimatorCurrentValueByFloatName(_skinRefFloatName));
			}
			else
			{
				CurrentSkinIndex++;
				if (CurrentSkinIndex >= _skinName.Length)
				{
					CurrentSkinIndex = 0;
				}
			}
			Skeleton skeleton = _skeletonMecanim.Skeleton;
			skeleton.SetSkin(_skinName[CurrentSkinIndex]);
			skeleton.SetSlotsToSetupPose();
			_skeletonMecanim.Translator.Apply(skeleton);
		}
	}
}
