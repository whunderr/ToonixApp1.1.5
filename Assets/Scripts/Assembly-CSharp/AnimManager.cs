using System.Collections;
using UnityEngine;

public class AnimManager : MonoBehaviour
{
	public static string status;

	public static string oldStatus;

	public Transform toonix;

	public Renderer toonixRender;

	public bool moving;

	public AudioClip som;

	public GameObject self;

	public TextureManager tm;

	public AnimCounter animCounter;

	public Transform pointDefault;

	public Transform pointEsquerda;

	public Transform pointDireita;

	public Transform pointCima;

	public GameObject pointBackDefault;

	public GameObject pointBackEsquerda;

	public GameObject pointBackDireita;

	public GameObject pointBackCima;

	public GameObject pointFrontDefault;

	public GameObject pointFrontEsquerda;

	public GameObject pointFrontDireita;

	public GameObject pointFrontCima;

	public Vector3 orPosDefault = new Vector3(0f, -0.3969108f, 0f);

	public Vector3 orPosEsquerda = new Vector3(-1.606f, 1.182f, 0f);

	public Vector3 orPosDireita = new Vector3(1.546f, 1.1769f, 0f);

	public Vector3 orPosCima = new Vector3(0f, 2.697f, 0f);

	public Vector3 camOrPos;

	public Transform espDef1;

	public Transform espDef2;

	public Transform espDef3;

	public Transform espCim1;

	public Transform espCim2;

	public Transform espCim3;

	public Transform espEsq1;

	public Transform espEsq2;

	public Transform espEsq3;

	public Transform espDir1;

	public Transform espDir2;

	public Transform espDir3;

	public Vector3 orPos;

	public Vector3 orRot;

	public Vector3 rotBack;

	public float timi;

	public int nivelTedio;

	public float animSpeed;

	public bool backinup;

	public bool topingup;

	public bool HabilitarOrdemAnims;

	public GameObject Juice;

	public GameObject ParticleChuva;

	public GameObject Chuva;

	public GameObject PocaDagua;

	public GameObject SombraToonix;

	public GameObject MainCam;

	public bool foraCentro;

	private string anim01 = string.Empty;

	private string anim02 = string.Empty;

	private string anim03 = string.Empty;

	private string anim04 = string.Empty;

	private string anim05 = string.Empty;

	private string anim06 = string.Empty;

	private string anim07 = string.Empty;

	private string anim08 = string.Empty;

	private string anim09 = string.Empty;

	private string anim10 = string.Empty;

	private string anim11 = string.Empty;

	private string anim12 = string.Empty;

	private string anim13 = string.Empty;

	private string anim14 = string.Empty;

	private string anim15 = string.Empty;

	private string anim16 = string.Empty;

	private string anim17 = string.Empty;

	private string anim18 = string.Empty;

	private string anim19 = string.Empty;

	private string anim20 = string.Empty;

	private string anim21 = string.Empty;

	private string anim22 = string.Empty;

	private string anim23 = string.Empty;

	private string anim24 = string.Empty;

