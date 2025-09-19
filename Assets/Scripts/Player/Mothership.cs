using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mothership : Object
{
    [Header("UI References")]
    public GameObject gameoverUI;
    public GameObject btnBigshot, btnCall;
    
    [Header("Movimiento Ralentizado")]
    public Transform dron;
    public bool isMoving;
    public float moveSpeed;
    public Vector3 moveTo;

    [Header("Big Shot")]
    public GameObject bigshot;
    public bool ready;
    public float cooldown;
    private float _cooldown;
    public GameObject deathSFX;

    void Awake()
    {
        _cooldown = cooldown;
    }

    void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, moveTo, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, moveTo) < 0.01f)
                isMoving = false;
        }
        if (!ready)
        {
            cooldown -= Time.deltaTime;
            if (cooldown < 0)
            {
                ready = true;
                cooldown = _cooldown;
                btnBigshot.SetActive(true);
            }
        }
    }

    void OnCollisionEnter(Collision other)
    {
        // Change UI and stop gameplay
        GameObject.Find("UI Gameplay").SetActive(false);
        GameObject.Find("Obstacle Manager").SetActive(false);
        gameoverUI.SetActive(true);
        Destroy(GameObject.Find("Main Camera").GetComponent<Giroscopio>());
        // Kill & Die
        other.gameObject.GetComponent<Object>().OnHit(100);
        Instantiate(deathSFX, transform.position, transform.rotation);
        Destroy(gameObject);
    }

    public void SetDestination()
    {
        isMoving = true;
        moveTo.x = dron.transform.position.x;
        moveTo.y = dron.transform.position.y;
    }

    public void Shoot()
    {
        btnBigshot.SetActive(false);
        ready = false;
        bigshot.transform.position = transform.position + Vector3.forward * 16f;
        bigshot.SetActive(true);
        audio.Play();
    }
}
