using UnityEngine;

public class Crate : MonoBehaviour
{
    [SerializeField] private int maxJumps = 2;

    private int jumpCount = 0;

    public void PlayerLanded()
    {
        jumpCount++;

        Debug.Log("Jump Count : " + jumpCount);

        if (jumpCount >= maxJumps)
        {
            Destroy(gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y < -0.8f)
            {
                PlayerLanded();
                break;
            }
        }
    }
}