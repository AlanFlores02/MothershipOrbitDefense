using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obs_Door : Obstacle
{
    int buttons = 0;
    ObjectPool btnPool;

    void Awake()
    {
        btnPool = GameObject.Find("Button Pool").GetComponent<ObjectPool>();
    }

    public override void Setup(int x, int y)
    {
        transform.position = new Vector3(x*38, y*38, spawnPos);
        // Make buttons in all other spaces
        for (int i=-1; i<2; i++)
        {
            for (int k=-1; k<2; k++)
            {
                if (i==x && k==y) continue;
                GameObject item = btnPool.GetPooledObject();
                item.SetActive(true);
                item.GetComponent<Obs_Button>().Setup(i, k);
                item.GetComponent<Obs_Button>().door = this;
            }
        }
    }

    public void ButtonPressed()
    {
        buttons++;
        if (buttons < 8) return;

        buttons = 0;
        gameObject.SetActive(false);
    }
}