	private void Start()
	{
		camOrPos = MainCam.transform.position;
		toonix.GetComponent<Animation>()["Parado"].speed = animSpeed;
		toonix.GetComponent<Animation>()["TocaTela"].speed = 1.5f;
		toonix.GetComponent<Animation>()["OlhaLados"].speed = 1.5f;
		toonix.GetComponent<Animation>()["Cosquinha"].speed = animSpeed;
		toonix.GetComponent<Animation>()["CaiDireita"].speed = animSpeed;
		toonix.GetComponent<Animation>()["CaiEsquerda"].speed = animSpeed;
		toonix.GetComponent<Animation>()["Pulo"].speed = animSpeed;
		toonix.GetComponent<Animation>()["BatePe"].speed = animSpeed;
		toonix.GetComponent<Animation>()["ChamaAten"].speed = 1.5f;
		toonix.GetComponent<Animation>()["Standard"].speed = animSpeed;
		toonix.GetComponent<Animation>()["CairLevantarDir"].speed = animSpeed;
		toonix.GetComponent<Animation>()["CairLevantarEsq"].speed = animSpeed;
		toonix.GetComponent<Animation>()["RasteiraEsq"].speed = animSpeed;
		toonix.GetComponent<Animation>()["RasteiraDir"].speed = animSpeed;
		toonix.GetComponent<Animation>()["CaindoFundoDois"].speed = 1.5f;
		toonix.GetComponent<Animation>()["CaindoTelaDois"].speed = 1.5f;
		toonix.GetComponent<Animation>()["CorreDir"].speed = 1.5f;
		toonix.GetComponent<Animation>()["CorreEsq"].speed = 1.5f;
		PlayEVolta("Standard");
		anim01 = Localization.GetLocalizedTextString("30");
		anim02 = Localization.GetLocalizedTextString("31");
		anim03 = Localization.GetLocalizedTextString("32");
		anim04 = Localization.GetLocalizedTextString("33");
		anim05 = Localization.GetLocalizedTextString("34");
		anim06 = Localization.GetLocalizedTextString("35");
		anim07 = Localization.GetLocalizedTextString("36");
		anim08 = Localization.GetLocalizedTextString("37");
		anim09 = Localization.GetLocalizedTextString("38");
		anim10 = Localization.GetLocalizedTextString("39");
		anim11 = Localization.GetLocalizedTextString("40");
		anim12 = Localization.GetLocalizedTextString("41");
		anim13 = Localization.GetLocalizedTextString("42");
		anim14 = Localization.GetLocalizedTextString("43");
		anim15 = Localization.GetLocalizedTextString("44");
		anim16 = Localization.GetLocalizedTextString("45");
		anim17 = Localization.GetLocalizedTextString("46");
		anim18 = Localization.GetLocalizedTextString("47");
		anim19 = Localization.GetLocalizedTextString("48");
		anim20 = Localization.GetLocalizedTextString("49");
		anim21 = Localization.GetLocalizedTextString("50");
		anim22 = Localization.GetLocalizedTextString("51");
		anim23 = Localization.GetLocalizedTextString("52");
		anim24 = Localization.GetLocalizedTextString("53");
	}

	private void Update()
	{
		timi += Time.deltaTime;
		if (Input.GetKeyDown("f"))
		{
			recebeStatus("TocaTela");
		}
		if (Input.GetKeyDown("d"))
		{
			recebeStatus("DarSusto");
		}
		if (Input.GetKeyDown("s"))
		{
			recebeStatus("Triste");
		}
		if (Input.GetKeyDown("a"))
		{
			recebeStatus("Girar");
		}
		if (Globals.getInstance.changinSide)
		{
			return;
		}
		if (HabilitarOrdemAnims && timi > 4f)
		{
			switch (Random.Range(0, 10))
			{
			case 0:
				recebeStatus("AndarCenario");
				break;
			case 1:
				recebeStatus("Triste");
				break;
			case 2:
				recebeStatus("CairBuraco");
				break;
			case 3:
				recebeStatus("TocaTela");
				break;
			case 4:
				recebeStatus("DarSusto");
				break;
			case 5:
				recebeStatus("DarSustoDois");
				break;
			case 6:
				recebeStatus("OlhaLados");
				break;
			case 7:
				recebeStatus("BatePe");
				break;
			case 8:
				recebeStatus("ChamaAten");
				break;
			case 9:
				recebeStatus("TocaTela");
				break;
			default:
				recebeStatus("OlhaLados");
				break;
			}
		}
		if (!toonix.GetComponent<Animation>().isPlaying && !Globals.getInstance.distorcing)
		{
			Globals.getInstance.animating = false;
			timi = 0f;
			status = "Standard";
			statusManager();
		}
		if (!toonix.GetComponent<Animation>().isPlaying)
		{
			timi = 0f;
		}
	}

