using UnityEngine;

namespace PeepingHG2.Event
{
	public delegate void PPObjectEvent<T>(T obj) where T : Object;
}
