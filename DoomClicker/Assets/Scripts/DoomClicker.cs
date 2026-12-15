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
    public int clickAmount = 1;



    public void clicked()
    {
        clickAmount += SaveData.saveData.multiplier;

        SaveData.saveData.IntScore = clickAmount;
        ClickCounter.text = $"{SaveData.saveData.IntScore}";
        cookieAnimations.Play("clicked", -1, 0);

    }
    
}
