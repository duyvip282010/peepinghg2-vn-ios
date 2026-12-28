using Pathfinding.Graphs.Grid;
using Pathfinding.Graphs.Grid.Rules;
using Pathfinding.Serialization;
using Pathfinding.Util;
using Unity.Collections;
using UnityEngine;

namespace PeepingHG2.Character
{
	[Preserve]
	public class GridGraphRule_CapsuleClearance2D : GridGraphRule
	{
		[JsonMember]
		public Vector2 size = new Vector2(0.95f, 0.45f);

		[JsonMember]
		public CapsuleDirection2D direction = CapsuleDirection2D.Horizontal;

		private static readonly Collider2D[] _results = new Collider2D[1];

		public override void Register(GridGraphRules rules)
		{
			rules.AddMainThreadPass(Pass.BeforeConnections, (GridGraphRules.Context context) =>
			{
				GraphCollision collision = context.graph.collision;
				if (collision.collisionCheck)
				{
					ContactFilter2D contactFilter = new ContactFilter2D
					{
						layerMask = collision.mask,
						useLayerMask = true,
						useTriggers = false
					};
					NativeArray<Vector3> positions = context.data.nodes.positions;
					NativeArray<bool> walkable = context.data.nodes.walkable;
					for (int i = 0; i < walkable.Length; i++)
					{
						if (walkable[i] && Physics2D.OverlapCapsule(positions[i], size, direction, 0f, contactFilter, _results) > 0)
						{
							walkable[i] = false;
						}
					}
				}
			});
		}
	}
}
