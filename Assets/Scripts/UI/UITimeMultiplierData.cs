using System.IO.Enumeration;
using UnityEngine;


[CreateAssetMenu(fileName = "TimeMultipierData", menuName = "TimeMultiplier")] 
public class UITimeMultiplairData : ScriptableObject
{
    
    public float TMforIdel;
    public float TMforMoving;
    public float TMforJumping;
    public float TMforPushing;
    public float TMforLeverpulling;

}
