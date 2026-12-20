using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ReaperMovement : MonoBehaviour
{
    public float speed = 9f; // how fast the reaper moves
    public float minX = -8f; // furthest he can go left
    public float maxX = 8f; // furthest he can go right
    private Animator animator;
    private bool canDash = true;
    private bool isDashing;
    [SerializeField] private float dashingPower = 24f;
    [SerializeField] private float dashingTime = 0.2f;
    [SerializeField] private float dashingCooldown = 1f;
    private bool isRunning;
    [SerializeField] private TrailRenderer tr;
    public GameObject attackHitbox;   // drag AttackHitbox here
    public AudioClip swingSound;
    AudioSource audioSource;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
       animator = GetComponent<Animator>();
       attackHitbox.SetActive(false);   // hitbox off at the start
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isDashing)
        {
            return;
        }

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

        // Flip the reaper depending on the direction he moves
        if (move < 0)
        {
            spriteRenderer.flipX = true;
        }
        if (move > 0)
        {
            spriteRenderer.flipX = false;
        }

        // Dash
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && canDash)
        {
            StartCoroutine(Dash());
        }

        // Attack
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            animator.SetTrigger("Attack");
            audioSource.PlayOneShot(swingSound);
            attackHitbox.SetActive(true);        // hitbox on
            Invoke("HideHitbox", 0.3f);          // turn it off after 0.3 seconds
        }

        //running
        if (move != 0)
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }
    }
    void HideHitbox()
    {
        attackHitbox.SetActive(false);
    }

    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;

        // Dash the way he's facing
        float direction = 1f;
        if (spriteRenderer.flipX)
        {
            direction = -1f;
        }

        rb.linearVelocity = new Vector2(direction * dashingPower, 0f);
        tr.emitting = true;

        yield return new WaitForSeconds(dashingTime);

        rb.linearVelocity = Vector2.zero;   // stop the dash
        tr.emitting = false;

        // Keep him on screen after the dash
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;

        isDashing = false;

        yield return new WaitForSeconds(dashingCooldown);
        canDash = true;
    }
} 