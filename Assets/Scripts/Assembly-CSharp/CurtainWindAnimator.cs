using System;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class CurtainWindAnimator : MonoBehaviour
{
	[Header("風速與幅度")]
	public float windSpeed = 3f;

	public float windAmplitude = 0.2f;

	public float waveLength = 1f;

	private Mesh originalMesh;

	private Mesh clonedMesh;

	private Vector3[] originalVertices;

	private Vector3[] displacedVertices;

	private float meshHeight = 1f;

	private float minY = float.MaxValue;

	private bool isInitialized;

	private void Start()
	{
		MeshFilter component = GetComponent<MeshFilter>();
		if (component == null || component.sharedMesh == null)
		{
			Debug.LogError("找不到 MeshFilter 或網格！");
			return;
		}
		originalMesh = component.sharedMesh;
		clonedMesh = new Mesh();
		clonedMesh.name = originalMesh.name + "_CustomWind";
		clonedMesh.vertices = originalMesh.vertices;
		clonedMesh.triangles = originalMesh.triangles;
		clonedMesh.uv = originalMesh.uv;
		clonedMesh.normals = originalMesh.normals;
		clonedMesh.colors = originalMesh.colors;
		clonedMesh.tangents = originalMesh.tangents;
		component.mesh = clonedMesh;
		originalVertices = originalMesh.vertices;
		displacedVertices = new Vector3[originalVertices.Length];
		float num = float.MinValue;
		Vector3[] array = originalVertices;
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector = array[i];
			if (vector.y > num)
			{
				num = vector.y;
			}
			if (vector.y < minY)
			{
				minY = vector.y;
			}
		}
		meshHeight = num - minY;
		if (meshHeight <= 0f)
		{
			meshHeight = 1f;
		}
		isInitialized = true;
	}

	private void Update()
	{
		if (!isInitialized)
		{
			return;
		}
		float num = Time.time * windSpeed;
		for (int i = 0; i < originalVertices.Length; i++)
		{
			Vector3 vector = originalVertices[i];
			float value = (meshHeight - (vector.y - minY)) / meshHeight;
			value = Mathf.Clamp01(value);
			value = Mathf.Pow(value, 1.5f);
			float num2 = Mathf.Sin(num + vector.y * waveLength) * windAmplitude;
			displacedVertices[i] = new Vector3(vector.x, vector.y, vector.z + num2 * value);
		}
		clonedMesh.vertices = displacedVertices;
		try
		{
			clonedMesh.RecalculateNormals();
			clonedMesh.RecalculateBounds();
		}
		catch (Exception)
		{
		}
	}
}
