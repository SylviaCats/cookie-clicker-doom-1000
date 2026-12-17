using TMPro;
using Unity.VisualScripting;
using UnityEditor.Overlays;
using UnityEngine;

public class AutoClick : MonoBehaviour
{
    public SaveData savedata;
    public GameManager gameManager;
    public TMP_Text ClickCounter;

    public void Update()
    {
        ClickCounter.text = $"{SaveData.saveData.IntScore}";
        if (savedata.IntScore <= 0)
        {
            ClickCounter.text = "0";
        }
    }

    public void clicked()
    {
        savedata.IntScore -= 100;

    }

    private void Awake()
    {
        gameManager.autoClick();
    }
}
