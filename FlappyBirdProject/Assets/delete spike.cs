using System.Collections;
using UnityEngine;

public class deletespike : MonoBehaviour
{
    IEnumerator Start()
    {
       
        
            yield return new WaitForSeconds(4);
        if (FindAnyObjectByType<camerasidescroll>().sidescrollspeed > 0)
        {
            Destroy(gameObject);
        }
           
        
        
    }
}
