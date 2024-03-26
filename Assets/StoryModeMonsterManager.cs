using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoryModeMonsterManager : MonoBehaviour
{
    public GameObject monster;
    public Transform spawnPoint;
    void Start()
    {
        Vector3 spawnPosition = spawnPoint != null ? spawnPoint.position : transform.position;
        Quaternion spawnRotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;

        GameObject instantiatedMonster = Instantiate(monster, spawnPosition, spawnRotation);
        Debug.Log("Spawned Monster: " + instantiatedMonster.name + " at " + spawnPosition);
    }
}
