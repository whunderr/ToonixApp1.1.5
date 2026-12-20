using UnityEngine;

public class Globals
{
	private static Globals Instance = new Globals();

	public int curValue;

	public bool changinSide;

	public bool posDefault;

	public bool posEsquerda;

	public bool posDireita;

	public bool posCima;

	public bool animating;

	public bool distorcing;

	public bool lockMove;

	public int ttt;

	public bool Movin;

	public bool naTela;

	public Vector3 whereToComeBack;

	public bool podeIrTela;

	public static Globals getInstance
	{
		get
		{
			return Instance;
		}
	}
}