	private void voltarTrazCamera()
	{
		if (ShakeManager.noDefault)
		{
			iTween.MoveTo(toonix.gameObject, iTween.Hash("path", iTweenPath.GetPath("Voltar"), "time", 4f, "easetype", "linear", "delay", 0.5f));
		}
		else if (ShakeManager.naEsquerda)
		{
			iTween.MoveTo(toonix.gameObject, iTween.Hash("path", iTweenPath.GetPath("VoltarEsq"), "time", 4f, "easetype", "linear", "delay", 0.5f));
		}
		else if (ShakeManager.naDireita)
		{
			iTween.MoveTo(toonix.gameObject, iTween.Hash("path", iTweenPath.GetPath("VoltarDir"), "time", 4f, "easetype", "linear", "delay", 0.5f));
		}
		else if (ShakeManager.noTeto)
		{
			iTween.MoveTo(toonix.gameObject, iTween.Hash("path", iTweenPath.GetPath("VoltarCim"), "time", 4f, "easetype", "linear", "delay", 0.5f));
		}
	}

	private IEnumerator nadaFaz()
	{
		yield return new WaitForSeconds(5.5f);
		status = "OlhaLados";
		statusManager();
		yield return new WaitForSeconds(1.5f);
		Globals.getInstance.animating = false;
		timi = 0f;
	}

