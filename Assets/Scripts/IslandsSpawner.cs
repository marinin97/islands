using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IslandsSpawner : MonoBehaviour
{
    public GameObject IslandPrefab;
    public float MinX, MaxX;
    private float _spawnPositionYMin = -5f;
    private float _spawnPositionYMax = -1f;

    private void Awake()
    {
        SpawnTrigger.OnPlyaerPassed += SpawnIsland;
    }

    private void SpawnIsland()
    {

        GameObject islands = Instantiate(IslandPrefab, transform.position, Quaternion.identity);
        islands.transform.position = new Vector3(
            transform.position.x + Random.Range(Mathf.Abs(MinX), Mathf.Abs(MaxX)),
            Random.Range(_spawnPositionYMin, _spawnPositionYMax),
            islands.transform.position.z);
    }

    private void OnDisable()
    {
        SpawnTrigger.OnPlyaerPassed -= SpawnIsland;
    }
}
