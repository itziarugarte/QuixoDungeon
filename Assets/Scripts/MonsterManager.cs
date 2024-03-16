using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterManager : MonoBehaviour
{
    public GameObject[] monsterPrefabs; // Assign all monster prefabs here in the Inspector
    public Transform spawnPoint; // Assign the spawn point in the Inspector

    void Start()
    {

        int selectedMonsterIndex = PlayerPrefs.GetInt("SelectedMonsterIndex", 0);
        Debug.Log("Selected Last Monster Index: " + selectedMonsterIndex);

        Vector3 spawnPosition = spawnPoint != null ? spawnPoint.position : transform.position;
        Quaternion spawnRotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;

        GameObject instantiatedMonster = Instantiate(monsterPrefabs[selectedMonsterIndex], spawnPosition, spawnRotation);
        Debug.Log("Spawned Monster: " + instantiatedMonster.name + " at " + spawnPosition);
    }
}
