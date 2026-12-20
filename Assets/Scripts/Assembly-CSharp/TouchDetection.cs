using UnityEngine;

public class TouchDetection : MonoBehaviour
{
	public Vector2 startPos;

	public bool colidiu;

	public string colisor;

	public AnimManager AnimationManager;

	public TextureManager tm;

	public bool actionDone;

	public GameObject BoneEsquerdo;

	public GameObject BoneDireito;

	public Vector3 BoneEsquerdoOrPos;

	public Vector3 BoneDireitoOrPos;

	public Vector3 cord;

	public bool distorceuEsq;

	public bool distorceuDir;

	public Vector2 mouseIniPos;

	public Vector2 mouseFinalPos;

	public string firstCollision;

	public bool resetouPos;

	private void Start()
	{
		BoneEsquerdoOrPos = BoneEsquerdo.gameObject.transform.position;
		BoneDireitoOrPos = BoneDireito.gameObject.transform.position;
	}

	private void voltaPos(string lado)
	{
		if (lado == "esquerdo")
		{
			distorceuEsq = false;
			resetouPos = false;
			iTween.MoveTo(BoneEsquerdo.gameObject, iTween.Hash("position", BoneEsquerdoOrPos, "time", 0.1f, "oncomplete", "doAnim", "oncompleteparams", "TouchEsquerda", "oncompletetarget", base.gameObject, "easetype", "linear"));
		}
		if (lado == "direito")
		{
			distorceuDir = false;
			resetouPos = false;
			iTween.MoveTo(BoneDireito.gameObject, iTween.Hash("position", BoneDireitoOrPos, "time", 0.1f, "oncomplete", "doAnim", "oncompleteparams", "TouchDireita", "oncompletetarget", base.gameObject, "easetype", "linear"));
		}
	}

	private void doAnim(string anim)
	{
		AnimationManager.recebeStatus(anim);
		Globals.getInstance.distorcing = false;
	}

