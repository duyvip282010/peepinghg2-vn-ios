using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.Timeline.Comic
{
	[Serializable]
	public class ComicClip : PlayableAsset, ITimelineClipAsset
	{
		public enum ComicAction
		{
			[InspectorName("顯示漫畫頁")]
			ShowPage = 0,
			[InspectorName("播放分鏡格")]
			PlayPanel = 1,
			[InspectorName("關閉漫畫頁")]
			HidePage = 2
		}

		public const float DefaultClipDuration = 0.5f;

		[Tooltip("這個 clip 要做什麼")]
		public ComicAction Action = ComicAction.PlayPanel;

		[Tooltip("漫畫 ID（comic_catalog）")]
		public string ComicId;

		[Tooltip("要打開的分鏡格（物件名稱）。勾了「關掉目前在場上的分鏡格」時可留空＝只關不開")]
		public string PanelId;

		[Tooltip("打開這格前先立刻關掉其他已打開的格子")]
		public bool CloseCurrentPanels;

		[Tooltip("顯示漫畫頁的淡入秒數／關閉漫畫頁的淡出秒數")]
		public float FadeDuration = 0.3f;

		public ClipCaps clipCaps => ClipCaps.None;

		public override double duration => 0.5;

		public bool IsCloseOnly
		{
			get
			{
				if (Action == ComicAction.PlayPanel && string.IsNullOrEmpty(PanelId))
				{
					return CloseCurrentPanels;
				}
				return false;
			}
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			ScriptPlayable<ComicBehaviour> scriptPlayable = ScriptPlayable<ComicBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().Clip = this;
			return scriptPlayable;
		}

		public string GetLabel()
		{
			switch (Action)
			{
			case ComicAction.ShowPage:
				if (!string.IsNullOrEmpty(ComicId))
				{
					return "顯示 " + ComicId;
				}
				return "顯示漫畫頁（未設定）";
			case ComicAction.HidePage:
				return "關閉漫畫頁";
			default:
				if (IsCloseOnly)
				{
					return "關掉分鏡格";
				}
				if (string.IsNullOrEmpty(PanelId))
				{
					return "分鏡格（未設定）";
				}
				if (!CloseCurrentPanels)
				{
					return PanelId;
				}
				return "關掉其他→" + PanelId;
			}
		}
	}
}
