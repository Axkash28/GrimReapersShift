using UnityEngine;

public class KongStrong : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float spinSpeed = 90f;

    void Update()
    {
        transform.Rotate(0, spinSpeed * Time.deltaTime, 0);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //destroy kongstrong
        if (other.gameObject.tag == "Player")
        {
            Destroy(gameObject);
        }
    }

    
}
