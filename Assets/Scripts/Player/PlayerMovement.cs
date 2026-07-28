using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField]Player player;
    [SerializeField]float moveSpeed = 2f;
    [SerializeField]float jumpForce = 10f;
    [SerializeField]float IsGroundLine = 1f;
    [SerializeField]private LayerMask groundLayer;
    [SerializeField]private LayerMask crateLayer;
    [SerializeField]UIManager uiManager;
     
    bool isGrounded = false;
    bool isMoving = false;
   
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    private void Update()
    {
        CanJumpAgain();

        if (player.currentState != Player.PlayerState.leverHandling)
        {
            Movement();
        }

        Jump();
        

    }


    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Crate"))
        {
            if (isMoving)
            {
                player.Setstate(Player.PlayerState.Pushing);
            }
        }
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
            player.Setstate(Player.PlayerState.Jumping);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
      }
        
    }

    private void Movement()
    {

        float move = 0;

        if (move == 0)
           isMoving = false;
          player.Setstate(Player.PlayerState.Idle);
        

        if (Keyboard.current.aKey.isPressed)
            move = -1;
             
        if (Keyboard.current.dKey.isPressed)
            move = 1;
       
        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

            isMoving = rb.linearVelocity.x > 0||rb.linearVelocity.x < 0;
        if (isMoving)
        {
            player.Setstate(Player.PlayerState.Moving);
        }

    }
}
