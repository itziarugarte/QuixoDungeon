using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterSelect : MonoBehaviour
{
    // Start is called before the first frame update
    public void SelectMonster(int monsterIndex)
    {
        // Save the selected monster index
        PlayerPrefs.SetInt("SelectedMonsterIndex", monsterIndex);
        PlayerPrefs.Save();

        // Optionally, print out the selected index for debugging purposes
        Debug.Log("Selected monster index: " + monsterIndex);
    }
}
