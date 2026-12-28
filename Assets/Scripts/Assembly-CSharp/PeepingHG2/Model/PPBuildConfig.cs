using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "build_config", menuName = "PeepingHG2/版本設定 (Build Config)")]
	public class PPBuildConfig : ScriptableObject
	{
		public const string BuildScope_Release = "release";

		public const string BuildScope_Demo = "demo";

		public const string BuildScope_All = "all";

		public const string BuildScope_Close = "close";

		[Tooltip("勾選＝Demo 版。\n影響：Google Sheet 同步時依 build_scope 欄過濾、打包前檢查各 Meta 是否以相同模式同步。\n請勿直接在這裡切換，改用「窺視/企劃設定/Google Sheet 設定同步視窗」最上方的切換按鈕，它會一併重新同步。")]
		public bool IsDemo;

		public string ModeName => GetModeName(IsDemo);

		public static string GetModeName(bool isDemo)
		{
			if (!isDemo)
			{
				return "正式版";
			}
			return "Demo 版";
		}

		public static bool IsBuildScopeIncluded(string buildScope, bool isDemo, out bool isKnownValue)
		{
			isKnownValue = true;
			if (string.IsNullOrWhiteSpace(buildScope))
			{
				return true;
			}
			switch (buildScope.Trim().ToLowerInvariant())
			{
			case "all":
				return true;
			case "demo":
				return isDemo;
			case "release":
				return !isDemo;
			case "close":
				return false;
			default:
				isKnownValue = false;
				return true;
			}
		}

		public static bool IsBuildScopeClosed(string buildScope)
		{
			if (!string.IsNullOrWhiteSpace(buildScope))
			{
				return buildScope.Trim().ToLowerInvariant() == "close";
			}
			return false;
		}
	}
}
