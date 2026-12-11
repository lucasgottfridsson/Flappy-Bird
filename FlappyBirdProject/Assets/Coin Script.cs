using UnityEngine;

public class CoinScript : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Plane"))
        {
            Debug.Log("PickedUp Coin");
            Destroy(gameObject);

        }
    }
}
