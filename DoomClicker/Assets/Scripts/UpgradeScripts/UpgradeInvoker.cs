using UnityEngine;
using System.Collections;
using UnityEngine.Events;

public enum UpgradeAction
{
    clickDoom,
    upgradeClickSpeed,
    upgradeClickAmount
}
public class UpgradeInvoker : MonoBehaviour
{
    [SerializeField] private UpgradeAction selectedAction;
    [SerializeField] private string GameManager;

    public void Execute()
    {
        GameManager doomClicker = GameObject.Find(GameManager)
            .GetComponent<GameManager>();

        switch (selectedAction)
        {
            case UpgradeAction.clickDoom:
                doomClicker.ClickSpeedTrack();
                break;

            case UpgradeAction.upgradeClickSpeed:
                doomClicker.ClickSpeedTrack();
                break;

            case UpgradeAction.upgradeClickAmount:
                doomClicker.ClickSpeedTrack();
                break;
        }
    }
}
