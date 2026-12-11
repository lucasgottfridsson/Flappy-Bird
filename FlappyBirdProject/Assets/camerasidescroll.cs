using UnityEngine;

public class camerasidescroll : MonoBehaviour
{
   
    [SerializeField] public float sidescrollspeed;


   Rigidbody2D camera_rb;

    private void Start()
    {
        camera_rb = GetComponent<Rigidbody2D>();
    }


    void FixedUpdate()
    {
        camera_rb.linearVelocityX = transform.right.x * sidescrollspeed;

    }
}