	private void Update()
	{
		foreach (SimpleTouch hitTouch in Mouse.HitTouches)
		{
			switch (hitTouch.phase)
			{
			case TouchPhase.Began:
				if (Mouse.HitTouches.Count <= 1)
				{
					break;
				}
				foreach (SimpleTouch hitTouch2 in Mouse.HitTouches)
				{
					if (hitTouch2 == hitTouch || hitTouch2 == null || hitTouch2.currentColl == null || hitTouch.beganColl == null)
					{
						continue;
					}
					if (hitTouch2.currentColl.name == "COL_PulinhosEsq" || hitTouch2.currentColl.name == "COL_PulinhosDir")
					{
						if (hitTouch.beganColl.name == "COL_PulinhosEsq" || hitTouch.beganColl.name == "COL_PulinhosDir")
						{
							AnimationManager.recebeStatus("DancaUm");
						}
					}
					else if ((hitTouch2.currentColl.name == "COL_Suco" || hitTouch2.currentColl.name == "COL_Flor") && (hitTouch.beganColl.name == "COL_Suco" || hitTouch.beganColl.name == "COL_Flor"))
					{
						AnimationManager.recebeStatus("DancaDois");
					}
				}
				break;
			case TouchPhase.Moved:
			{
				if (Mouse.HitTouches.Count > 1)
				{
					foreach (SimpleTouch hitTouch3 in Mouse.HitTouches)
					{
						if (hitTouch3 == hitTouch)
						{
							continue;
						}
						if (ShakeManager.noDefault)
						{
							if (hitTouch3.deltaPos.y < -20f && hitTouch.deltaPos.y < -20f)
							{
								AnimationManager.recebeStatus("Triste");
							}
						}
						else if (ShakeManager.noTeto)
						{
							if (hitTouch3.deltaPos.y > 20f && hitTouch.deltaPos.y > 20f)
							{
								AnimationManager.recebeStatus("Triste");
							}
						}
						else if (ShakeManager.naDireita)
						{
							if (hitTouch3.deltaPos.x > 20f && hitTouch.deltaPos.x > 20f)
							{
								AnimationManager.recebeStatus("Triste");
							}
						}
						else if (ShakeManager.naEsquerda && hitTouch3.deltaPos.x < -20f && hitTouch.deltaPos.x < -20f)
						{
							AnimationManager.recebeStatus("Triste");
						}
					}
				}
				bool flag = false;
				ushort num = 0;
				ushort num2 = 0;
				if (ShakeManager.noDefault)
				{
					if (hitTouch.beganPos.y < (float)(Screen.height / 2) && hitTouch.deltaPos.y > 20f && !actionDone)
					{
						AnimationManager.recebeStatus("Pulo");
					}
					else if (hitTouch.beganPos.y < (float)Screen.height * 0.2f)
					{
						if (hitTouch.deltaPos.x < -20f)
						{
							num = 1;
						}
						else if (hitTouch.deltaPos.x > 20f)
						{
							num = 2;
						}
					}
					else if (hitTouch.beganPos.y < (float)Screen.height * 0.6f && hitTouch.beganPos.y > (float)Screen.height * 0.2f)
					{
						if (hitTouch.deltaPos.x > 20f)
						{
							num2 = 1;
						}
						else if (hitTouch.deltaPos.x < -20f)
						{
							num2 = 2;
						}
					}
				}
				else if (ShakeManager.noTeto)
				{
					if (hitTouch.beganPos.y > (float)(Screen.height / 2) && hitTouch.deltaPos.y < -20f && !actionDone)
					{
						AnimationManager.recebeStatus("Pulo");
						if (TutorialToonix.index == 2)
						{
							TutorialToonix.action[2] = true;
						}
					}
					else if (hitTouch.beganPos.y > (float)Screen.height * 0.8f)
					{
						if (hitTouch.deltaPos.x > 20f)
						{
							num = 1;
						}
						else if (hitTouch.deltaPos.x < -20f)
						{
							num = 2;
						}
					}
					else if (hitTouch.beganPos.y > (float)Screen.height * 0.4f && hitTouch.beganPos.y < (float)Screen.height * 0.8f)
					{
						if (hitTouch.deltaPos.x > 20f)
						{
							num2 = 2;
						}
						else if (hitTouch.deltaPos.x < -20f)
						{
							num2 = 1;
						}
					}
				}
				else if (ShakeManager.naDireita)
				{
					if (hitTouch.beganPos.x > (float)(Screen.width / 2) && hitTouch.deltaPos.x < -20f && !actionDone)
					{
						AnimationManager.recebeStatus("Pulo");
					}
					else if (hitTouch.beganPos.x > (float)Screen.width * 0.8f)
					{
						if (hitTouch.deltaPos.y < -20f)
						{
							num = 1;
						}
						else if (hitTouch.deltaPos.y > 20f)
						{
							num = 2;
						}
					}
					else if (hitTouch.beganPos.x > (float)Screen.width * 0.4f && hitTouch.beganPos.x < (float)Screen.width * 0.8f)
					{
						if (hitTouch.deltaPos.y > 20f)
						{
							num2 = 1;
						}
						else if (hitTouch.deltaPos.y < -20f)
						{
							num2 = 2;
						}
					}
				}
				else if (ShakeManager.naEsquerda)
				{
					if (hitTouch.beganPos.x < (float)(Screen.width / 2) && hitTouch.deltaPos.x > 20f && !actionDone)
					{
						AnimationManager.recebeStatus("Pulo");
					}
					else if (hitTouch.beganPos.x < (float)Screen.width * 0.2f)
					{
						if (hitTouch.deltaPos.y > 20f)
						{
							num = 1;
						}
						else if (hitTouch.deltaPos.y < -20f)
						{
							num = 2;
						}
					}
					else if (hitTouch.beganPos.x < (float)Screen.width * 0.6f && hitTouch.beganPos.x > (float)Screen.width * 0.2f)
					{
						if (hitTouch.deltaPos.y > 20f)
						{
							num2 = 1;
						}
						else if (hitTouch.deltaPos.y < -20f)
						{
							num2 = 2;
						}
					}
				}
				if (flag)
				{
					AnimationManager.recebeStatus("Pulo");
					if (TutorialToonix.index == 2)
					{
						TutorialToonix.action[2] = true;
					}
					break;
				}
				if (hitTouch.beganColl != null)
				{
					if (hitTouch.beganColl.name == "COL_Corpo")
					{
						AnimationManager.recebeStatus("Cocegas");
						if (TutorialToonix.index == 3)
						{
							TutorialToonix.action[3] = true;
						}
					}
					break;
				}
				switch (num)
				{
				case 1:
					AnimationManager.recebeStatus("CorreDir");
					break;
				case 2:
					AnimationManager.recebeStatus("CorreEsq");
					break;
				default:
					switch (num2)
					{
					case 1:
						AnimationManager.recebeStatus("Girar");
						break;
					case 2:
						AnimationManager.recebeStatus("GirarEsq");
						break;
					}
					break;
				}
				break;
			}
			case TouchPhase.Ended:
				if (hitTouch.beganColl != null)
				{
					if (hitTouch.beganColl.name.Equals("COL_PulinhosEsq") || hitTouch.beganColl.name.Equals("COL_PulinhosDir"))
					{
						if (ShakeManager.noDefault)
						{
							if (hitTouch.distPos.x > 20f)
							{
								AnimationManager.recebeStatus("RasteiraEsq");
							}
							else if (hitTouch.distPos.x < -20f)
							{
								AnimationManager.recebeStatus("RasteiraDir");
							}
						}
						else if (ShakeManager.noTeto)
						{
							if (hitTouch.distPos.x > 20f)
							{
								AnimationManager.recebeStatus("RasteiraDir");
							}
							else if (hitTouch.distPos.x < -20f)
							{
								AnimationManager.recebeStatus("RasteiraEsq");
							}
						}
						else if (ShakeManager.naEsquerda)
						{
							if (hitTouch.distPos.y > 20f)
							{
								AnimationManager.recebeStatus("RasteiraDir");
							}
							else if (hitTouch.distPos.y < -20f)
							{
								AnimationManager.recebeStatus("RasteiraEsq");
							}
						}
						else if (ShakeManager.naDireita)
						{
							if (hitTouch.distPos.y > 20f)
							{
								AnimationManager.recebeStatus("RasteiraEsq");
							}
							else if (hitTouch.distPos.y < -20f)
							{
								AnimationManager.recebeStatus("RasteiraDir");
							}
						}
					}
					else if (hitTouch.beganColl.name == "COL_Corpo")
					{
						AnimationManager.recebeStatus("Standard");
					}
				}
				if (!(hitTouch.endColl != null))
				{
					break;
				}
				switch (hitTouch.endColl.name)
				{
				case "COL_PulinhosEsq":
					if (hitTouch.beganColl != null && hitTouch.beganColl.name == "COL_PulinhosEsq" && AnimManager.status != "DancaUm")
					{
						AnimationManager.recebeStatus("PulinhosEsq");
					}
					if (TutorialToonix.index == 0)
					{
						TutorialToonix.action[0] = true;
					}
					break;
				case "COL_PulinhosDir":
					if (hitTouch.beganColl != null && hitTouch.beganColl.name == "COL_PulinhosDir" && AnimManager.status != "DancaUm")
					{
						AnimationManager.recebeStatus("PulinhosDir");
					}
					if (TutorialToonix.index == 0)
					{
						TutorialToonix.action[0] = true;
					}
					break;
				case "COL_OlhoEsq":
					if (hitTouch.beganColl != null && hitTouch.beganColl.name == "COL_OlhoEsq")
					{
						AnimationManager.recebeStatus("CutucoOlhoEsq");
					}
					if (TutorialToonix.index == 0)
					{
						TutorialToonix.action[0] = true;
					}
					if (TutorialToonix.index == 4)
					{
						TutorialToonix.action[4] = true;
					}
					break;
				case "COL_OlhoDir":
					if (hitTouch.beganColl != null && hitTouch.beganColl.name == "COL_OlhoDir")
					{
						AnimationManager.recebeStatus("CutucoOlhoDir");
					}
					if (TutorialToonix.index == 0)
					{
						TutorialToonix.action[0] = true;
					}
					if (TutorialToonix.index == 4)
					{
						TutorialToonix.action[4] = true;
					}
					break;
				case "COL_Suco":
					if (hitTouch.beganColl != null && hitTouch.beganColl.name == "COL_Suco" && AnimManager.status != "DancaDois")
					{
						AnimationManager.recebeStatus("TomaSuco");
					}
					if (TutorialToonix.index == 0)
					{
						TutorialToonix.action[0] = true;
					}
					break;
				case "COL_Flor":
					if (hitTouch.beganColl != null && hitTouch.beganColl.name == "COL_Flor" && AnimManager.status != "DancaDois")
					{
						AnimationManager.recebeStatus("PegaFlor");
					}
					if (TutorialToonix.index == 0)
					{
						TutorialToonix.action[0] = true;
					}
					break;
				case "COL_Corpo":
					if (AnimManager.status == "Cocegas" || AnimManager.oldStatus == "Cocegas")
					{
						AnimationManager.recebeStatus("Standard");
					}
					else
					{
						AnimationManager.recebeStatus("CutucoBarriga");
					}
					if (TutorialToonix.index == 0)
					{
						TutorialToonix.action[0] = true;
					}
					break;
				case "COL_Nariz":
					if (hitTouch.beganColl != null && hitTouch.beganColl.name == "COL_Nariz")
					{
						AnimationManager.recebeStatus("Espirro");
					}
					if (TutorialToonix.index == 0)
					{
						TutorialToonix.action[0] = true;
					}
					break;
				case "COL_CBCDIR":
					if (hitTouch.beganColl != null && hitTouch.beganColl.name == "COL_CBCDIR")
					{
						AnimationManager.recebeStatus("TouchDireita");
					}
					if (TutorialToonix.index == 0)
					{
						TutorialToonix.action[0] = true;
					}
					break;
				case "COL_CBCESQ":
					if (hitTouch.beganColl != null && hitTouch.beganColl.name == "COL_CBCESQ")
					{
						AnimationManager.recebeStatus("TouchEsquerda");
					}
					if (TutorialToonix.index == 0)
					{
						TutorialToonix.action[0] = true;
					}
					break;
				}
				break;
			}
		}
	}
}
