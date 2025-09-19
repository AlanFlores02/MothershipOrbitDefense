using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obs_Button : Obstacle
{
    private bool active = true;
    public Material[] mat;
    //obj refs
    [HideInInspector] public Obs_Door door;
    private ObjectPool wall;
    //audio
    public AudioClip click, tap;

    private void Awake()
    {
        audio = GetComponent<AudioSource>();
        wall = GameObject.Find("Wall Pool").GetComponent<ObjectPool>();
    }

    public override void Setup(int x, int y)
    {
        transform.position = new Vector3(x*38, y*38, spawnPos);
        // Make a wall behind each button
        GameObject item = wall.GetPooledObject();
        item.SetActive(true);
        item.GetComponent<Obstacle>().Setup(x, y);
        // reset stuff
        active = true;
        audio.clip = click;
        ChangeMaterial(0);
    }

    public override void OnHit(int _dmg)
    {
        if (active)
        {
            active = false;
            audio.Play();
            ChangeMaterial(1);
            door.ButtonPressed();
        }
        else
        {
            audio.clip = tap;
            audio.Play();
        }
    }

    private void ChangeMaterial(int id)
    {
        MeshRenderer[] children = GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer rend in children)
        {
            rend.material = mat[id];
        }
    }
}
