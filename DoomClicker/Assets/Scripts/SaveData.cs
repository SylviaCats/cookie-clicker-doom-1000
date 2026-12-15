using UnityEngine;

public class SaveData : MonoBehaviour
{
    public int IntScore;
    public float FloatScore;
    public string StringScore;
    public bool BoolScore;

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

