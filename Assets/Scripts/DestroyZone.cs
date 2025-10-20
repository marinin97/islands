using System;
using UnityEngine;

public class DestroyZone : MonoBehaviour
{
    public static event Action OnDestroyed;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Player>(out var player))
        {
            OnDestroyed?.Invoke();
            player.GetComponent<SpriteRenderer>().enabled = false;
            player.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        }

        if (collision.GetComponent<Desk>())
        {
            Destroy(collision.gameObject);
        }

        //if (collision.TryGetComponent<Desk>(out var desk))
        //{
        //    if (desk.transform.position == transform.position)
        //    {
        //        Destroy(collision.gameObject);
        //    }            
        //}


        Destroy(collision.gameObject, 5f);
    }
}
