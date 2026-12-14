using TMPro;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoomClicker : MonoBehaviour
{
    public TMP_Text ClickCounter;
    public int score = 0;
    public Animator cookieAnimations;

  public void Update()
    {
        /*if (clicked)
        {

        }*/

    }

    public void clicked()
    {
        score ++;
        ClickCounter.text = $"{score}";
        cookieAnimations.Play("clicked", -1, 0);

    }
}
