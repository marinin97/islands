using UnityEngine;

public class Desk : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    private GameObject _deskInstance;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _deskInstance = gameObject;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            _rigidbody.bodyType = RigidbodyType2D.Dynamic;
            Player.OnPlayerSpacePressed -= IncreaseDeskSizeX;
            _deskInstance = null;
        }
    }

    private void IncreaseDeskSizeX()
    {
        float deskSizeX = _deskInstance.transform.localScale.x;
        deskSizeX += 0.5f;
        _deskInstance.transform.localScale = new Vector2(deskSizeX, _deskInstance.transform.localScale.y);
    }

    private void OnEnable()
    {
        Player.OnPlayerSpacePressed += IncreaseDeskSizeX;
    }

    
}
