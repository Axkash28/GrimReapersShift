using UnityEngine;

public class HumanGround : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Did we hit the ground?
        if (collision.gameObject.tag == "Ground")
        {
            //destroy human
            Destroy(gameObject);   
        }
    }
}