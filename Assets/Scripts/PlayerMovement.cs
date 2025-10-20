using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public static event Action OnPlayerMoved;
    public float Speed;  
  
    private Animator _animator;
    private Rigidbody2D _rigidbody;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        PauseManager.OnGamePaused += PauseMove;
    }

    private void OnDisable()
    {
        PauseManager.OnGamePaused -= PauseMove;
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        if (Input.GetKey(KeyCode.D))
        {
            _animator.SetFloat("Move", 1);
            transform.position += Vector3.right * Speed * Time.deltaTime;
            OnPlayerMoved?.Invoke();
        }  
        else 
        {
            _animator.SetFloat("Move", 0);
        }
    }

    private void PauseMove(bool move)
    {
        if (move)
        {
            Speed = 2;
        }
        else
        {
            Speed = 0;
        }
    }

}
