using UnityEngine;
using UnityEngine.InputSystem;

public class ReaperMovement : MonoBehaviour
{
    public float speed = 6f;      // how fast the reaper moves
    public float minX = -8f;      // furthest he can go left
    public float maxX = 8f;       // furthest he can go right

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float move = 0f;
        if (Keyboard.current.aKey.isPressed)
        {
            move = -1f;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            move = 1f;
        }

        // Move the reaper
        Vector3 pos = transform.position;
        pos.x = pos.x + move * speed * Time.deltaTime;

        // Stop him going off the edge of the screen
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;

        //to flip the reaper depending on the direction he moves
        if (move < 0)
        {
            spriteRenderer.flipX = true;
        }
        if (move > 0)
        {
            spriteRenderer.flipX = false;
        }
    }
}
