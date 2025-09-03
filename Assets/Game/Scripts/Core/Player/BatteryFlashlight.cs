using FPS.Core;
using UnityEngine;
using UnityEngine.UI;

public class BatteryFlashlight : MonoBehaviour
{
    private Flashlight flashlight;
    private float quarter;

    [SerializeField] Sprite[] batteryImages;
    [SerializeField] GameObject canvasBattery;
    [SerializeField] GameObject canvasBatteryPercentage;
    [SerializeField] GameObject batteriesNumberText;

 

    private void Start()
    {
        flashlight = FindFirstObjectByType<Flashlight>();
        if (flashlight == null )
        {
            Debug.Log("Flashlight is null on battery script");
        }

        float maxIntensity = flashlight.MaxIntensity;
        quarter = maxIntensity / 4;

        canvasBattery.SetActive(false);
    }


    void Update()
    {
        UpdateCanvasBattery();
        BatteryUIUpdate();
    }

    private void UpdateCanvasBattery()
    {
        if (flashlight.IsFlashlightOn)
        {
            canvasBattery.SetActive(true);
            batteriesNumberText.SetActive(true);
        }
        else
        {
            canvasBattery.SetActive(false);
            batteriesNumberText.SetActive(false);
        }
    }

    private void BatteryUIUpdate()
    {
        float intensity = flashlight.CurrentIntensity;


        if (intensity >= 3 * quarter)
        {
            canvasBatteryPercentage.GetComponent<Image>().sprite = batteryImages[0];

        }

        else if (intensity >= 2 * quarter)
        {
            canvasBatteryPercentage.GetComponent<Image>().sprite = batteryImages[1];
        }

        else if (intensity >= 1 * quarter)
        {
            canvasBatteryPercentage.GetComponent<Image>().sprite = batteryImages[2];
        }

        else
        {
            canvasBatteryPercentage.GetComponent<Image>().sprite = batteryImages[3];
        }
    }
}
