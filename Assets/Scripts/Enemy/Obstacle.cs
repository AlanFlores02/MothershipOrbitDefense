using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : Object
{
    public float speed;
    public int spawnPos, despawnPos;

    public virtual void OnDisable()
    {
        transform.position = Vector3.one * 200;
    }

    public virtual void Setup(int x, int y)
    {
        transform.position = new Vector3(x*38, y*38, spawnPos);
    }

    private void Update()
    {
        Rotate(Time.deltaTime);
        transform.position += transform.forward * speed * Time.deltaTime;
        if (transform.position.z < despawnPos)
            gameObject.SetActive(false);
    }

    public virtual void Rotate(float _time) { }
}
