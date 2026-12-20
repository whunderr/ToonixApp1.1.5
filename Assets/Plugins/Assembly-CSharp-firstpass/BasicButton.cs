using System.Collections.Generic;
using UnityEngine;

public class BasicButton : MonoBehaviour
{
	public bool addOwnCollider = true;

	[HideInInspector]
	public bool click;

	public List<Collider> colliders = new List<Collider>();

	public bool block;

	[HideInInspector]
	public ButtonClickStates state;

	[HideInInspector]
	public bool stateChange;

	[HideInInspector]
	public ButtonClickStates oldState;

	private void Start()
	{
		if (addOwnCollider && base.GetComponent<Collider>() != null)
		{
			colliders.Insert(0, base.GetComponent<Collider>());
		}
	}

	private void Update()
	{
		if (block)
		{
			if (state != ButtonClickStates.Normal)
			{
				stateChange = true;
				oldState = state;
				state = ButtonClickStates.Normal;
				click = false;
			}
			return;
		}
		stateChange = false;
		click = false;
		foreach (Collider collider in colliders)
		{
			if (Mouse.State == Mouse.States.startPress && Mouse.hasCollidedFirst(collider))
			{
				stateChange = true;
				oldState = state;
				state = ButtonClickStates.StartPress;
			}
			else if (Mouse.State == Mouse.States.press)
			{
				if (Mouse.hasCollidedFirst(collider))
				{
					if (oldState != state)
					{
						oldState = state;
					}
					if (state == ButtonClickStates.StartPress)
					{
						state = ButtonClickStates.Press;
						stateChange = true;
					}
					else if (state != ButtonClickStates.Press)
					{
						state = ButtonClickStates.RollOver;
						stateChange = true;
					}
				}
				else if (state == ButtonClickStates.StartPress || state == ButtonClickStates.Press || state == ButtonClickStates.RollOver)
				{
					stateChange = true;
					oldState = state;
					state = ButtonClickStates.RoolOff;
				}
			}
			else if (Mouse.State == Mouse.States.endPress && Mouse.hasCollidedFirst(collider))
			{
				if (state == ButtonClickStates.Press)
				{
					click = true;
					stateChange = true;
					oldState = state;
					state = ButtonClickStates.EndPress;
				}
				else if (state == ButtonClickStates.RollOver)
				{
					click = true;
					stateChange = true;
					oldState = state;
					state = ButtonClickStates.EndPressRollOver;
				}
			}
			else if (state != ButtonClickStates.Normal)
			{
				stateChange = true;
				oldState = state;
				state = ButtonClickStates.Normal;
			}
		}
	}

	private void OnDisable()
	{
		click = false;
	}
}
