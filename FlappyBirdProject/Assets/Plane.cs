using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
public class Plane : MonoBehaviour
{
    [SerializeField] private float _velicity = 1.5f;
    [SerializeField] private float _rotationSpeed = 10f;

    private Rigidbody2D _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            _rb.linearVelocity = Vector2.up * _velicity;
        }
       
        
        
    }
    private void FixedUpdate()
    {
        transform.rotation = Quaternion.Euler(0, 0, _rb.linearVelocity.y * -_rotationSpeed);
        _rb.linearVelocityX = transform.right.x * FindAnyObjectByType<camerasidescroll>().sidescrollspeed;
    } 
}