	public void statusManager()
	{
		switch (status)
		{
		case "VoltarPosIni":
			PlayEVolta("Standard");
			break;
		case "CairFrente":
			if (!(oldStatus == "CairLevantarInvertido") && !(oldStatus == "CairLevantar"))
			{
				PlayEVolta("CaindoTelaDois");
				StartCoroutine(tm.faceCaiLevanta());
				StartCoroutine(zerarTimiporTanto(2));
				animCounter.firedAnimation(anim01);
				fadeOutInSombra(toonix.GetComponent<Animation>()["CaindoTelaDois"].length / toonix.GetComponent<Animation>()["CaindoTelaDois"].speed);
				GameSong.PlaySoundOnce(18);
			}
			break;
		case "CairTraz":
			if (!(oldStatus == "CairLevantarInvertido") && !(oldStatus == "CairLevantar"))
			{
				PlayEVolta("CaindoFundoDois");
				StartCoroutine(tm.faceCaiLevanta());
				StartCoroutine(zerarTimiporTanto(2));
				animCounter.firedAnimation(anim02);
				fadeOutInSombra(toonix.GetComponent<Animation>()["CaindoFundoDois"].length / toonix.GetComponent<Animation>()["CaindoFundoDois"].speed);
				GameSong.PlaySoundOnce(18);
			}
			break;
		case "CairLevantar":
			PlayEVolta("CairLevantarDir");
			toonix.GetComponent<Animation>().Stop();
			toonix.GetComponent<Animation>().CrossFade("CairLevantarDir");
			backinup = false;
			animCounter.firedAnimation(anim03);
			StartCoroutine(zerarTimiporTanto(2));
			StartCoroutine(tm.faceCaiLevanta());
			GameSong.PlaySoundOnce(19);
			break;
		case "CairLevantarInvertido":
			PlayEVolta("CairLevantarEsq");
			toonix.GetComponent<Animation>().Stop();
			toonix.GetComponent<Animation>().CrossFade("CairLevantarEsq");
			backinup = false;
			animCounter.firedAnimation(anim03);
			StartCoroutine(zerarTimiporTanto(2));
			StartCoroutine(tm.faceCaiLevanta());
			GameSong.PlaySoundOnce(19);
			break;
		case "Pulo":
			if (!(oldStatus == status))
			{
				PlayEVolta("Pulo");
				animCounter.firedAnimation(anim04);
				StartCoroutine(zerarTimiporTanto(2));
				tm.changeFace("Pulando");
				if (TutorialToonix.index == 2)
				{
					TutorialToonix.action[2] = true;
				}
			}
			break;
		case "Cocegas":
		{
			animCounter.firedAnimation(anim05);
			timi = 0f;
			toonix.GetComponent<Animation>().CrossFade("Cosquinha");
			timi = 0f;
			iTween.Stop(toonix.gameObject);
			Vector3 vector = orPosDefault;
			if (ShakeManager.noTeto)
			{
				vector = orPosCima;
			}
			else if (ShakeManager.naDireita)
			{
				vector = orPosDireita;
			}
			else if (ShakeManager.naEsquerda)
			{
				vector = orPosEsquerda;
			}
			iTween.MoveTo(toonix.gameObject, iTween.Hash("position", vector, "speed", 5f, "easetype", "linear", "delay", toonix.GetComponent<Animation>()["Cosquinha"].time));
			if (ChuvaEmitting())
			{
				SetChuvaEmitting(false);
			}
			if (Juice.GetComponent<Renderer>().enabled)
			{
				Juice.GetComponent<Renderer>().enabled = false;
			}
			tm.StopAllCoroutines();
			StopAllCoroutines();
			iTween.MoveTo(MainCam.gameObject, iTween.Hash("position", camOrPos, "speed", 5f));
			iTween.FadeTo(SombraToonix.gameObject, iTween.Hash("alpha", 0.2f, "time", 0.3f));
			tm.changeFace("Feliz");
			break;
		}
		case "TouchEsquerda":
			PlayEVolta("CaiDireita");
			animCounter.firedAnimation(anim06);
			timi = 0f;
			tm.changeFace("Desequilibrar");
			GameSong.PlaySoundOnce(1);
			break;
		case "TouchDireita":
			PlayEVolta("CaiEsquerda");
			animCounter.firedAnimation(anim06);
			timi = 0f;
			tm.changeFace("Desequilibrar");
			GameSong.PlaySoundOnce(1);
			break;
		case "CorreDir":
			PlayEVolta("CorreDir");
			animCounter.firedAnimation(anim07);
			tm.changeFace("Feliz");
			StartCoroutine(zerarTimiporTanto(2));
			break;
		case "CorreEsq":
			PlayEVolta("CorreEsq");
			animCounter.firedAnimation(anim07);
			tm.changeFace("Feliz");
			StartCoroutine(zerarTimiporTanto(2));
			break;
		case "CutucoOlhoEsq":
			PlayEVolta("CutucoOlhoEsq");
			timi = 0f;
			animCounter.firedAnimation(anim08);
			tm.changeFace("CutucoEsq");
			GameSong.PlaySoundOnce(12);
			break;
		case "CutucoOlhoDir":
			PlayEVolta("CutucoOlhoDir");
			timi = 0f;
			animCounter.firedAnimation(anim01);
			tm.changeFace("CutucoDir");
			GameSong.PlaySoundOnce(12);
			break;
		case "PulinhosEsq":
			timi = 0f;
			animCounter.firedAnimation(anim23);
			tm.changeFace("Desequilibrar");
			PlayEVolta("PulinhosEsq");
			break;
		case "PulinhosDir":
			timi = 0f;
			animCounter.firedAnimation(anim23);
			tm.changeFace("Desequilibrar");
			PlayEVolta("PulinhosDir");
			break;
		case "Girar":
			PlayEVolta("Girar");
			StartCoroutine(zerarTimiporTanto(2));
			animCounter.firedAnimation(anim09);
			tm.changeFace("Feliz");
			break;
		case "GirarEsq":
			PlayEVolta("GirarEsq");
			StartCoroutine(zerarTimiporTanto(2));
			animCounter.firedAnimation(anim09);
			tm.changeFace("Feliz");
			break;
		case "RasteiraEsq":
			PlayEVolta("RasteiraEsq");
			animCounter.firedAnimation(anim10);
			StartCoroutine(tm.faceCaiLevanta());
			StartCoroutine(zerarTimiporTanto(2));
			GameSong.PlaySoundOnce(12);
			if (TutorialToonix.index == 5)
			{
				TutorialToonix.action[5] = true;
			}
			break;
		case "RasteiraDir":
			PlayEVolta("RasteiraDir");
			animCounter.firedAnimation(anim10);
			StartCoroutine(tm.faceCaiLevanta());
			StartCoroutine(zerarTimiporTanto(2));
			GameSong.PlaySoundOnce(12);
			if (TutorialToonix.index == 5)
			{
				TutorialToonix.action[5] = true;
			}
			break;
		case "TomaSuco":
			PlayEVolta("Suco");
			StartCoroutine(zerarTimiporTanto(5));
			animCounter.firedAnimation(anim11);
			tm.changeFace("Standard");
			StartCoroutine(ligarJuiceEFace());
			break;
		case "PegaFlor":
			PlayEVolta("Flor");
			StartCoroutine(zerarTimiporTanto(10));
			animCounter.firedAnimation(anim12);
			tm.changeFace("Standard");
			break;
		case "Espirro":
			if (!(oldStatus == status))
			{
				PlayEVolta("Espirro");
				StartCoroutine(zerarTimiporTanto(5));
				animCounter.firedAnimation(anim13);
				StartCoroutine(CamEspirro());
				StartCoroutine(zerarTimiporTanto(7));
				StartCoroutine(tm.espirro());
			}
			break;
		case "DarSusto":
			PlayEVolta("DarSusto");
			animCounter.firedAnimation(anim14);
			StartCoroutine(zerarTimiporTanto(10));
			StartCoroutine(tm.assustandoAnim());
			if (ShakeManager.noDefault)
			{
				iTween.MoveTo(toonix.gameObject, iTween.Hash("path", iTweenPath.GetPath("Ir"), "time", 2, "easetype", "linear", "oncompletetarget", base.gameObject, "oncomplete", "voltarTrazCamera", "delay", 0.1f));
			}
			else if (ShakeManager.naEsquerda)
			{
				iTween.MoveTo(toonix.gameObject, iTween.Hash("path", iTweenPath.GetPath("IrEsq"), "time", 2, "easetype", "linear", "oncompletetarget", base.gameObject, "oncomplete", "voltarTrazCamera", "delay", 0.1f));
			}
			else if (ShakeManager.naDireita)
			{
				iTween.MoveTo(toonix.gameObject, iTween.Hash("path", iTweenPath.GetPath("IrDir"), "time", 2, "easetype", "linear", "oncompletetarget", base.gameObject, "oncomplete", "voltarTrazCamera", "delay", 0.1f));
			}
			else if (ShakeManager.noTeto)
			{
				iTween.MoveTo(toonix.gameObject, iTween.Hash("path", iTweenPath.GetPath("IrCim"), "time", 2, "easetype", "linear", "oncompletetarget", base.gameObject, "oncomplete", "voltarTrazCamera", "delay", 0.1f));
			}
			break;
		case "DarSustoDois":
			PlayEVolta("SairEsq");
			animCounter.firedAnimation(anim15);
			StartCoroutine(zerarTimiporTanto(10));
			StartCoroutine(tm.assustandoAnim());
			toonix.GetComponent<Animation>().PlayQueued("PuloSair");
			toonix.GetComponent<Animation>().CrossFadeQueued("GiraVolta");
			if (ShakeManager.noDefault)
			{
				iTween.MoveTo(toonix.gameObject, iTween.Hash("path", iTweenPath.GetPath("Ir"), "time", 2, "easetype", "linear", "delay", 0.1f));
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", orPosDefault + Vector3.back * 2.5f, "time", 0, "easetype", "linear", "delay", 3.6f));
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", orPosDefault, "time", 2, "easetype", "linear", "delay", 8f));
			}
			else if (ShakeManager.naEsquerda)
			{
				iTween.MoveTo(toonix.gameObject, iTween.Hash("path", iTweenPath.GetPath("IrEsq"), "time", 2, "easetype", "linear", "delay", 0.1f));
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", orPosEsquerda + Vector3.back * 2.5f, "time", 0, "easetype", "linear", "delay", 3.6f));
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", orPosEsquerda, "time", 2, "easetype", "linear", "delay", 8f));
			}
			else if (ShakeManager.naDireita)
			{
				iTween.MoveTo(toonix.gameObject, iTween.Hash("path", iTweenPath.GetPath("IrDir"), "time", 2, "easetype", "linear", "delay", 0.1f));
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", orPosDireita + Vector3.back * 2.5f, "time", 0, "easetype", "linear", "delay", 3.6f));
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", orPosDireita, "time", 2, "easetype", "linear", "delay", 8f));
			}
			else if (ShakeManager.noTeto)
			{
				iTween.MoveTo(toonix.gameObject, iTween.Hash("path", iTweenPath.GetPath("IrCim"), "time", 2, "easetype", "linear", "delay", 0.1f));
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", orPosCima + Vector3.back * 2.5f, "time", 0, "easetype", "linear", "delay", 3.6f));
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", orPosCima, "time", 2, "easetype", "linear", "delay", 8f));
			}
			break;
		case "StopAll":
			tm.changeFace("Standard");
			toonix.GetComponent<Animation>().Stop();
			break;
		case "Standard":
			PlayEVolta("Standard");
			tm.changeFace("Standard");
			break;
		case "BatePe":
			PlayEVolta("BatePe");
			animCounter.firedAnimation(anim16);
			tm.changeFace("Levantando");
			StartCoroutine(zerarTimiporTanto(2));
			GameSong.PlaySoundOnce(0);
			break;
		case "ChamaAten":
			PlayEVolta("ChamaAten");
			timi = 0f;
			animCounter.firedAnimation(anim17);
			tm.changeFace("Ocioso");
			break;
		case "Idle":
			toonix.GetComponent<Animation>().Play("Parado");
			status = "StopAll";
			statusManager();
			moving = false;
			break;
		case "stop":
			moving = false;
			break;
		case "DancaDois":
			if (!(oldStatus == status))
			{
				PlayEVolta("DancaTres");
				animCounter.firedAnimation(anim18);
				tm.changeFace("Ocioso");
				StartCoroutine(zerarTimiporTanto(5));
				fadeOutInSombra(toonix.GetComponent<Animation>()["DancaTres"].length / toonix.GetComponent<Animation>()["DancaTres"].speed);
			}
			break;
		case "DancaUm":
			if (!(oldStatus == status))
			{
				testesGerais();
				PlayEVolta("DancaUm");
				animCounter.firedAnimation(anim18);
				tm.changeFace("Ocioso");
			}
			break;
		case "OlhaLados":
			PlayEVolta("OlhaLados");
			animCounter.firedAnimation(anim19);
			tm.changeFace("Standard");
			StartCoroutine(zerarTimiporTanto(2));
			GameSong.PlaySoundOnce(1);
			break;
		case "TocaTela":
			PlayEVolta("TocaTela");
			StartCoroutine(zerarTimiporTanto(7));
			animCounter.firedAnimation(anim20);
			StartCoroutine(tm.faceTocaTela());
			fadeOutInSombra(toonix.GetComponent<Animation>()["TocaTela"].length / toonix.GetComponent<Animation>()["TocaTela"].speed);
			if (ShakeManager.noDefault)
			{
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", pointDefault.position, "time", 1.5f, "easetype", "linear"));
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", orPosDefault, "time", 1.5f, "easetype", "linear", "delay", 6f));
			}
			else if (ShakeManager.naEsquerda)
			{
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", pointEsquerda.position, "time", 1.5f, "easetype", "linear"));
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", orPosEsquerda, "time", 1.5f, "easetype", "linear", "delay", 6f));
			}
			else if (ShakeManager.naDireita)
			{
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", pointDireita.position, "time", 1.5f, "easetype", "linear"));
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", orPosDireita, "time", 1.5f, "easetype", "linear", "delay", 6f));
			}
			else if (ShakeManager.noTeto)
			{
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", pointCima.position, "time", 1.5f, "easetype", "linear"));
				iTween.MoveTo(toonix.gameObject, iTween.Hash("position", orPosCima, "time", 1.5f, "easetype", "linear", "delay", 6f));
			}
			break;
		case "CairBuraco":
			if (ShakeManager.noDefault)
			{
				PlayEVolta("CairBuracoEsq");
				StartCoroutine(zerarTimiporTanto(10));
				fadeOutInSombra(toonix.GetComponent<Animation>()["CairBuracoEsq"].length / toonix.GetComponent<Animation>()["CairBuracoEsq"].speed);
				toonix.GetComponent<Animation>().PlayQueued("CairTeto");
				animCounter.firedAnimation(anim21);
				StartCoroutine(changeFaceTimado("CaiBuraco", 2f));
				toonixRender.materials[0].SetFloat("_DistMelt", -4.5f);
			}
			break;
		case "AndarCenario":
			PlayEVolta("AndarCenario");
			StartCoroutine(zerarTimiporTanto(5));
			fadeOutInSombra(toonix.GetComponent<Animation>()["AndarCenario"].length / toonix.GetComponent<Animation>()["AndarCenario"].speed);
			animCounter.firedAnimation(anim14);
			tm.changeFace("Feliz");
			break;
		case "Triste":
			PlayEVolta("Triste");
			StartCoroutine(zerarTimiporTanto(10));
			StartCoroutine(ativarChuva());
			animCounter.firedAnimation(anim22);
			tm.changeFace("Triste");
			GameSong.PlaySoundOnce(7);
			break;
		case "CutucoBarriga":
			PlayEVolta("CutucoBarriga");
			StartCoroutine(zerarTimiporTanto(2));
			animCounter.firedAnimation(anim24);
			tm.changeFace("Desequilibrar");
			fadeOutInSombra(toonix.GetComponent<Animation>()["CutucoBarriga"].length / toonix.GetComponent<Animation>()["CutucoBarriga"].speed);
			break;
		default:
			Debug.LogError("Este estado nao existe");
			break;
		}
	}

