using System.Collections;
using UnityEngine;

public class TextureManager : MonoBehaviour
{
	public Texture2D faceAtual;

	public GameObject toonix;

	public Texture2D Ocioso;

	public Texture2D Feliz;

	public Texture2D Pulando;

	public Texture2D Standard;

	public Texture2D Caindo;

	public Texture2D Levantando;

	public Texture2D Desequilibrar;

	public Texture2D AssustadoDir;

	public Texture2D AssustadoEsq;

	public Texture2D CutucoOlhoDir;

	public Texture2D CutucoOlhoEsq;

	public Texture2D Triste;

	public Texture2D CaiBuraco;

	public Texture2D Tomando;

	public Texture2D Espirro;

	public Texture2D assustando;

	public Texture2D tocaTela;

	public int tex_a_mudar = 2;

	public Texture2D Flores;

	public Texture2D Bolinhas;

	public Texture2D Listras;

	public Material txtMaterialUm;

	public Material txtMaterialDois;

	public Color corPreenchimento;

	public Material txtMaterialPreenchimento;

	public Material txtMaterialBase;

	public bool changePreen;

	public GameObject MainCan;

	public bool decreaseUm;

	public bool increaseUm;

	public bool decreaseDois;

	public bool increaseDois;

	private void Start()
	{
		Material[] mats = toonix.GetComponent<Renderer>().materials;
		txtMaterialBase = mats[0];
		txtMaterialPreenchimento = mats[1];
		if (!txtMaterialBase.HasProperty("_MainTex") || txtMaterialBase.GetTexture("_MainTex") == null)
		{
			txtMaterialBase.SetTexture("_MainTex", Texture2D.whiteTexture);
		}
		setFace();
	}

	public void changeColor()
	{
		corPreenchimento = txtMaterialPreenchimento.GetColor("_Color");
		changePreen = true;
	}

	public void changeTexture(string tex)
	{
		switch (tex)
		{
		case "Flores":
			setTexture(Flores);
			break;
		case "Bolinhas":
			setTexture(Bolinhas);
			break;
		case "Listras":
			setTexture(Listras);
			break;
		}
	}

	public void setTexture(Texture2D tx)
	{
		if (tex_a_mudar == 2)
		{
			txtMaterialDois.mainTexture = tx;
			decreaseUm = true;
			increaseDois = true;
			tex_a_mudar = 1;
		}
		else
		{
			txtMaterialUm.mainTexture = tx;
			decreaseDois = true;
			increaseUm = true;
			tex_a_mudar = 2;
		}
	}

	public void changeFace(string face)
	{
		switch (face)
		{
		case "Ocioso":
			faceAtual = Ocioso;
			setFace();
			break;
		case "Feliz":
			faceAtual = Feliz;
			setFace();
			break;
		case "Pulando":
			faceAtual = Feliz;
			setFace();
			break;
		case "Standard":
			faceAtual = Standard;
			setFace();
			break;
		case "Caindo":
			faceAtual = Caindo;
			setFace();
			break;
		case "Levantando":
			faceAtual = Levantando;
			setFace();
			break;
		case "Desequilibrar":
			faceAtual = Desequilibrar;
			setFace();
			break;
		case "AssustadoDir":
			faceAtual = AssustadoDir;
			setFace();
			break;
		case "AssustadoEsq":
			faceAtual = AssustadoEsq;
			setFace();
			break;
		case "CutucoEsq":
			faceAtual = CutucoOlhoDir;
			setFace();
			break;
		case "CutucoDir":
			faceAtual = CutucoOlhoEsq;
			setFace();
			break;
		case "Triste":
			faceAtual = Triste;
			setFace();
			break;
		case "CaiBuraco":
			faceAtual = CaiBuraco;
			setFace();
			break;
		case "Tomando":
			faceAtual = Tomando;
			setFace();
			break;
		case "Espirro":
			faceAtual = Espirro;
			setFace();
			break;
		case "Assustando":
			faceAtual = assustando;
			setFace();
			break;
		case "TocaTela":
			faceAtual = tocaTela;
			setFace();
			break;
		default:
			faceAtual = Standard;
			setFace();
			Debug.LogError("Nao existe Face, foi definida a Standard");
			break;
		}
	}

	public void setFace()
	{
		if (txtMaterialBase == null || txtMaterialPreenchimento == null)
		{
			Material[] mats = toonix.GetComponent<Renderer>().materials;
			txtMaterialBase = mats[0];
			txtMaterialPreenchimento = mats[1];
		}
		txtMaterialPreenchimento.mainTexture = faceAtual;
		txtMaterialBase.SetTexture("_FaceTex", faceAtual);
		txtMaterialBase.SetFloat("_FaceOn", faceAtual != null ? 1f : 0f);
	}

	public IEnumerator faceCaiLevanta()
	{
		changeFace("Caindo");
		yield return new WaitForSeconds(0.7f);
		changeFace("Levantando");
	}

	public IEnumerator faceTocaTela()
	{
		changeFace("Standard");
		yield return new WaitForSeconds(1.7f);
		changeFace("Ocioso");
		yield return new WaitForSeconds(1.7f);
		changeFace("TocaTela");
		yield return new WaitForSeconds(0.3f);
		tremeTela();
		yield return new WaitForSeconds(1.7f);
		changeFace("Standard");
	}

	public IEnumerator espirro()
	{
		changeFace("Espirro");
		yield return new WaitForSeconds(0.7f);
		changeFace("Desequilibrar");
		yield return new WaitForSeconds(0.5f);
		changeFace("Espirro");
		yield return new WaitForSeconds(0.5f);
		changeFace("Desequilibrar");
		yield return new WaitForSeconds(0.5f);
		changeFace("Espirro");
		yield return new WaitForSeconds(0.5f);
		changeFace("Desequilibrar");
		yield return new WaitForSeconds(0.8f);
		changeFace("Standard");
	}

	public IEnumerator assustandoAnim()
	{
		changeFace("Assustando");
		yield return new WaitForSeconds(3f);
		changeFace("Feliz");
		yield return new WaitForSeconds(5f);
		changeFace("Standard");
	}

	private void tremeTela()
	{
		iTween.ShakeRotation(MainCan, iTween.Hash("amount", new Vector3(0.5f, 0.5f, 0.5f), "time", 1));
	}
}
