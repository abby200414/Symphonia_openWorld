using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoblinSpawner : MonoBehaviour {
    public GameObject goblinPrefab; // Assign the goblin prefab in the inspector
    public int goblinCount = 3; // Number of goblins to spawn
    public float respawnTime = 120f; // Time in seconds before respawning goblins
    public Vector3 spawnAreaSize = new Vector3(5f, 0, 5f); // Area in which goblins will spawn
    private List<GameObject> goblins = new List<GameObject>(); // List to track goblins

    void Start()
    {
        SpawnGoblins();
    }

    void SpawnGoblins()
    {
        for (int i = 0; i < goblinCount; i++)
        {
            Vector3 randomOffset = new Vector3(
                Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
                0,
                Random.Range(-spawnAreaSize.z / 2, spawnAreaSize.z / 2)
            );

            GameObject goblin = Instantiate(goblinPrefab, transform.position + randomOffset, Quaternion.identity);
            goblins.Add(goblin);
        }

        StartCoroutine(CheckRespawn());
    }

    IEnumerator CheckRespawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f); // Check every 5 seconds

            goblins.RemoveAll(goblin => goblin == null); // Remove dead goblins from the list

            if (goblins.Count == 0) // If all goblins are dead, respawn them
            {
                yield return new WaitForSeconds(respawnTime);
                SpawnGoblins();
            }
        }
    }
}
