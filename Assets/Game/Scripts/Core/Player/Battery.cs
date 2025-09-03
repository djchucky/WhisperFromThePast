using FPS.Core;
using TMPro;
using UnityEngine;

public class Battery : MonoBehaviour, I_Interact
{

    public delegate void BatteryInventoryChange(int amount);
    public static event BatteryInventoryChange OnBatteryTaken;

    private int batteryIncreaseNumber = 2;

    public void Interact()
    {
        if(OnBatteryTaken  != null)
        {
            OnBatteryTaken(batteryIncreaseNumber);
            Destroy(this.gameObject,0.2f);
        }
    }

}
