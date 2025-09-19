using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamepadMovement : MonoBehaviour
{
    bool active = false;
    Vector2 screenPos;
    public LayerMask mask;
/*
    void Update()
    {
        // Get Input
        if (Input.GetMouseButton(0))
        {
            Vector3 mousePos = Input.mousePosition;
            screenPos = new Vector2(mousePos.x, mousePos.y);
        }
        else if (Input.touchCount > 0)
        {
            screenPos = Input.GetTouch(0).position;
        }
        else
        {
            return;
        }

        // Interact or find thing
        if (active)
        {
            Drag();
        }
        else
        {

        }
    }*/
}
