using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [Header("Player")]
    public GameObject playerPrefab;

    void Start()
    {
        SpawnPlayer();
    }

    void SpawnPlayer()
    {
        // Randomly choose a team
        bool isCounterTerrorist = Random.Range(0, 2) == 0;

        string tagToFind = isCounterTerrorist
            ? "CounterTerroristSpawn"
            : "TerroristSpawn";

        GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag(tagToFind);

        if (spawnPoints.Length == 0)
        {
            Debug.LogError($"No spawn points found with tag: {tagToFind}");
            return;
        }

        GameObject chosenSpawn = spawnPoints[Random.Range(0, spawnPoints.Length)];

        // Spawn the player prefab
        Instantiate(
            playerPrefab,
            chosenSpawn.transform.position,
            chosenSpawn.transform.rotation
        );

        Debug.Log(isCounterTerrorist
            ? "You spawned as Counter Terrorist"
            : "You spawned as Terrorist");
    }
}