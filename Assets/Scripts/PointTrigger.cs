using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointTrigger : MonoBehaviour
{
    public static event Action<int> OnPlayerAddedPoint;

    private int _point = 1;

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>())
        {
            OnPlayerAddedPoint?.Invoke(_point);
        }   
    }
}
