using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    [SerializeField] LevelManager levelManager;
    [SerializeField] UIManager UImanager;
    []
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        
        levelManager.LevelComplete(UImanager.GetTimer());
    }
}
