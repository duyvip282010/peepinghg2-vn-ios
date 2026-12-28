using System;
using System.Collections.Generic;
using PeepingHG2.Model;
using UnityEngine;

namespace LuXuan.Checker.Conditions
{
	[Serializable]
	[AddTypeMenu("System/IsBuilds", 0)]
	public class CheckerCondition_IsBuilds : ICheckerCondition
	{
		[Flags]
		public enum BuildType
		{
			None = 0,
			Release = 1,
			Demo = 2,
			Development = 4
		}

		[Tooltip("邏輯閘檢查器。")]
		[SerializeField]
		private LogicGateChecker _logicGate;

		[Tooltip("要檢查的建構版本（Build）種類。")]
		[SerializeField]
		private List<BuildType> _builds = new List<BuildType>();

		[Tooltip("版本設定檔（Assets/Main/Metas/build_config.asset）。沒拉的話 Release / Demo 一律判成正式版並印錯誤。")]
		[SerializeField]
		private PPBuildConfig _buildConfig;

		private readonly List<bool> _conditions = new List<bool>();

		public bool Check()
		{
			_conditions.Clear();
			for (int i = 0; i < _builds.Count; i++)
			{
				switch (_builds[i])
				{
				case BuildType.Release:
					_conditions.Add(IsReleaseBuild());
					break;
				case BuildType.Demo:
					_conditions.Add(IsDemoBuild());
					break;
				case BuildType.Development:
					_conditions.Add(IsDevelopmentBuild());
					break;
				default:
					PPLog.Error($"[CheckerCondition_IsBuilds] 未知的建構版本（Build）種類：{_builds[i]}");
					_conditions.Add(item: false);
					break;
				}
			}
			return _logicGate.Check(_conditions);
		}

		public bool IsReleaseBuild()
		{
			return !IsDemoBuild();
		}

		public bool IsDemoBuild()
		{
			if (_buildConfig == null)
			{
				PPLog.Error("[CheckerCondition_IsBuilds] 沒有指定 PPBuildConfig，無法判斷 Demo / 正式版，先當成正式版。請把 Assets/Main/Metas/build_config.asset 拉進來。");
				return false;
			}
			return _buildConfig.IsDemo;
		}

		public bool IsDevelopmentBuild()
		{
			return false;
		}
	}
}
