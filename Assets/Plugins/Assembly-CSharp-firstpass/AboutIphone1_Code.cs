using System.Collections;
using System.Xml;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class AboutIphone1_Code : MonoBehaviour
{
	private Mesh MyMesh;

	private Shader MyShader;

	private float size = 0.5f;

	private Vector3[] newVertices;

	private Vector2[] newUV;

	private int[] newTriangles;

	private XmlDocument Reader = new XmlDocument();

	private WWWForm SendStatistics;

	private WWW Direction;

	private string URL;

	private string XMLDats;

	private string XMLNew;

	private int IDBanner;

	private int IDCampana;

	private int IDCategory;

	private int ShowBanner;

	private int ClickBanner;

	private int TempShows;

	private string Name = string.Empty;

	private string Type = string.Empty;

	private string Root = string.Empty;

	private string StartDate = string.Empty;

	private string EndDate = string.Empty;

	private string URLSend = string.Empty;

	private string LanguageVal = string.Empty;

	private Vector3 MyPosition;

	private bool NeutralSlider = true;

	private void Awake()
	{
		if ((float)Screen.width / (float)Screen.height >= 0.75f)
		{
			Object.Destroy(this);
			return;
		}
		if (Application.systemLanguage == SystemLanguage.Arabic || Application.systemLanguage == SystemLanguage.French || Application.systemLanguage == SystemLanguage.English || Application.systemLanguage == SystemLanguage.Russian || Application.systemLanguage == SystemLanguage.Italian || Application.systemLanguage == SystemLanguage.Spanish || Application.systemLanguage == SystemLanguage.Turkish)
		{
			LanguageVal = Application.systemLanguage.ToString();
		}
		else
		{
			LanguageVal = "English";
		}
		URL = "http://mobwise.me/xml/banner.php?language=" + LanguageVal + "&type=about1&device=iphone";
		XMLDats = "About1Iphone";
	}

	public void StartMyElements()
	{
		MyMesh = new Mesh();
		if ((bool)Shader.Find("2D/Texture Color Alpha"))
		{
			MyShader = Shader.Find("2D/Texture Color Alpha");
		}
		else
		{
			MyShader = Shader.Find("Self-Illumin/Bumped Specular");
		}
		base.GetComponent<Renderer>().material.shader = MyShader;
		base.transform.localScale = new Vector3(4.8f, 3.2f, 1f);
		newVertices = new Vector3[4]
		{
			new Vector3(0f - size, 0f - size, 0f),
			new Vector3(size, 0f - size, 0f),
			new Vector3(size, size, 0f),
			new Vector3(0f - size, size, 0f)
		};
		newUV = new Vector2[4]
		{
			new Vector2(1f, 0f),
			new Vector2(0f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		newTriangles = new int[6] { 0, 1, 2, 0, 2, 3 };
		MyMesh.Clear();
		MyMesh.vertices = newVertices;
		MyMesh.uv = newUV;
		MyMesh.triangles = newTriangles;
		MyMesh.RecalculateNormals();
		GetComponent<MeshFilter>().mesh = MyMesh;
		base.GetComponent<Collider>().enabled = false;
		GetComponent<BoxCollider>().size = new Vector3(1f, 1f, 1f);
		base.GetComponent<Renderer>().material.color = new Color(0f, 0f, 0f, 0f);
		if (base.transform.childCount <= 0)
		{
			return;
		}
		foreach (Transform item in base.transform)
		{
			item.GetComponent<Renderer>().enabled = false;
			item.GetComponent<Renderer>().material.color = Color.clear;
		}
	}

	private IEnumerator Start()
	{
		Direction = new WWW(URL);
		yield return Direction;
		if (Direction.error == null)
		{
			StartMyElements();
			Reader.LoadXml(Direction.text);
			ReadXMLNodes(Reader.SelectNodes("banner"));
		}
		else
		{
			Debug.Log("Error de lectura: " + Direction.error);
		}
	}

	public void ReadXMLNodes(XmlNodeList Nodes)
	{
		foreach (XmlNode Node in Nodes)
		{
			URLSend = Node.SelectSingleNode("url").InnerText;
			StartDate = Node.SelectSingleNode("startDate").InnerText;
			EndDate = Node.SelectSingleNode("endDate").InnerText;
			URL = Node.SelectSingleNode("location").InnerText;
			TempShows = int.Parse(Node.SelectSingleNode("numViews").InnerText);
			TempShows += ShowBanner;
			ClickBanner = int.Parse(Node.SelectSingleNode("numClicks").InnerText);
		}
		URL = URL.Replace(" ", string.Empty);
		StartCoroutine(SetTextureBanner(URL));
	}

	private void Update()
	{
		if (Input.touchCount > 0)
		{
			Touch touch = Input.GetTouch(0);
			Object[] array = Object.FindObjectsOfType(typeof(Camera));
			for (int i = 0; i < array.Length; i++)
			{
				Camera camera = (Camera)array[i];
				Ray ray = camera.ScreenPointToRay(touch.position);
				RaycastHit hitInfo;
				if (base.GetComponent<Collider>().Raycast(ray, out hitInfo, 100f))
				{
					if (touch.phase == TouchPhase.Began)
					{
						NeutralSlider = true;
					}
					else if (touch.phase == TouchPhase.Moved)
					{
						NeutralSlider = false;
					}
					else if (touch.phase == TouchPhase.Ended && NeutralSlider)
					{
						OnMouseUp();
					}
				}
			}
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Application.Quit();
		}
	}

	private void OnMouseDown()
	{
		MyPosition = base.transform.position;
	}

	private void OnMouseUp()
	{
		if (MyPosition == base.transform.position || NeutralSlider)
		{
			Debug.Log(URLSend);
			Application.OpenURL(URLSend.Trim());
		}
	}

	private IEnumerator SetTextureBanner(string URLTexture)
	{
		WWW NewTexture = new WWW(("http://mobwise.me/" + URLTexture).Trim());
		yield return NewTexture;
		if (NewTexture.error != null)
		{
			Debug.Log("There's no texture in this site");
			yield break;
		}
		base.GetComponent<Renderer>().material.mainTexture = NewTexture.texture;
		base.GetComponent<Renderer>().material.color = new Color(1f, 1f, 1f, 1f);
		if (base.transform.childCount > 0)
		{
			foreach (Transform child in base.transform)
			{
				child.GetComponent<Renderer>().enabled = true;
				child.gameObject.GetComponent<Renderer>().material.color = new Color(1f, 1f, 1f, 1f);
			}
		}
		ShowBanner++;
		base.GetComponent<Collider>().enabled = true;
	}
}
