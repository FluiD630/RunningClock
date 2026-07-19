using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{

    public enum PlayerState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver
    }



    public PlayerState currentState;



    public void Setstate(PlayerState currentState)
    {
        this.currentState = currentState;
    }
}
