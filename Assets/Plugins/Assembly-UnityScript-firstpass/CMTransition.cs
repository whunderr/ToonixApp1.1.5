using System;
using UnityEngine;

[Serializable]
public class CMTransition : MonoBehaviour
{
	public Transition transitionStyle;

	public float duration;

	private float durationValue;

	public inOrOut transitionInOrOut;

	public Texture2D customTexture;

	public Texture2D fillTexture;

	public Texture2D fadeTexture;

	public Vector2 oversizeTexture;

	public bool centered;

	public bool tiled;

	private Rect sizeRect;

	private Rect startSizeRect;

	public bool destroyOnFinish;

	public bool enableTransition;

	public CMTransition()
	{
		transitionStyle = Transition.Textured;
		duration = 5f;
		transitionInOrOut = inOrOut.TransitionOut;
		oversizeTexture = new Vector2(100f, 100f);
		centered = true;
		tiled = true;
		destroyOnFinish = true;
	}

	public virtual void StartTransition()
	{
		enableTransition = true;
		Update();
	}

	public virtual void StopTransition()
	{
		enableTransition = false;
	}

	public virtual void ResetTransition()
	{
		durationValue = 0f;
	}

	public virtual void Start()
	{
		switch (transitionStyle)
		{
		case Transition.Textured:
			if (tiled)
			{
				startSizeRect = (sizeRect = new Rect(0f, 0f, customTexture.width, customTexture.height));
			}
			else
			{
				startSizeRect = (sizeRect = new Rect(0f, 0f, (float)Screen.width * (oversizeTexture.x / 100f), (float)Screen.width * (oversizeTexture.x / 100f)));
			}
			break;
		case Transition.SwipeLeft:
			startSizeRect = (sizeRect = new Rect(Screen.width, 0f, customTexture.width, customTexture.height));
			break;
		case Transition.SwipeRight:
			startSizeRect = (sizeRect = new Rect(-customTexture.width, 0f, customTexture.width, customTexture.height));
			break;
		}
	}

	public virtual void Update()
	{
		if (!enableTransition)
		{
			return;
		}
		if (!(durationValue > duration))
		{
			durationValue += Time.deltaTime;
			switch (transitionStyle)
			{
			case Transition.Textured:
				if (tiled)
				{
					if (transitionInOrOut == inOrOut.TransitionOut)
					{
						sizeRect.width = Map(durationValue, 0f, duration, 0f, startSizeRect.width * (oversizeTexture.x / 100f));
						sizeRect.height = Map(durationValue, 0f, duration, 0f, startSizeRect.height * (oversizeTexture.y / 100f));
					}
					else
					{
						sizeRect.width = Map(durationValue, 0f, duration, startSizeRect.width * (oversizeTexture.x / 100f), 0f);
						sizeRect.height = Map(durationValue, 0f, duration, startSizeRect.height * (oversizeTexture.y / 100f), 0f);
					}
					break;
				}
				if (transitionInOrOut == inOrOut.TransitionOut)
				{
					sizeRect.width = Map(durationValue, 0f, duration, startSizeRect.width * (oversizeTexture.x / 100f), 0f);
					sizeRect.height = Map(durationValue, 0f, duration, startSizeRect.height * (oversizeTexture.y / 100f), 0f);
				}
				else
				{
					sizeRect.width = Map(durationValue, 0f, duration, 0f, startSizeRect.width * (oversizeTexture.x / 100f));
					sizeRect.height = Map(durationValue, 0f, duration, 0f, startSizeRect.height * (oversizeTexture.y / 100f));
				}
				if (centered)
				{
					sizeRect.x = (float)(Screen.width / 2) - sizeRect.width / 2f;
					sizeRect.y = (float)(Screen.height / 2) - sizeRect.height / 2f;
				}
				break;
			case Transition.Fade:
				if (transitionInOrOut == inOrOut.TransitionOut)
				{
					sizeRect.x = Map(durationValue, 0f, duration, 0f, 0.5f);
				}
				else
				{
					sizeRect.x = Map(durationValue, 0f, duration, 0.5f, 0f);
				}
				break;
			case Transition.SwipeLeft:
				if (transitionInOrOut == inOrOut.TransitionOut)
				{
					sizeRect.x = Map(durationValue, 0f, duration, 0f - sizeRect.width, (float)Screen.width + sizeRect.width);
				}
				else
				{
					sizeRect.x = Map(durationValue, 0f, duration, (float)Screen.width + sizeRect.width, 0f - sizeRect.width);
				}
				break;
			case Transition.SwipeRight:
				if (transitionInOrOut == inOrOut.TransitionOut)
				{
					sizeRect.x = Map(durationValue, 0f, duration, (float)Screen.width + sizeRect.width, 0f - sizeRect.width);
				}
				else
				{
					sizeRect.x = Map(durationValue, 0f, duration, 0f - sizeRect.width, (float)Screen.width + sizeRect.width);
				}
				break;
			}
		}
		else
		{
			if (destroyOnFinish)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			enableTransition = false;
			durationValue = 0f;
		}
	}

