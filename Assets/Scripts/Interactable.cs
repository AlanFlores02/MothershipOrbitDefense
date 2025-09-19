using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    public Vector3 point;

    public virtual void OnInteraction()
    {
        // Spawn SFX at point
        gameObject.SetActive(false);
    }
}
