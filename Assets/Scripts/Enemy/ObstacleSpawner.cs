using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public ObjectPool[] pool;
    public float[] intervalo;
    private float timer = 1.0f;
    public int amount;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            int choose = Random.Range(0, 4);
            amount = Random.Range(1, 9);

            if (choose < 2) //missile or meteor
            {
                timer = intervalo[choose] * amount;
                while (amount > 0)
                {
                    pool[choose].GetPooledObject().SetActive(true);
                    amount--;
                }
            }
            else if (choose == 2) //walls
            {
                timer = intervalo[choose];
                for (int i=-1; i<2; i++)
                {
                    for (int k=-1; k<2; k++)
                    {
                        amount--;
                        if (amount == 0) continue;
                        GameObject item = pool[choose].GetPooledObject();
                        item.SetActive(true);
                        item.GetComponent<Obstacle>().Setup(i, k);
                    }
                }
            }
            else if (choose == 3) //door
            {
                timer = intervalo[choose];
                GameObject item = pool[choose].GetPooledObject();
                item.SetActive(true);
                int i = amount % 3 - 1;
                int k = amount / 3 - 1;
                item.GetComponent<Obstacle>().Setup(i, k);
            }
            
        }
    }
}
