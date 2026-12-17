using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovment : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask floorLayer;
    [SerializeField] private LayerMask outLayer;
    [SerializeField] private float baseSpeed;
    [SerializeField] private float baseJumpForce;
    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioClip walk;

    private float horizontal;
    private float speed;
    private float jumpForce;
    private bool isFacingRight;

    private void Awake()
    {
        speed = baseSpeed;
        jumpForce = baseJumpForce;
    }
    void Update()
    {
        Movement();
    }
    private void Movement()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocityY);
        Flip();
        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
            SoundManager.instance.PlaySound(jump,groundCheck);
        }
        if (Input.GetButtonUp("Jump") && rb.linearVelocityY > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, rb.linearVelocityY * 0.5f);
        }
    }
    private bool IsGrounded()
    {
        if (Physics2D.OverlapCircle(groundCheck.position, 0.5f, outLayer))
        {
            SceneManager.LoadScene(1);
        }
        return Physics2D.OverlapCircle(groundCheck.position, 0.25f, floorLayer);
    }
    private void Flip()
    {
        if (isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }
}
