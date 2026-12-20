using UnityEngine;

public class SwipeControl : MonoBehaviour
{
	public bool controlEnabled = true;

	public bool skipAutoSetup;

	public bool allowInput = true;

	public bool clickEdgeToSwitch = true;

	public bool swipeEnabled = true;

	public bool clik;

	public bool smoothClick;

	public bool infinite;

	public float partWidth;

	private float partFactor = 1f;

	public int startValue;

	public int currentValue;

	public int maxValue;

	public Collider mouseColl;

	public Rect mouseRect;

	public Rect leftEdgeRectForClickSwitch;

	public Rect rightEdgeRectForClickSwitch;

	public Matrix4x4 matrix = Matrix4x4.identity;

	private bool touched;

	private int mouseStartArea;

	public float smoothValue;

	private float smoothStartPos;

	private float smoothDragOffset = 0.2f;

	private float lastSmoothValue;

	private float[] prevSmoothValue = new float[5];

	private float realtimeStamp;

	private float xVelocity;

	public float maxSpeed = 20f;

	private Vector3 pos;

	private Vector2 tPos;

	public bool debug;

	public float touchStart;

	public float touchEnd;

	public bool MOVED;

	public int getCurrent
	{
		get
		{
			return currentValue;
		}
	}

	private void Start()
	{
		if (clickEdgeToSwitch && !allowInput)
		{
			Debug.LogWarning("You have enabled clickEdgeToSwitch, but it will not work because allowInput is disabled!", this);
		}
	}

	public void Setup()
	{
		partFactor = 1f / partWidth;
		currentValue = startValue;
		smoothValue = currentValue;
		if (mouseRect != new Rect(0f, 0f, 0f, 0f))
		{
			SetMouseRect(mouseRect);
		}
		if (leftEdgeRectForClickSwitch == new Rect(0f, 0f, 0f, 0f))
		{
			CalculateEdgeRectsFromMouseRect();
		}
		if (matrix == Matrix4x4.zero)
		{
			matrix = Matrix4x4.identity.inverse;
		}
		if (infinite)
		{
			currentValue = startValue + 1;
			smoothValue = currentValue;
			maxValue += 2;
		}
	}

	public void SetMouseRect(Rect myRect)
	{
		myRect.x *= Screen.width;
		myRect.width *= Screen.width;
		myRect.y *= Screen.height;
		myRect.height *= Screen.height;
		mouseRect = myRect;
	}

	public void CalculateEdgeRectsFromMouseRect()
	{
		CalculateEdgeRectsFromMouseRect(mouseRect);
	}

	public void CalculateEdgeRectsFromMouseRect(Rect myRect)
	{
		leftEdgeRectForClickSwitch.x = myRect.x;
		leftEdgeRectForClickSwitch.y = myRect.y;
		leftEdgeRectForClickSwitch.width = myRect.width * 0.5f;
		leftEdgeRectForClickSwitch.height = myRect.height;
		rightEdgeRectForClickSwitch.x = myRect.x + myRect.width * 0.5f;
		rightEdgeRectForClickSwitch.y = myRect.y;
		rightEdgeRectForClickSwitch.width = myRect.width * 0.5f;
		rightEdgeRectForClickSwitch.height = myRect.height;
	}

	public void SetEdgeRects(Rect leftRect, Rect rightRect)
	{
		leftEdgeRectForClickSwitch = leftRect;
		rightEdgeRectForClickSwitch = rightRect;
	}

	private float GetAvgValue(float[] arr)
	{
		float num = 0f;
		for (int i = 0; i < arr.Length; i++)
		{
			num += arr[i];
		}
		return num / (float)arr.Length;
	}

	private void FillArrayWithValue(float[] arr, float val)
	{
		for (int i = 0; i < arr.Length; i++)
		{
			arr[i] = val;
		}
	}

