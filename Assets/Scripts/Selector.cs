using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Selector : MonoBehaviour
{
    public Image crossHair;
    public Image loadCircle;
    public float loadSpeed = 1f;

    bool loadEnable = false;
    float elapsed = 0;

    Interactable interactable;

    private void Update()
    {
        if (loadEnable)
        {
            if (loadCircle.fillAmount < 1)
            {
                elapsed += loadSpeed * Time.deltaTime;
                loadCircle.fillAmount = elapsed;
            }
            else
            {
                StopLoading();
                interactable.OnInteraction();
            }
        }
    }

    private void FixedUpdate()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;
        {
            if (Physics.Raycast(ray, out hit, 100))
            {
                Debug.DrawLine(ray.origin, hit.point, Color.red);
                interactable = hit.transform.gameObject.GetComponent<Interactable>();
                interactable.point = hit.point;
                
                if (interactable != null)
                {
                    loadEnable = true;
                    crossHair.color = Color.green;
                }
                else
                {
                    StopLoading();
                }
            }
            else
            {
                StopLoading();
            }
        }
    }

    private void StopLoading()
    {
        elapsed = 0;
        loadCircle.fillAmount = 0;
        loadEnable = false;
        crossHair.color = Color.white;
    }
}
