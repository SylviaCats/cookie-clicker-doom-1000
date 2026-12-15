using UnityEngine;

public class UpgradeSpawner : MonoBehaviour
{
    public Upgrades[] upgrades;
    public Transform Parent;

    private void Start()
    {
        SpawnUpgrade(upgrades[0]);
        SpawnUpgrade(upgrades[1]);
        SpawnUpgrade(upgrades[1]);

    }

    private void SpawnUpgrade(Upgrades upgradeData)
    {
        GameObject upgrade = Instantiate(upgradeData.Object, Parent);
    }
}
