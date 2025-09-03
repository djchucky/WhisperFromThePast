using FPS.Core;
using TMPro;
using UnityEngine;

public class BatteryInventory : MonoBehaviour
{
    [SerializeField] int batteryCount;
    [SerializeField] TMP_Text batteryCountText;
    Flashlight flashlight;

    [Header("Intensity Setting")]
    [SerializeField] float intensityValue;
    [SerializeField] float intensityAngle;
    [SerializeField] float rechargeThreshold = 0.25f;



    private void OnEnable()
    {
        Battery.OnBatteryTaken += AddBatteries;
    }

    private void OnDisable()
    {
        Battery.OnBatteryTaken -= AddBatteries;
    }

    void Start()
    {
        UpdateBatteryCount();
        flashlight =  FindFirstObjectByType<Flashlight>();
        intensityValue = flashlight.MaxIntensity / 2;
        intensityAngle = flashlight.MaxAngle / 2;

    }


    void Update()
    {
        UpdateBatteryCount();
        RechargeFlashlight();

    }

    void AddBatteries(int amount)
    {
        batteryCount += amount;
    }
    void UpdateBatteryCount()
    {
        batteryCountText.text = "Batteries: " + batteryCount.ToString();
    }

    void RechargeFlashlight()
    {
        if (batteryCount > 1)
        {
            if (Input.GetKeyDown(KeyCode.R) && flashlight.CurrentIntensity < flashlight.MaxIntensity * rechargeThreshold)
            {
                float newIntensity = flashlight.CurrentIntensity + intensityValue;

                // Controlla che il nuovo valore di intensità non superi il massimo
                if (newIntensity <= flashlight.MaxIntensity)
                {
                    batteryCount -= 2;
                    flashlight.RestoreIntensity(intensityValue);
                    flashlight.RestoreAngle(intensityAngle);
                }
                else
                {                  
                    float remainingIntensity = flashlight.MaxIntensity - flashlight.CurrentIntensity;
                    float remainingAngle = flashlight.MaxAngle - flashlight.CurrentAngle;
                    flashlight.RestoreIntensity(remainingIntensity);
                    flashlight.RestoreAngle(remainingAngle); 
                    batteryCount -= 2;
                }
            }
        }
    }

}
