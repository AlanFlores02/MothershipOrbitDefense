using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dron : MonoBehaviour
{
    public Transform pos;
    public ObjectPool pool;
    [Header("Respawn")]
    public GameObject fbx;
    public bool active;

    public void Shoot()
    {
        if (!active) return;
        GameObject shot = pool.GetPooledObject();
        shot.transform.position = transform.position;
        shot.transform.rotation = transform.rotation;
        shot.SetActive(true);
        GetComponent<AudioSource>().Play();
    }
    
    void Update()
    {
        if (active)
            transform.position = pos.position;
    }

    void OnCollisionEnter(Collision other)
    {
        // SFX
        active = false;
        fbx.SetActive(false);
        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(1f);
        fbx.SetActive(true);
    }
}
