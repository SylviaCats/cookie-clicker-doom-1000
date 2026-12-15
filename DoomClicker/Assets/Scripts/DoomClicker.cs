using TMPro;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;
using System.Collections;
using System;
using UnityEngine.SceneManagement;

public class DoomClicker : MonoBehaviour
{
    public TMP_Text ClickCounter;
    public int score = 0;
    public Animator cookieAnimations;
    public float clickSpeed = 2f; // between 2f and 0.1f

  public void Start()
    {
        StartCoroutine(DoSomething());
    }

    public void ClickSpeedTrack()
    {
        if(clickSpeed >= 0.1f)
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

    public void clicked()
    {
        score ++;
        ClickCounter.text = $"{score}";
        cookieAnimations.Play("clicked", -1, 0);

    }
    IEnumerator DoSomething()
    {

        clicked();

        yield return new WaitForSeconds(clickSpeed);

        StartCoroutine(DoSomething());

    }

    public void DIE()
    {
        StartCoroutine(DoSomething());

    }
}
