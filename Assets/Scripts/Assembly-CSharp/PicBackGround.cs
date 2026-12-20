using UnityEngine;

public class PicBackGround : MonoBehaviour
{
	public string[] backPath;

	private Texture text;

	private int index;

	private void Awake()
	{
		index = 0;
		base.GetComponent<Renderer>().material.mainTexture = (text = (Texture)Resources.Load(backPath[index], typeof(Texture)));
	}

	private void OnDestroy()
	{
		Resources.UnloadAsset(text);
	}

	private void Update()
	{
		if (Mouse.State == Mouse.States.startPress && Mouse.Hit.collider == base.GetComponent<Collider>())
		{
			index++;
			if (index >= backPath.Length)
			{
				index = 0;
			}
			Resources.UnloadAsset(text);
			text = (Texture)Resources.Load(backPath[index], typeof(Texture));
			base.GetComponent<Renderer>().material.mainTexture = text;
			if (TutorialBuilder.index == 0)
			{
				TutorialBuilder.action[0] = true;
			}
		}
	}
}
