using UnityEngine;

namespace PeepingHG2.View
{
	public class PPCharacterCheckNeedShow : MonoBehaviour
	{
		public PPCharacterCheckNeedShowData[] NeedShowIndex;

		public bool AlwaysShow;

		public void CheckNeedShow(int index)
		{
			bool flag = false;
			PPCharacterCheckNeedShowData[] needShowIndex = NeedShowIndex;
			foreach (PPCharacterCheckNeedShowData pPCharacterCheckNeedShowData in needShowIndex)
			{
				if (pPCharacterCheckNeedShowData.Index == index)
				{
					transform.position = pPCharacterCheckNeedShowData.Position;
					flag = true;
					break;
				}
			}
			gameObject.SetActive(flag || AlwaysShow);
		}
	}
}
