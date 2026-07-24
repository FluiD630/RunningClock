using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    private void Update()
    {
        Debug.Log(currentState);
    }
    public enum PlayerState
    {
        Idle,
        Moving,
        Jumping,
        Pushing,
        GameOver
    }



    public PlayerState currentState;



    public void Setstate(PlayerState currentState)
    {
        this.currentState = currentState;
    }
}
