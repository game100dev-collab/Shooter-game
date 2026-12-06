using UnityEngine;

[CreateAssetMenu(fileName = "New Key Mission", menuName = "Mission/Key Mission")]
public class Mission_KeyFind : Mission
{
    [SerializeField] private GameObject key;
    private bool keyFound;

    public override void StartMission()
    {
        MissionObject_Key.OnKeyPickedUp += PickupKey;

        Enemy enemy = LevelGenerator.instance.GetRandomEnemy();
        enemy.GetComponent<Enemy_DropController>()?.GiveKey(key);
        enemy.MakeEnemyVIP();
    }

    public override bool MissionCompleted()
    {
        return keyFound;
    }

    private void PickupKey()
    {
        keyFound = true;
        MissionObject_Key.OnKeyPickedUp -= PickupKey;
        Debug.Log("I picked up a key!");
    }
}
