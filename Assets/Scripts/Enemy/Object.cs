using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Object : MonoBehaviour
{
    public AudioSource audio;

    public void Start()
    {
        audio = GetComponent<AudioSource>();
    }

    public virtual void OnHit(int _dmg)
    {
        if (_dmg == 1)
            audio.Play();
    }
}
