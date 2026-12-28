using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Localization.SmartFormat.PersistentVariables;

namespace LuXuan.Localization
{
	[Serializable]
	public class LocalizationArguments
	{
		private readonly IEnumerable<object> _arguments;

		private readonly IVariableGroup _variableGroup;

		private Dictionary<string, string> m_ArgumentDic;

		public IEnumerable<object> Arguments => _arguments;

		public IVariableGroup VariableGroup => _variableGroup;

		public LocalizationArguments(IEnumerable<object> arguments)
		{
			m_ArgumentDic = new Dictionary<string, string>();
			_arguments = ((arguments != null) ? new List<object>(arguments) : new List<object>());
			_variableGroup = null;
		}

		public LocalizationArguments(IEnumerable<object> arguments, IVariableGroup variableGroup)
		{
			m_ArgumentDic = new Dictionary<string, string>();
			_arguments = ((arguments != null) ? new List<object>(arguments) : new List<object>());
			_variableGroup = variableGroup;
		}

		public void AddArguments(IEnumerable<object> args)
		{
			if (args == null)
			{
				return;
			}
			foreach (object arg in args)
			{
				if (!_arguments.Contains(arg))
				{
					_arguments.Append(arg);
				}
			}
		}

		public void AddArgument(string key, string value)
		{
			if (m_ArgumentDic.ContainsKey(key))
			{
				m_ArgumentDic[key] = value;
			}
			else
			{
				m_ArgumentDic.Add(key, value);
			}
		}

		public void AddArguments(Dictionary<string, string> argDic)
		{
			if (argDic == null)
			{
				return;
			}
			foreach (KeyValuePair<string, string> item in argDic)
			{
				AddArgument(item.Key, item.Value);
			}
		}

		public object[] GetArguments()
		{
			return new object[1] { m_ArgumentDic };
		}

		public override string ToString()
		{
			string empty = string.Empty;
			empty += "Arguments: ";
			if (_arguments != null)
			{
				foreach (object argument in _arguments)
				{
					empty += $"{argument}, ";
				}
			}
			empty += "\nVariableGroup: ";
			if (_variableGroup != null)
			{
				empty += _variableGroup.ToString();
			}
			return empty;
		}
	}
}
