using FPS.Audio;
using UnityEngine;


[RequireComponent(typeof(UI_Data))]

public class LightSwitcher : MonoBehaviour, I_Interact
{
    
    private UI_Data uiController;
    private AudioManager audioManager;
    [SerializeField] int switchNumber;
    [SerializeField] GameObject[] lights;
    [SerializeField] AudioClip switcherSound;
    [SerializeField] bool isLightOn = false;
    private string textSwitchOn = "Turn lights on";
    private string textSwitchOff = "Turn lights off";


    private void Start()
    {
        uiController = GetComponent<UI_Data>();
        audioManager = FindAnyObjectByType<AudioManager>();
        uiController.InteractText = UpdateUi(isLightOn);
    }


    public void Interact()
    {
        isLightOn = !isLightOn;
        SwitchLights(isLightOn);

    }

    private void SwitchLights(bool isActive)
    {
        
        uiController.InteractText = UpdateUi(isLightOn);
        audioManager.PlaySfxEffect(switcherSound,0.3f);
        foreach (var light in lights)
        {
            light.SetActive(isActive);
        }
    }

    private string UpdateUi(bool isActive)
    {
        if (isActive)
        {
            return textSwitchOff;
        }

        else
        {
            return textSwitchOn;
        }
    }
}
