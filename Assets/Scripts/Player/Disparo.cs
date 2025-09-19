using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Disparo : MonoBehaviour
{
    public float speed;
    public int dmg;

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
        if (transform.position.z > 200) gameObject.SetActive(false);
    }

    public virtual void OnTriggerEnter(Collider other)
    {
        //Debug.Log(other.gameObject.name);
        Object obj = other.gameObject.GetComponent<Object>();
        if (obj == null) obj = other.gameObject.transform.parent.GetComponent<Object>();
        obj.OnHit(dmg);
        gameObject.SetActive(false);
    }
}
