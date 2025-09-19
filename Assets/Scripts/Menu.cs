using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject ui;

    private void OnEnable()
    {
        StartCoroutine(Show());
    }

    public void Play()
    {
        SceneManager.LoadScene("SampleScene");
    }

    IEnumerator Show()
    {
        yield return new WaitForSeconds(1f);
        ui.SetActive(true);
    }
}
