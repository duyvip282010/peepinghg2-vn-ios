using UnityEngine;

public class AddTorqueOnStart : MonoBehaviour
{
	public float RandonAmmount;

	private void Start()
	{
		gameObject.GetComponent<Rigidbody>().AddTorque(Random.Range(0f - RandonAmmount, RandonAmmount), Random.Range(0f - RandonAmmount, RandonAmmount), Random.Range(0f - RandonAmmount, RandonAmmount));
	}
}
