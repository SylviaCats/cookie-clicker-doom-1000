using UnityEngine;

public class UpgradeSpawner : MonoBehaviour
{
    public Upgrades upgrades;
    public Transform Parent;


    private void Start()
    {

        Instantiate(upgrades.Object, Parent);
    }
}
