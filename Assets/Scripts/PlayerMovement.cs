using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    public Animator animator;
    public VirtualJoystick joystick; // referencia al joystick
    public SpriteRenderer spriteRenderer; // referencia al sprite del jugador

    private Vector2 moveInput;

    void Update()
    {
        moveInput = new Vector2(joystick.Horizontal(), joystick.Vertical());

        if (animator != null)
        {
            animator.SetFloat("MoveX", moveInput.x);
            animator.SetFloat("MoveY", moveInput.y);
            animator.SetFloat("Speed", moveInput.sqrMagnitude);
        }
            // Flip del sprite
        if (spriteRenderer != null)
        {
            if (moveInput.x > 0.01f)
                spriteRenderer.flipX = false; // mira a la derecha
            else if (moveInput.x < -0.01f)
                spriteRenderer.flipX = true;  // mira a la izquierda
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveInput.normalized * moveSpeed * Time.fixedDeltaTime);
    }
}
