using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Lever : MonoBehaviour
{
    [SerializeField]Player player;
    [SerializeField]SpriteRenderer spriteRenderer;
    [SerializeField]float activeTime = 3;
    float timer;

    bool isActivate = false;
    bool isPlayerInRange = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerInRange = true;
            Debug.Log(isPlayerInRange);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerInRange = false;
            //Debug.Log(isPlayerInRange);
            timer = 0f;     
        }
    }
    
    private void Update()
    {
        if (isActivate)
            return;

        if (isPlayerInRange && Keyboard.current.eKey.isPressed)
        {
            player.Setstate(Player.PlayerState.leverHandling);
            

            timer += Time.deltaTime;
            Debug.Log(timer);

            if (timer >= activeTime)
            {
                isActivate = true;
                //Debug.Log("Activated");
                spriteRenderer.color = Color.red;
                player.Setstate(Player.PlayerState.Idle);
            }
        }
        else
        {
            timer = 0;
        }
    }
   
}
