using System.Collections.Generic;
using UnityEngine;

public class ShakeManager : MonoBehaviour
{
	private Vector3 acelnorm;

	private float aclX;

	private float aclY;

	private float aclZ;

	private float accelZ;

	private List<float> deltaZ = new List<float>();

	public float tempoRot;

	public AnimManager AnimationManager;

	public Transform model;

	public static bool naEsquerda;

	public static bool naDireita;

	public static bool noDefault = true;

	public static bool noTeto;

	public Texture2D[] fundos = new Texture2D[3];

	public GameObject fundo;

	public Texture2D[] boxes;

	public Renderer box;

	private void Start()
	{
		for (int i = 0; i < 10; i++)
		{
			deltaZ.Add(accelZ);
		}
	}

	private void Update()
	{
		Globals.getInstance.posDefault = noDefault;
		Globals.getInstance.posDireita = naDireita;
		Globals.getInstance.posEsquerda = naEsquerda;
		Globals.getInstance.posCima = noTeto;
		AccelerationHelper.OnUpdate();
		acelnorm = Vector3.Normalize(AccelerationHelper.Acceleration);
		aclX = 0f - acelnorm.y;
		aclY = acelnorm.x;
		aclZ = acelnorm.z;
		accelZ = Input.acceleration.z;
		deltaZ.RemoveAt(0);
		deltaZ.Add(accelZ);
		bool spaceShake = Input.GetKeyDown(KeyCode.Space);
		if (Mathf.Sqrt(Input.acceleration.x * Input.acceleration.x + Input.acceleration.y * Input.acceleration.y + Input.acceleration.z * Input.acceleration.z) >= 2.5f || Input.GetKeyDown("c") || spaceShake)
		{
			int num = Random.Range(0, fundos.Length);
			fundo.gameObject.GetComponent<Renderer>().material.mainTexture = fundos[num];
			box.material.mainTexture = boxes[num];
			if (TutorialToonix.index == 1)
			{
				TutorialToonix.action[1] = true;
			}
		}
		float num2 = 0f;
		float num3 = 0f;
		for (int i = 0; i < deltaZ.Count / 2; i++)
		{
			num2 += deltaZ[i];
			num3 += deltaZ[i + deltaZ.Count / 2];
		}
		num2 /= (float)(deltaZ.Count / 2);
		num3 /= (float)(deltaZ.Count / 2);
		float num4 = num3 - num2;
		if (Mathf.Abs(num4) > 1.25f || spaceShake)
		{
			if (spaceShake ? (Random.Range(0, 2) == 0) : (num4 <= 0f))
			{
				AnimationManager.recebeStatus("CairTraz");
			}
			else
			{
				AnimationManager.recebeStatus("CairFrente");
			}
			for (int j = 0; j < deltaZ.Count; j++)
			{
				deltaZ[j] = aclZ;
			}
		}
		else
		{
			if (!(Mathf.Abs(num4) < 0.5f) || !(AnimManager.status != "CairTraz") || !(AnimManager.status != "CairFrente"))
			{
				return;
			}
			if (((aclX >= 0.5f && aclY >= -0.2f && aclY <= 0.2f) || Input.GetKeyDown("r")) && Globals.getInstance.ttt != 5)
			{
				if (noDefault)
				{
					padraoParaDireita();
				}
				if (naEsquerda)
				{
					esquerdaParaDireta();
				}
				if (noTeto)
				{
					cimaParaDireita();
				}
				falseBools();
				naDireita = true;
			}
			if (((aclX <= -0.5f && aclY >= -0.2f && aclY <= 0.2f) || Input.GetKeyDown("t")) && Globals.getInstance.ttt != 5)
			{
				if (noDefault)
				{
					padraoParaEsquerda();
				}
				if (naDireita)
				{
					direitaParaEsquerda();
				}
				if (noTeto)
				{
					cimaParaEsquerda();
				}
				falseBools();
				naEsquerda = true;
			}
			if (((aclX >= -0.2f && aclX <= 0.2f && aclY < -0.5f) || Input.GetKeyDown("y")) && Globals.getInstance.ttt != 5)
			{
				if (naEsquerda)
				{
					esquerdaParaPadrao();
				}
				if (naDireita)
				{
					direitaParaPadrao();
				}
				if (noTeto)
				{
					cimaParaPadrao();
				}
				falseBools();
				noDefault = true;
			}
			if (((aclY >= 0.5f && aclX < 0.2f && aclX > -0.2f) || Input.GetKeyDown("e")) && Globals.getInstance.ttt != 5)
			{
				if (noDefault)
				{
					padraoParaCima();
				}
				if (naEsquerda)
				{
					esquerdaParaCima();
				}
				if (naDireita)
				{
					direitaParaCima();
				}
				falseBools();
				noTeto = true;
			}
		}
	}

	private void setToIdle()
	{
		AnimationManager.recebeStatus("idle");
		Globals.getInstance.changinSide = true;
	}

