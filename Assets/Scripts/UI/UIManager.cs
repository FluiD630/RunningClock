using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] UITimeMultiplairData timeMultiplairData;
    [SerializeField] TextMeshProUGUI TimerText;
    [SerializeField] float timer = 60;

   
    private void Update()
    {

        switch (player.currentState)
        {
            case Player.PlayerState.Idle:
                timer -= Time.deltaTime*timeMultiplairData.TMforIdel;
                break;
            case Player.PlayerState.Moving:
                timer -= Time.deltaTime*timeMultiplairData.TMforMoving;
                break;
            case Player.PlayerState.Jumping:
                timer -= Time.deltaTime*timeMultiplairData.TMforJumping;
                break;
        }
       
        TimerText.text = timer.ToString("F2");
      
    }
    
    public void GetTimerText(int timerText)
    {

        timer -= timerText;
    }





}
