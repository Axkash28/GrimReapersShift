using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    public GameObject explosionPrefab;
    public SoulCounter soulCounter;
    // drag the Explosion prefab here

    void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.gameObject.tag == "Human") // Did a human get hit?
        {
            GameObject boom = Instantiate(explosionPrefab, other.transform.position, Quaternion.identity);
            Destroy(boom, 0.32f);   // remove the explosion after its 4 frames
            Destroy(other.gameObject);
            soulCounter.AddSoul();
        }
    }
}
