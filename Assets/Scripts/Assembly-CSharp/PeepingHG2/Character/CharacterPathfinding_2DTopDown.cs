using System;
using LuXuan.Character;
using Pathfinding;
using PeepingHG2.Event;
using R3;
using UnityEngine;

namespace PeepingHG2.Character
{
	public class CharacterPathfinding_2DTopDown : ICharacterPathfinding, IDisposable
	{
		private readonly ICharacterMovement _movement;

		private readonly Seeker _seeker;

		private readonly AutoRepathPolicy _autoRepathPolicy = new AutoRepathPolicy();

		private Path _path;

		private int _currentWaypointIndex;

		private readonly IDisposable _updateDisposable;

		private PPSimpleEvent _onReachDestination;

		public float NextWaypointDistance { get; private set; }

		public float ReachDistance { get; private set; }

		public Vector3 Destination { get; private set; } = Vector3.positiveInfinity;

		public bool IsSearching { get; private set; }

		public bool HasPath
		{
			get
			{
				if (!IsSearching)
				{
					return _path != null;
				}
				return true;
			}
		}

		public bool ReachedEndOfPath => _currentWaypointIndex >= _path.vectorPath.Count;

		public CharacterPathfinding_2DTopDown(ICharacterMovement movement, Seeker seeker, float nextWaypointDistance, float reachDistance)
		{
			_movement = movement;
			_seeker = seeker;
			NextWaypointDistance = nextWaypointDistance;
			ReachDistance = reachDistance;
			_updateDisposable = Observable.EveryUpdate(UnityFrameProvider.Update).Subscribe((Unit _) =>
			{
				OnUpdate();
			});
		}

		public void Dispose()
		{
			_updateDisposable.Dispose();
		}

		public void SearchPath(Vector3 destination)
		{
			SearchPath(destination, null);
		}

		public void SearchPath(Vector3 destination, PPSimpleEvent onReachDestination = null)
		{
			if (_autoRepathPolicy.ShouldRecalculatePath(_movement.Position, 0f, destination, Time.time))
			{
				IsSearching = true;
				Destination = destination;
				_onReachDestination = onReachDestination;
				SetPath(ABPath.Construct(_movement.Position, Destination));
			}
		}

		private void SetPath(Path path)
		{
			if (path == null)
			{
				StopSearchPath();
				StopMove();
				return;
			}
			if (path.PipelineState == PathState.Created)
			{
				_seeker.CancelCurrentPathRequest();
				_seeker.StartPath(path, OnPathComplete);
				_autoRepathPolicy.DidRecalculatePath(Destination, Time.time);
				return;
			}
			if (path.PipelineState >= PathState.Returning)
			{
				if (_seeker.GetCurrentPath() != path)
				{
					_seeker.CancelCurrentPathRequest();
				}
				OnPathComplete(path);
				return;
			}
			throw new ArgumentException("[CharacterAstarAI_2DTopDown.SetPath] 你不能使用已經在計算或已開始計算的路徑來呼叫 SetPath() 方法。請確認你使用的路徑狀態是路徑計算尚未開始，否則會出錯。");
		}

		private void OnPathComplete(Path p)
		{
			p.Claim(this);
			_path?.Release(this);
			if (!p.error)
			{
				_path = p;
				_currentWaypointIndex = 1;
			}
			IsSearching = false;
		}

		public void StopSearchPath()
		{
			IsSearching = false;
			_onReachDestination = null;
			_seeker.CancelCurrentPathRequest();
			_autoRepathPolicy.Reset();
			if (_path != null)
			{
				_path.Release(this);
				_path = null;
			}
		}

		public void StopMove()
		{
			_movement.StopMove();
		}

		private void OnUpdate()
		{
			if (!IsSearching)
			{
				MovementUpdate();
			}
		}

		private void MovementUpdate()
		{
			if (_path == null)
			{
				return;
			}
			if (ReachedEndOfPath || Vector3.Distance(_movement.Position, Destination) < ReachDistance)
			{
				PPSimpleEvent onReachDestination = _onReachDestination;
				StopSearchPath();
				_movement.StopMove();
				onReachDestination?.Invoke();
				return;
			}
			Vector3 normalized = (_path.vectorPath[_currentWaypointIndex] - _movement.Position).normalized;
			_movement.Move(normalized);
			Vector3 vector = _path.vectorPath[_currentWaypointIndex];
			Vector3 lhs = vector - _movement.Position;
			float num = ((_currentWaypointIndex == _path.vectorPath.Count - 1) ? NextWaypointDistance : (NextWaypointDistance * NextWaypointDistance));
			bool flag = Vector3.Dot(lhs, vector - _path.vectorPath[_currentWaypointIndex - 1]) <= 0f;
			if ((lhs.sqrMagnitude < num) | flag)
			{
				_currentWaypointIndex++;
			}
		}
	}
}
