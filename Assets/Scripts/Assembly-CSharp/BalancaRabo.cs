using UnityEngine;

public class BalancaRabo : MonoBehaviour
{
	private void Start()
	{
		iTween.RotateTo(base.gameObject, iTween.Hash("z", 325f, "time", 1f, "looptype", iTween.LoopType.pingPong, "easetype", "linear"));
	}
}
