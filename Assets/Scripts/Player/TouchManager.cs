using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DragManager : MonoBehaviour
{
    bool active = false;
    Vector2 screenPos;
    UI_Object item;
    // Raycast Variables
    GraphicRaycaster ray;
    PointerEventData data;
    EventSystem e;

    public LayerMask mask;

    void Awake()
    {
        ray = GetComponent<GraphicRaycaster>();
        e = GetComponent<EventSystem>();
    }

    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Vector3 mousePos = Input.mousePosition;
            screenPos = new Vector2(mousePos.x, mousePos.y);
        }
        else if (Input.touchCount > 0)
        {
            screenPos = Input.GetTouch(0).position;
        }
        else if (item != null)
        {
            // DROP
            active = false;
            item.OnDrop();
            item = null;
            return;
        }
        else
        {
            return;
        }

        if (active)
        {
            // DRAG
            item.OnDrag(screenPos);
        }
        else
        {
            // CLICK
            data = new PointerEventData(e);
            data.position = screenPos;
            List<RaycastResult> results = new List<RaycastResult>();
            ray.Raycast(data, results);
            foreach (RaycastResult rr in results)
            {
                UI_Object ui = rr.gameObject.GetComponent<UI_Object>();
                if (ui != null) { ui.OnClick(); active = true; }
            }
        }
    }
}
