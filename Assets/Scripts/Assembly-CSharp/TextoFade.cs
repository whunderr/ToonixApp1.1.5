using UnityEngine;

public class TextoFade : MonoBehaviour
{
	private void Start()
	{
		Color color = base.GetComponent<Renderer>().material.color;
		color.a = 0f;
		base.gameObject.GetComponent<Renderer>().material.SetColor("_Color", color);
		base.gameObject.AddComponent<Rigidbody>();
		base.GetComponent<Rigidbody>().isKinematic = true;
		base.GetComponent<Rigidbody>().useGravity = false;
	}

	private void OnTriggerEnter(Collider trig)
	{
		if (trig.transform.name == "_FadeArea")
		{
			iTween.FadeTo(base.gameObject, iTween.Hash("amount", 1, "time", 0.3f));
		}
	}

	private void OnTriggerExit(Collider trig)
	{
		if (trig.transform.name == "_FadeArea")
		{
			iTween.FadeTo(base.gameObject, iTween.Hash("amount", 0, "time", 0.3f));
		}
	}
}
