using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    public GameObject explosionPrefab;   
    public SoulCounter soulCounter;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Human") // to check if a human got hit
        {
            GameObject boom = Instantiate(explosionPrefab, other.transform.position, Quaternion.identity);
            // remove the explosion after its 4 frames
            Destroy(boom, 0.32f);   
            Destroy(other.gameObject);
            soulCounter.AddSoul();
        }
    }
}
