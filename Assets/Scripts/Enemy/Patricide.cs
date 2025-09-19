using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Patricide : MonoBehaviour
{
    void OnDisable()
    {
        transform.parent.gameObject.SetActive(false);
    }
}
