using System.Collections.Generic;
using UnityEngine;

public class FanCompartment : Module
{
	public List<Fan> Fans;
	public override void Start()
	{
		base.Start();
		if (Fans == null)
			Fans = new List<Fan>();
		foreach (Fan fan in Fans)
		{
			if (fan != null && fan.isFaulty)
			{
				faulty = true;
			}
		}
	}

	public void Begin()
	{
		Debug.Log("Fan Compartment Begin");
		if (faulty)
		{
			foreach (Fan fan in Fans) fan.isFaulty = true;
		}
		bool allOk = true;
		foreach (Fan fan in Fans)
		{
			if (fan == null)
				continue;
			if (fan.isFaulty)
			{
				allOk = false;
			}
			fan.setOn();
		}
		var fanSlot = slot != null ? slot.GetComponent<FanCompartmentSlot>() : null;
		if (fanSlot != null)
		{
			if (allOk) fanSlot.RunOKLEDS();
			else fanSlot.RunFaultyLEDS();
		}
	}
	public void Stop()
	{
		Debug.Log("Fan Compartment Stop");
		var fanSlot = slot != null ? slot.GetComponent<FanCompartmentSlot>() : null;
		if (fanSlot != null)
			fanSlot.StopLEDS();
		foreach (Fan fan in Fans)
		{
			if (fan != null)
				fan.setOff();
		}
	}

	public override void Update()
	{
		base.Update();
		if (lockedInPlace && slot != null && slot.device != null && slot.device.connectedToPower)
		{

			if (!operating)
			{
				operating = true;

				Begin();
			}
		}
		else
		{
			if (operating)
			{
				operating = false;
				Stop();
			}
		}
	}

}