	private void Update()
	{
		if (!controlEnabled)
		{
			return;
		}
		touched = false;
		if (!allowInput)
		{
			return;
		}
		if (Mouse.State > Mouse.States.normal)
		{
			pos = new Vector3(Input.mousePosition[0], (float)Screen.height - Input.mousePosition[1], 0f);
			tPos = matrix.inverse.MultiplyPoint3x4(pos);
			if (Mouse.State == Mouse.States.startPress && ((mouseColl == null && mouseRect.Contains(tPos)) || Mouse.Hit.collider == mouseColl))
			{
				mouseStartArea = 1;
			}
			if (mouseStartArea == 1)
			{
				touched = true;
				if (Mouse.State == Mouse.States.startPress)
				{
					smoothStartPos = smoothValue + tPos.x * partFactor;
					FillArrayWithValue(prevSmoothValue, smoothValue);
				}
				if (swipeEnabled)
				{
					smoothValue = smoothStartPos - tPos.x * partFactor;
					if (smoothValue < -0.12f)
					{
						smoothValue = -0.12f;
					}
					else if (smoothValue > (float)maxValue + 0.12f)
					{
						smoothValue = (float)maxValue + 0.12f;
					}
				}
				if (Mouse.State == Mouse.States.endPress)
				{
					if (Mouse.distPos.magnitude < 50f)
					{
						if (clik || smoothClick)
						{
							currentValue++;
							if (infinite)
							{
								if (currentValue > maxValue - 1)
								{
									currentValue = 1;
									smoothValue -= maxValue - 1;
									for (int i = 0; i < prevSmoothValue.Length; i++)
									{
										prevSmoothValue[i] -= maxValue - 1;
									}
								}
								if (!smoothClick)
								{
									resetSmoothValue();
								}
							}
							else
							{
								if (currentValue > maxValue)
								{
									currentValue = 0;
								}
								if (!smoothClick)
								{
									resetSmoothValue();
								}
							}
						}
					}
					else if ((float)currentValue - (smoothValue + (smoothValue - GetAvgValue(prevSmoothValue))) > smoothDragOffset || (float)currentValue - (smoothValue + (smoothValue - GetAvgValue(prevSmoothValue))) < 0f - smoothDragOffset)
					{
						currentValue = (int)Mathf.Round(smoothValue + (smoothValue - GetAvgValue(prevSmoothValue)));
						xVelocity = smoothValue - GetAvgValue(prevSmoothValue);
						if (infinite)
						{
							if (currentValue > maxValue - 1)
							{
								currentValue = 1;
								smoothValue -= maxValue - 1;
								for (int j = 0; j < prevSmoothValue.Length; j++)
								{
									prevSmoothValue[j] -= maxValue - 1;
								}
							}
							else if (currentValue < 1)
							{
								currentValue = maxValue - 1;
								smoothValue += maxValue - 1;
								for (int k = 0; k < prevSmoothValue.Length; k++)
								{
									prevSmoothValue[k] += maxValue - 1;
								}
							}
						}
						else if (currentValue > maxValue)
						{
							currentValue = maxValue;
						}
						else if (currentValue < 0)
						{
							currentValue = 0;
						}
					}
					mouseStartArea = 0;
				}
				for (int l = 1; l < prevSmoothValue.Length; l++)
				{
					prevSmoothValue[l] = prevSmoothValue[l - 1];
				}
				prevSmoothValue[0] = smoothValue;
			}
		}
		if (!touched)
		{
			smoothValue = Mathf.SmoothDamp(smoothValue, currentValue, ref xVelocity, 0.3f, maxSpeed, Time.realtimeSinceStartup - realtimeStamp);
		}
		realtimeStamp = Time.realtimeSinceStartup;
	}

	public void resetSmoothValue()
	{
		smoothValue = currentValue;
		realtimeStamp = Time.realtimeSinceStartup;
		for (int i = 0; i < prevSmoothValue.Length; i++)
		{
			prevSmoothValue[i] = smoothValue;
		}
	}
}
