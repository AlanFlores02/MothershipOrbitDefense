using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_Object : MonoBehaviour
{
    public void OnClick()
    {
        Debug.Log(this.name);
    }

    public void OnDrag(Vector2 _pos)
    {
        GetComponent<RectTransform>().anchoredPosition = _pos;
    }

    public void OnDrop()
    {
        
    }
}
