using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField]TextMeshProUGUI TimerText;
    
    [SerializeField]int count = 60;

   
    private void Update()
    {

        
        TimerText.text = count.ToString();
    }

    public void GetTimerText(int timerText)
    {

        count -= timerText;
    }
}
