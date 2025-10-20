using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectMover : MonoBehaviour
{
    public float Speed;

    private void Awake()
    {
        PlayerMovement.OnPlayerMoved += Move;
    }

    private void Move()
    {
        transform.position += Vector3.left * Speed * Time.deltaTime;
    }

    private void OnDisable()
    {
        PlayerMovement.OnPlayerMoved -= Move;
    }
}
