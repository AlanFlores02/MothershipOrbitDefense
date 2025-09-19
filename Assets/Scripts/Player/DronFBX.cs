using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DronFBX : MonoBehaviour
{
    public Transform mothership, dron;
    public GameObject deathSFX;
    [Header("Respawn")]
    public bool isReturning;
    public float moveSpeed, turnSpeed;

    void OnEnable()
    {
        // Starting pos & rot
        transform.position = mothership.position;
        transform.LookAt(Vector3.left);
        // Compare rotation necessary
        turnSpeed = Vector3.Angle(dron.position - transform.position, Vector3.left) / 1.8f;
        // Start
        isReturning = true;
    }

    void OnDisable()
    {
        deathSFX.transform.position = transform.position;
        // vfx
        deathSFX.GetComponent<AudioSource>().Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (isReturning)
        {
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
            var q = Quaternion.LookRotation(dron.position - transform.position);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, q, turnSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, dron.position) < 1f)
            {
                isReturning = false;
                transform.localPosition = Vector3.zero;
                transform.localEulerAngles = Vector3.zero;
                dron.gameObject.GetComponent<Dron>().active = true;
            }
        }
    }
}