	private void falseBools()
	{
		naEsquerda = false;
		naDireita = false;
		noDefault = false;
		noTeto = false;
	}

	private void padraoParaEsquerda()
	{
		if (Globals.getInstance.ttt != 5)
		{
			AnimationManager.recebeStatus("CairLevantarInvertido");
			iTween.MoveTo(model.gameObject, iTween.Hash("path", iTweenPath.GetPath("Default->Esquerda"), "time", 0.2f));
			iTween.RotateTo(model.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 90f), "time", tempoRot));
		}
	}

	private void padraoParaCima()
	{
		if (Globals.getInstance.ttt != 5)
		{
			AnimationManager.recebeStatus("CairLevantar");
			iTween.MoveTo(model.gameObject, iTween.Hash("path", iTweenPath.GetPath("Default->Cima"), "time", 0.2f));
			iTween.RotateTo(model.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 180f), "time", tempoRot));
		}
	}

	private void padraoParaDireita()
	{
		if (Globals.getInstance.ttt != 5)
		{
			AnimationManager.recebeStatus("CairLevantar");
			iTween.MoveTo(model.gameObject, iTween.Hash("path", iTweenPath.GetPath("Default->Direita"), "time", 0.2f));
			iTween.RotateTo(model.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 270f), "time", tempoRot));
		}
	}

	private void esquerdaParaPadrao()
	{
		if (Globals.getInstance.ttt != 5)
		{
			AnimationManager.recebeStatus("CairLevantar");
			iTween.MoveTo(model.gameObject, iTween.Hash("path", iTweenPath.GetPath("Esquerda->Default"), "time", 0.2f));
			iTween.RotateTo(model.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 0f), "time", tempoRot));
		}
	}

	private void esquerdaParaDireta()
	{
		if (Globals.getInstance.ttt != 5)
		{
			AnimationManager.recebeStatus("CairLevantar");
			iTween.MoveTo(model.gameObject, iTween.Hash("path", iTweenPath.GetPath("Esquerda->Direita"), "time", 0.2f));
			iTween.RotateTo(model.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 270f), "time", tempoRot));
		}
	}

	private void esquerdaParaCima()
	{
		if (Globals.getInstance.ttt != 5)
		{
			AnimationManager.recebeStatus("CairLevantarInvertido");
			iTween.MoveTo(model.gameObject, iTween.Hash("path", iTweenPath.GetPath("Esquerda->Cima"), "time", 0.2f));
			iTween.RotateTo(model.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 180f), "time", tempoRot));
		}
	}

	private void direitaParaPadrao()
	{
		if (Globals.getInstance.ttt != 5)
		{
			AnimationManager.recebeStatus("CairLevantarInvertido");
			iTween.MoveTo(model.gameObject, iTween.Hash("path", iTweenPath.GetPath("Direita->Default"), "time", 0.2f));
			iTween.RotateTo(model.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 0f), "time", tempoRot));
		}
	}

	private void direitaParaEsquerda()
	{
		if (Globals.getInstance.ttt != 5)
		{
			AnimationManager.recebeStatus("CairLevantar");
			iTween.MoveTo(model.gameObject, iTween.Hash("path", iTweenPath.GetPath("Direita->Esquerda"), "time", 0.2f));
			iTween.RotateTo(model.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 90f), "time", tempoRot));
		}
	}

	private void direitaParaCima()
	{
		if (Globals.getInstance.ttt != 5)
		{
			AnimationManager.recebeStatus("CairLevantar");
			iTween.MoveTo(model.gameObject, iTween.Hash("path", iTweenPath.GetPath("Direita->Cima"), "time", 0.2f));
			iTween.RotateTo(model.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 180f), "time", tempoRot));
		}
	}

	private void cimaParaPadrao()
	{
		if (Globals.getInstance.ttt != 5)
		{
			AnimationManager.recebeStatus("CairLevantar");
			iTween.MoveTo(model.gameObject, iTween.Hash("path", iTweenPath.GetPath("Cima->Default"), "time", 0.2f));
			iTween.RotateTo(model.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 0f), "time", tempoRot));
		}
	}

	private void cimaParaDireita()
	{
		if (Globals.getInstance.ttt != 5)
		{
			AnimationManager.recebeStatus("CairLevantarInvertido");
			iTween.MoveTo(model.gameObject, iTween.Hash("path", iTweenPath.GetPath("Cima->Direita"), "time", 0.2f));
			iTween.RotateTo(model.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 270f), "time", tempoRot));
		}
	}

	private void cimaParaEsquerda()
	{
		if (Globals.getInstance.ttt != 5)
		{
			AnimationManager.recebeStatus("CairLevantar");
			iTween.MoveTo(model.gameObject, iTween.Hash("path", iTweenPath.GetPath("Cima->Esquerda"), "time", 0.2f));
			iTween.RotateTo(model.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 90f), "time", tempoRot));
		}
	}
}
