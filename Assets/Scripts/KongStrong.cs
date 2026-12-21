using UnityEngine;

public class KongStrong : MonoBehaviour
{
    public float spinSpeed = 90f;

    void Update()
    {
        //rotate kongstrong.
        transform.Rotate(0, spinSpeed * Time.deltaTime, 0);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // destroy kongstrong
        if (other.gameObject.tag == "Player")
        {
            Destroy(gameObject);
        }
    }
}
