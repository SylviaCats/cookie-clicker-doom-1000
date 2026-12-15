using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int score = 0;
    public float clickSpeed = 2f; // between 2f and 0.1f
    public DoomClicker doomClicker;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(Instance);
        }
        Instance = this;

        autoClick();
    }

    public void autoClick()
    {
        StartCoroutine(DoSomething());
    }

    IEnumerator DoSomething()
    {

        doomClicker.clicked();

        yield return new WaitForSeconds(clickSpeed);

        StartCoroutine(DoSomething());

    }

    public void ClickSpeedTrack()
    {
        if (clickSpeed >= 0.1f)
        {
            clickSpeed -= 0.1f;
            Debug.Log(clickSpeed);
        }
        else
        {
            Debug.Log("cant decrease");
            Debug.Log(clickSpeed);
        }
    }

}




