using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField]float moveSpeed = 2f;
    [SerializeField]float jumpForce = 10f;
    [SerializeField]float IsGroundLine = 1f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField]UIManager uiManager;
        

        bool isGrounded = false;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    private void Update()
    {
        CanJumpAgain();

        Movement();

        Jump();
        

    }

    private void CanJumpAgain()
    {

        RaycastHit2D hit = Physics2D.Linecast(transform.position, transform.position + Vector3.down * IsGroundLine,groundLayer);

        isGrounded = hit.collider != null;

       // Debug.Log(hit.collider.name);

        Debug.DrawRay(transform.position, Vector2.down * IsGroundLine, Color.red);

        
    }

    private void Jump()
    {
      
      if (isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame)
      {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
      }
        
    }

    private void Movement()
    {


        float move = 0;
             uiManager.GetTimerText(0);

        if (Keyboard.current.aKey.isPressed)
            move = -1;
             uiManager.GetTimerText(1);

        if (Keyboard.current.dKey.isPressed)
            move = 1;
             uiManager.GetTimerText(1);

        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

    }
}
