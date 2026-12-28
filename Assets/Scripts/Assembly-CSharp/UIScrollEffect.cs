using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UIScrollEffect : BaseMeshEffect
{
	[Header("滾動速度")]
	public float scrollSpeedX = 0.5f;

	public float scrollSpeedY;

	private float currentOffsetX;

	private float currentOffsetY;

	private Image img;

	protected override void Start()
	{
		base.Start();
		img = GetComponent<Image>();
	}

	private void Update()
	{
		if (img != null && (scrollSpeedX != 0f || scrollSpeedY != 0f))
		{
			currentOffsetX += scrollSpeedX * Time.deltaTime;
			currentOffsetY += scrollSpeedY * Time.deltaTime;
			currentOffsetX %= 1f;
			currentOffsetY %= 1f;
			img.SetVerticesDirty();
		}
	}

	public override void ModifyMesh(VertexHelper vh)
	{
		if (IsActive() && vh.currentVertCount != 0)
		{
			UIVertex vertex = default;
			for (int i = 0; i < vh.currentVertCount; i++)
			{
				vh.PopulateUIVertex(ref vertex, i);
				vertex.uv0.x += currentOffsetX;
				vertex.uv0.y += currentOffsetY;
				vh.SetUIVertex(vertex, i);
			}
		}
	}
}
