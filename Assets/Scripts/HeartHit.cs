using UnityEngine;

public class HeartHit : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // Heart hits the ground or the Reaper, destroy heart
        if (other.gameObject.tag == "Ground" || other.gameObject.tag == "Player")
        {
            Destroy(gameObject);
        }
      
        if (other.gameObject.tag == "Player")
        {
            other.GetComponent<SoulCounter>().LoseSoul();
        }
    }
}