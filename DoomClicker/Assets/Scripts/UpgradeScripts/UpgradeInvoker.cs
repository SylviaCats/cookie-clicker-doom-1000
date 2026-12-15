using UnityEngine;
using System.Collections;
using UnityEngine.Events;

public enum UpgradeAction
{
    clicked,
    upgraded,
    reset
}
public class UpgradeInvoker : MonoBehaviour
{
    [SerializeField] private UpgradeAction selectedAction;
    [SerializeField] private string GameManager;

    public void Execute()
    {
        DoomClicker doomClicker = GameObject.Find(GameManager)
            .GetComponent<DoomClicker>();

        switch (selectedAction)
        {
            case UpgradeAction.clicked:
                doomClicker.clicked();
                break;

            case UpgradeAction.upgraded:
                doomClicker.clicked();
                break;

            case UpgradeAction.reset:
                doomClicker.clicked();
                break;
        }
    }
}