	public virtual void OnGUI()
	{
		if (!enableTransition)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		switch (transitionStyle)
		{
		case Transition.Textured:
			if (tiled)
			{
				for (num = 0; (float)num <= (float)Screen.width / startSizeRect.width + startSizeRect.width / 2f; num++)
				{
					for (num2 = 0; (float)num2 <= (float)Screen.height / startSizeRect.height + startSizeRect.height / 2f; num2++)
					{
						GUI.DrawTexture(new Rect((float)num * startSizeRect.width - sizeRect.width, (float)num2 * startSizeRect.height - sizeRect.height, sizeRect.width * (oversizeTexture.x / 100f), sizeRect.height * (oversizeTexture.y / 100f)), customTexture);
						num3++;
					}
				}
			}
			else
			{
				GUI.DrawTexture(sizeRect, customTexture);
				GUI.DrawTexture(new Rect(-1f, -1f, Screen.width + 2, sizeRect.y + 1f), fillTexture);
				GUI.DrawTexture(new Rect(-1f, sizeRect.y + sizeRect.height, Screen.width + 2, Screen.height + 1), fillTexture);
				GUI.DrawTexture(new Rect(-1f, sizeRect.y, sizeRect.x + 1f, sizeRect.y + sizeRect.height + 1f), fillTexture);
				GUI.DrawTexture(new Rect(sizeRect.x + sizeRect.width, sizeRect.y, Screen.width + 2, sizeRect.y + sizeRect.height), fillTexture);
			}
			break;
		case Transition.Fade:
		{
			Texture texture = ((fadeTexture != null) ? fadeTexture : Texture2D.whiteTexture);
			Color color = GUI.color;
			GUI.color = new Color(1f, 1f, 1f, sizeRect.x);
			GUI.DrawTexture(new Rect(-1f, -1f, Screen.width + 2, Screen.height + 2), texture);
			GUI.color = color;
			break;
		}
		case Transition.SwipeLeft:
			if (tiled)
			{
				for (num2 = 0; (float)num2 <= (float)Screen.height / startSizeRect.height + startSizeRect.height / 2f; num2++)
				{
					GUI.DrawTexture(new Rect(sizeRect.x, (float)num2 * startSizeRect.height - sizeRect.height, startSizeRect.width * (oversizeTexture.x / 100f) + 1f, startSizeRect.height * (oversizeTexture.y / 100f)), customTexture);
				}
			}
			else
			{
				GUI.DrawTexture(new Rect(sizeRect.x, 0f, sizeRect.width * (oversizeTexture.x / 100f) + 1f, (float)Screen.height * (oversizeTexture.y / 100f)), customTexture);
			}
			GUI.DrawTexture(new Rect(sizeRect.x + sizeRect.width, 0f, Screen.width + 2, Screen.height), fillTexture);
			break;
		case Transition.SwipeRight:
			if (tiled)
			{
				for (num2 = 0; (float)num2 <= (float)Screen.height / startSizeRect.height + startSizeRect.height / 2f; num2++)
				{
					GUI.DrawTexture(new Rect(sizeRect.x - 1f, (float)num2 * startSizeRect.height - sizeRect.height, startSizeRect.width * (oversizeTexture.x / 100f) + 1f, startSizeRect.height * (oversizeTexture.y / 100f)), customTexture);
				}
			}
			else
			{
				GUI.DrawTexture(new Rect(sizeRect.x - 1f, 0f, sizeRect.width * (oversizeTexture.x / 100f) + 1f, (float)Screen.height * (oversizeTexture.y / 100f)), customTexture);
			}
			GUI.DrawTexture(new Rect(0f, 0f, sizeRect.x, Screen.height), fillTexture);
			break;
		}
	}

	public virtual float Map(float value, float istart, float istop, float ostart, float ostop)
	{
		return ostart + (ostop - ostart) * ((value - istart) / (istop - istart));
	}

	public virtual void Enable()
	{
		enableTransition = true;
	}

	public virtual void Main()
	{
	}
}
