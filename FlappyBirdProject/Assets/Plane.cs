using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
public class Plane : MonoBehaviour
{
    [SerializeField] private float _velicity = 1.5f;
    [SerializeField] private float _rotationSpeed = 10f;
    [SerializeField] public float planespeed;

    private Rigidbody2D _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        planespeed = FindAnyObjectByType<camerasidescroll>().sidescrollspeed;
    }

   

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _velicity);
        }
        //(du kan använda både musen och space.)
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Spike"))
        {
            FindAnyObjectByType<spikespawner>().score++;
            FindAnyObjectByType<spikespawner>().Score_text.text = FindAnyObjectByType<spikespawner>().score.ToString();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("DEATH") || collision.gameObject.CompareTag("Spike"))
        {
            FindAnyObjectByType<camerasidescroll>().sidescrollspeed = 0;
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        transform.rotation = Quaternion.Euler(0, 0, _rb.linearVelocity.y * -_rotationSpeed);
        _rb.linearVelocityX = planespeed;
    } 
}
