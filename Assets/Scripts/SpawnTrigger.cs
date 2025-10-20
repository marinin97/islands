using System;
using UnityEngine;

public class SpawnTrigger : MonoBehaviour
{
    public static event Action OnPlyaerPassed;
    public static event Action OnDeskCreated;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>())
        {
            OnPlyaerPassed?.Invoke();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>())
        {
            OnDeskCreated?.Invoke();
        }
    }
}
