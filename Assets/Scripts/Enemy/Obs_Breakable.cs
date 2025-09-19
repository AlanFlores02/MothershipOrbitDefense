using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obs_Breakable : Obstacle
{
    public int health, maxHealth;
    
    public GameObject prefab;

    void OnEnable()
    {
        int x = Random.Range(-48, 49);
        int y = Random.Range(-48, 49);
        Setup(x, y);
        health = maxHealth;
    }

    public override void Setup(int x, int y)
    {
        transform.position = new Vector3(x, y, spawnPos);
    }

    public override void OnHit(int _dmg)
    {
        health -= _dmg;
        
        if (health > 0)
            return;

        //spawn explosion
        GameObject explosion = Instantiate(prefab);
        explosion.transform.position = transform.position;
        gameObject.SetActive(false);
    }
}
