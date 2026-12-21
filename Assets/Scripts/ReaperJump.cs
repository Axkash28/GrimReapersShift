using UnityEngine;
using UnityEngine.InputSystem;

public class ReaperJump : MonoBehaviour
{
    public float jumpPower = 12f;
    private Rigidbody2D rb;
    private bool onGround = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        //jump if the player presses space and is on the ground
        if (Keyboard.current.spaceKey.wasPressedThisFrame && onGround)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            onGround = false;
        }
    }

    //if the player collides with another game object tagged ground, he can jump from that aswell
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Ground")
        {
            onGround = true;
        }
    }
}