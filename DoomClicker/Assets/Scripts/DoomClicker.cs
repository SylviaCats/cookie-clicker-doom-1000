using TMPro;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;
using System.Collections;
using System;
using UnityEngine.SceneManagement;

public class DoomClicker : MonoBehaviour
{
    public TMP_Text ClickCounter;
    public Animator cookieAnimations;
   


    public void clicked()
    {
        GameManager.Instance.score ++;
        ClickCounter.text = $"{GameManager.Instance.score}";
        cookieAnimations.Play("clicked", -1, 0);

    }
    
}
