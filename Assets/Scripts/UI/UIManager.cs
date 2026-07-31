using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] Image image;  
    [SerializeField] UITimeMultiplairData timeMultiplairData;
    [SerializeField] TextMeshProUGUI TimerText;
    [SerializeField] float timer = 60;

   
    private void Update()
    {

        switch (player.currentState)
        {
            case Player.PlayerState.Idle:
                timer -= Time.deltaTime*timeMultiplairData.TMforIdel;
                image.color = Color.blue;
                break;
            case Player.PlayerState.Moving:
                timer -= Time.deltaTime*timeMultiplairData.TMforMoving;
                image.color = Color.red;
                break;
            case Player.PlayerState.Jumping:
                timer -= Time.deltaTime*timeMultiplairData.TMforJumping;
                break;
            case Player.PlayerState.Pushing:
                timer -= Time.deltaTime*timeMultiplairData.TMforPushing;
                break;
            case Player.PlayerState.leverHandling:
                timer -= Time.deltaTime*timeMultiplairData.TMforLeverpulling;
                break;
        }
       
        TimerText.text = timer.ToString("F2");
      
    }
    
    public void GetTimerText(int timerText)
    {

        timer -= timerText;
    }
    public float GetTimer()
    {
        return timer;
    }






}
