using Unity.VisualScripting;
using UnityEngine;

public class SaveData : MonoBehaviour
{
    public int IntScore;
    public int multiplier = 5;
    public float FloatScore;
    public string StringScore;
    public bool BoolScore;

    public static SaveData saveData;

    private void Awake()
    {
        if (saveData != null)
        {
            Destroy(saveData);
        }
        saveData = this;
    }
    private void Start()
    {
        IntScore = PlayerPrefs.GetInt("IntScore");
        FloatScore = PlayerPrefs.GetInt("FloatScore");
        StringScore = PlayerPrefs.GetString("StringScore");
        BoolScore = PlayerPrefs.GetInt("BoolScore") != 0;

    }
    public void SaveDate()
    {
       PlayerPrefs.SetInt("IntScore", IntScore);
       PlayerPrefs.SetFloat("FloatScore", FloatScore);
       PlayerPrefs.SetString("StringScore", StringScore);

       PlayerPrefs.SetInt("BoolScore", (BoolScore ? 1 : 0));
    }




}

