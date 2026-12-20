using System.Collections;
using UnityEngine;

public class FacebookMain : MonoBehaviour
{
	private GameObject fbLogIn;

	private GameObject fbLogOut;

	private GameObject fbPost;

	private GameObject fbText;

	private TextMesh fbTextMesh;

	private bool pressLogIn;

	public static bool isLogged;

	private string nameFacebook;

	private void Awake()
	{
		foreach (Transform item in base.transform)
		{
			switch (item.name)
			{
			case "FacebookLogInButton":
				if (item.GetComponent<Collider>() == null)
				{
					Debug.LogWarning("Object \"" + item.gameObject.name + "\" does't have a collider!");
				}
				else
				{
					fbLogIn = item.gameObject;
				}
				break;
			case "FacebookLogOutButton":
				if (item.GetComponent<Collider>() == null)
				{
					Debug.LogWarning("Object \"" + item.gameObject.name + "\" does't have a collider!");
				}
				else
				{
					fbLogOut = item.gameObject;
				}
				break;
			case "FacebookPostButton":
				if (item.GetComponent<Collider>() == null)
				{
					Debug.LogWarning("Object \"" + item.gameObject.name + "\" does't have a collider!");
				}
				else
				{
					fbPost = item.gameObject;
				}
				break;
			case "FacebookName":
				if (item.GetComponent<TextMesh>() != null)
				{
					fbTextMesh = item.GetComponent<TextMesh>();
					fbText = item.gameObject;
				}
				else
				{
					Debug.LogWarning("Object \"FacebookName\" does't have a 3D Text!");
				}
				break;
			}
		}
		FacebookAndroid.init("101469516603319");
		FacebookManager.loginSucceededEvent += facebookLogin;
		FacebookManager.loginFailedEvent += facebookLoginFail;
	}

	private void OnDestroy()
	{
		FacebookManager.loginSucceededEvent += facebookLogin;
		FacebookManager.loginFailedEvent += facebookLoginFail;
	}

	private void Update()
	{
		if (Mouse.State != Mouse.States.endPress)
		{
			return;
		}
		if (Mouse.Hit.collider == fbLogIn.GetComponent<Collider>())
		{
			if (!InternetCheck.Check())
			{
				EtcetraBlok.showToastNotification(ButtonMail.netMess, 5);
				return;
			}
			pressLogIn = true;
			fbLogIn.GetComponent<Renderer>().material.color = Color.gray;
			fbLogIn.GetComponent<Collider>().enabled = false;
			if (!FacebookAndroid.isSessionValid())
			{
				FacebookAndroid.loginWithRequestedPermissions(new string[1] { "publish_actions" });
			}
			else
			{
				facebookLogin();
			}
		}
		else if (Mouse.Hit.collider == fbPost.GetComponent<Collider>())
		{
			SendImage();
		}
		else if (Mouse.Hit.collider == fbLogOut.GetComponent<Collider>())
		{
			FacebookAndroid.logout();
			facebookLogout();
		}
	}

	private void SendImage()
	{
		StartCoroutine(Send());
	}

	private IEnumerator Send()
	{
		fbPost.GetComponent<Renderer>().material.color = Color.gray;
		fbPost.GetComponent<Collider>().enabled = false;
		WWWForm form = new WWWForm();
		form.AddField("message", Localization.GetLocalizedTextString("61"));
		form.AddBinaryData("picture", Character.screenShot.EncodeToPNG());
		string acessToken = string.Empty;
		acessToken = FacebookAndroid.getAccessToken();
		using (WWW data = new WWW("https://graph.facebook.com/me/photos?access_token=" + acessToken, form))
		{
			yield return data;
			fbPost.GetComponent<Collider>().enabled = true;
			fbPost.GetComponent<Renderer>().material.color = Color.white;
		}
	}

	private void OnEnable()
	{
		pressLogIn = false;
		if (FacebookAndroid.isSessionValid())
		{
			facebookLogin();
		}
		else
		{
			facebookLogout();
		}
	}

	private void facebookLogin()
	{
		Facebook.instance.graphRequest("me", graphRequest);
		FacebookAndroid.extendAccessToken();
		fbLogIn.GetComponent<Renderer>().material.color = Color.white;
		fbLogIn.GetComponent<Collider>().enabled = true;
		fbLogIn.active = false;
		fbLogOut.active = true;
		fbPost.active = true;
		fbText.active = true;
		if (pressLogIn)
		{
			SendImage();
		}
	}

	private void facebookLogout()
	{
		fbLogIn.active = true;
		fbLogOut.active = false;
		fbPost.active = false;
		fbText.active = false;
		isLogged = false;
	}

	private void facebookReceivedUsername(string username)
	{
		if (fbTextMesh != null)
		{
			fbTextMesh.text = username;
		}
	}

	private void facebookLoginFail(string error)
	{
		fbLogIn.GetComponent<Renderer>().material.color = Color.white;
		fbLogIn.GetComponent<Collider>().enabled = true;
	}

	private void graphRequest(string error, object result)
	{
		Hashtable hashtable = result as Hashtable;
		nameFacebook = hashtable["name"] as string;
		fbTextMesh.text = nameFacebook;
	}
}
