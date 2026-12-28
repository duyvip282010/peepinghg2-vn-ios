using System;
using System.Diagnostics;
using UnityEngine;

public static class PPLog
{
	public const PPLogLevel CompiledFloor = PPLogLevel.Warning;

	public const PPLogLevel DefaultMinLevel = PPLogLevel.Info;

	public const PPLogLevel MaxMinLevel = PPLogLevel.Error;

	private const string PrefsKey = "PeepingHG2.PPLog.MinLevel";

	private static volatile int s_MinLevel = (int)Clamp(PPLogLevel.Info);

	public static PPLogLevel MinLevel
	{
		get
		{
			return (PPLogLevel)s_MinLevel;
		}
		set
		{
			s_MinLevel = (int)Clamp(value);
			PlayerPrefs.SetInt("PeepingHG2.PPLog.MinLevel", s_MinLevel);
			PlayerPrefs.Save();
		}
	}

	public static bool IsEnabled(PPLogLevel level)
	{
		if (level < PPLogLevel.Error)
		{
			return (int)level >= s_MinLevel;
		}
		return true;
	}

	private static PPLogLevel Clamp(PPLogLevel level)
	{
		if (level < PPLogLevel.Warning)
		{
			return PPLogLevel.Warning;
		}
		if (level > PPLogLevel.Error)
		{
			return PPLogLevel.Error;
		}
		return level;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	public static void LoadSavedLevel()
	{
		s_MinLevel = (int)Clamp((PPLogLevel)PlayerPrefs.GetInt("PeepingHG2.PPLog.MinLevel", 2));
		UnityEngine.Debug.Log($"[PPLog] 編譯下限 {PPLogLevel.Warning}，執行期門檻 {MinLevel}");
	}

	[HideInCallstack]
	[Conditional("UNITY_EDITOR")]
	[Conditional("PP_LOG_TRACE")]
	public static void Trace(object message, UnityEngine.Object context = null)
	{
		if (IsEnabled(PPLogLevel.Trace))
		{
			UnityEngine.Debug.Log(message, context);
		}
	}

	[HideInCallstack]
	[Conditional("UNITY_EDITOR")]
	[Conditional("PP_LOG_TRACE")]
	[Conditional("PP_LOG_DEBUG")]
	public static void Debug(object message, UnityEngine.Object context = null)
	{
		if (IsEnabled(PPLogLevel.Debug))
		{
			UnityEngine.Debug.Log(message, context);
		}
	}

	[HideInCallstack]
	[Conditional("UNITY_EDITOR")]
	[Conditional("PP_LOG_TRACE")]
	[Conditional("PP_LOG_DEBUG")]
	[Conditional("PP_LOG_INFO")]
	public static void Info(object message, UnityEngine.Object context = null)
	{
		if (IsEnabled(PPLogLevel.Info))
		{
			UnityEngine.Debug.Log(message, context);
		}
	}

	[HideInCallstack]
	public static void Warning(object message, UnityEngine.Object context = null)
	{
		if (IsEnabled(PPLogLevel.Warning))
		{
			UnityEngine.Debug.LogWarning(message, context);
		}
	}

	[HideInCallstack]
	public static void Error(object message, UnityEngine.Object context = null)
	{
		UnityEngine.Debug.LogError(message, context);
	}

	[HideInCallstack]
	public static void Fatal(object message, UnityEngine.Object context = null)
	{
		UnityEngine.Debug.LogError("[FATAL] " + message, context);
	}

	[HideInCallstack]
	public static void Exception(Exception exception, UnityEngine.Object context = null)
	{
		UnityEngine.Debug.LogException(exception, context);
	}
}