	public void PlayEVolta(string animation)
	{
		testesGerais();
		timi = 0f;
		if (ShakeManager.noDefault)
		{
			iTween.RotateTo(toonix.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 0f), "time", 0.5f));
		}
		else if (ShakeManager.naEsquerda)
		{
			iTween.RotateTo(toonix.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 90f), "time", 0.5f));
		}
		else if (ShakeManager.noTeto)
		{
			iTween.RotateTo(toonix.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 180f), "time", 0.5f));
		}
		else if (ShakeManager.naDireita)
		{
			iTween.RotateTo(toonix.gameObject, iTween.Hash("rotation", new Vector3(0f, 180f, 270f), "time", 0.5f));
		}
		Vector3 vector = orPosDefault;
		if (ShakeManager.noTeto)
		{
			vector = orPosCima;
		}
		else if (ShakeManager.naDireita)
		{
			vector = orPosDireita;
		}
		else if (ShakeManager.naEsquerda)
		{
			vector = orPosEsquerda;
		}
		iTween.MoveTo(toonix.gameObject, iTween.Hash("position", vector, "time", 0.5f, "easetype", "linear"));
		toonix.GetComponent<Animation>().CrossFade(animation);
	}

	private void crossFadeAnimation(string animation)
	{
		toonix.GetComponent<Animation>().CrossFade(animation);
		foraCentro = false;
	}

	private void testesGerais()
	{
		if (ChuvaEmitting())
		{
			SetChuvaEmitting(false);
		}
		if (Juice.GetComponent<Renderer>().enabled)
		{
			Juice.GetComponent<Renderer>().enabled = false;
		}
		tm.StopAllCoroutines();
		StopAllCoroutines();
		iTween.Stop(MainCam.gameObject);
		iTween.MoveTo(MainCam.gameObject, iTween.Hash("position", camOrPos, "speed", 5f));
		iTween.Stop(SombraToonix.gameObject);
		iTween.FadeTo(SombraToonix.gameObject, iTween.Hash("alpha", 0.2f, "time", 0.3f));
		toonixRender.materials[0].SetFloat("_DistMelt", -10f);
	}

	private void fadeOutInSombra(float timetoBack)
	{
		iTween.FadeTo(SombraToonix.gameObject, iTween.Hash("alpha", 0, "time", 0.3f));
		iTween.FadeTo(SombraToonix.gameObject, iTween.Hash("alpha", 0.2f, "time", 0.3f, "delay", timetoBack));
	}

	private void SwitchSombra(bool OnOff)
	{
		if (OnOff)
		{
			iTween.FadeTo(SombraToonix.gameObject, iTween.Hash("alpha", 1, "time", 0.3f));
		}
		else
		{
			iTween.FadeTo(SombraToonix.gameObject, iTween.Hash("alpha", 0, "time", 0.3f));
		}
	}

	private IEnumerator CamEspirro()
	{
		Vector3 pos1 = espDef1.position;
		Vector3 pos2 = espDef2.position;
		Vector3 pos3 = espDef3.position;
		if (ShakeManager.noTeto)
		{
			pos1 = espCim1.position;
			pos2 = espCim2.position;
			pos3 = espCim3.position;
		}
		else if (ShakeManager.naEsquerda)
		{
			pos1 = espEsq1.position;
			pos2 = espEsq2.position;
			pos3 = espEsq3.position;
		}
		else if (ShakeManager.naDireita)
		{
			pos1 = espDir1.position;
			pos2 = espDir2.position;
			pos3 = espDir3.position;
		}
		yield return new WaitForSeconds(0.2f);
		if (status == "Espirro")
		{
			iTween.MoveTo(MainCam.gameObject, iTween.Hash("position", pos1, "time", 0.3f, "easetype", "linear"));
		}
		yield return new WaitForSeconds(1.2f);
		if (status == "Espirro")
		{
			iTween.MoveTo(MainCam.gameObject, iTween.Hash("position", pos2, "time", 0.3f, "easetype", "linear"));
		}
		yield return new WaitForSeconds(1.2f);
		if (status == "Espirro")
		{
			iTween.MoveTo(MainCam.gameObject, iTween.Hash("position", pos3, "time", 0.3f, "easetype", "linear"));
		}
		yield return new WaitForSeconds(0.2f);
		if (status == "Espirro")
		{
			iTween.ShakeRotation(MainCam, iTween.Hash("amount", new Vector3(2f, 2f, 2f), "time", 1));
		}
		yield return new WaitForSeconds(0.1f);
		if (status == "Espirro")
		{
			iTween.MoveTo(MainCam.gameObject, iTween.Hash("position", camOrPos, "time", 0.3f));
		}
	}

	private IEnumerator setBackinUp()
	{
		yield return new WaitForSeconds(0.5f);
		backinup = false;
		topingup = false;
	}

	private IEnumerator changeFaceTimado(string face, float time)
	{
		yield return new WaitForSeconds(time);
		tm.changeFace(face);
		yield return new WaitForSeconds(2.5f);
	}

	private IEnumerator ligarJuiceEFace()
	{
		yield return new WaitForSeconds(1f);
		Juice.GetComponent<Renderer>().enabled = true;
		yield return new WaitForSeconds(1f);
		tm.changeFace("Tomando");
		GameSong.PlaySoundOnce(16);
		yield return new WaitForSeconds(2f);
		tm.changeFace("Standard");
		yield return new WaitForSeconds(2f);
		Juice.GetComponent<Renderer>().enabled = false;
	}

	private IEnumerator zerarTimiporTanto(int num)
	{
		for (int i = 0; i < num; i++)
		{
			timi = 0f;
			yield return new WaitForSeconds(1f);
		}
	}

	private IEnumerator ativarChuva()
	{
		yield return new WaitForSeconds(6f);
		SetChuvaEmitting(true);
		yield return new WaitForSeconds(3f);
		SetChuvaEmitting(false);
	}

	private void setNotAnimating()
	{
		Globals.getInstance.Movin = false;
		Globals.getInstance.animating = false;
		StartCoroutine(setBackinUp());
		SombraToonix.GetComponent<Renderer>().enabled = true;
		timi = 0f;
	}

	public void recebeStatus(string statusAtual)
	{
		oldStatus = status;
		status = statusAtual;
		statusManager();
	}

	private bool ChuvaEmitting()
	{
		ParticleSystem component = ParticleChuva.GetComponent<ParticleSystem>();
		return component != null && component.emission.enabled;
	}

	private void SetChuvaEmitting(bool value)
	{
		if (ParticleChuva != null)
		{
			ParticleSystem component = ParticleChuva.GetComponent<ParticleSystem>();
			if (component != null)
			{
				ParticleSystem.EmissionModule emission = component.emission;
				emission.enabled = value;
			}
		}
	}
}
