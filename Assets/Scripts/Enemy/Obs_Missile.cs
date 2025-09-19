using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obs_Missile : Obs_Breakable
{
    public Transform nave;

    void Awake()
    {
        nave = GameObject.Find("Mothership").transform;
    }

    public override void Rotate(float _time)
    {
        transform.LookAt(nave);
        transform.GetChild(0).Rotate(Vector3.up * 180f * _time, Space.Self);
    }
}
