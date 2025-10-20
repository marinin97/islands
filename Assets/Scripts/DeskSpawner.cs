using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeskSpawner : MonoBehaviour
{
    public Player Player;

    [SerializeField] private GameObject _deskPrefab;

    private float _offsetX = 2f;
    private float _offsetY = -1f;

    private void Awake()
    {
        SpawnTrigger.OnDeskCreated += SpawnDesk;
    }

    private void SpawnDesk()
    {
        
         Instantiate(_deskPrefab, Player.gameObject.transform.position +
           new Vector3(_offsetX, _offsetY), Quaternion.Euler(0f, 0f, 45f));
    }    

    private void OnDisable()
    {
        SpawnTrigger.OnDeskCreated -= SpawnDesk;
    }
}
