using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New Hunt Mission", menuName = "Mission/Hunt Mission")]
public class Mission_EnemyHunt : Mission
{
    public int amountToKill = 12;
    public EnemyType enemyType;

    private int killsToGo;

    public override void StartMission()
    {
        killsToGo = amountToKill;
        MissionObject_HuntTarget.OnTargetKilled += EliminateTarget;

        List<Enemy> valideEnemies = new List<Enemy>();

        if (enemyType == EnemyType.Random)
            valideEnemies = LevelGenerator.instance.GetEnemyList();
        else
        {
            foreach (Enemy enemy in LevelGenerator.instance.GetEnemyList())
            {
                if (enemy.enemyType == enemyType) 
                    valideEnemies.Add(enemy);
            }
        }

        for (int i = 0; i < amountToKill; i++)
        {
            if (valideEnemies.Count <= 0)
                return;
            
            int randomIndex = Random.Range(0, valideEnemies.Count);
            valideEnemies[randomIndex].AddComponent<MissionObject_HuntTarget>();
            valideEnemies.RemoveAt(randomIndex);
        }
    }

    public override bool MissionCompleted()
    {
        return killsToGo <= 0;
    }

    private void EliminateTarget()
    {
        killsToGo--;

        if (killsToGo <= 0)
            MissionObject_HuntTarget.OnTargetKilled -= EliminateTarget;
    }
}
