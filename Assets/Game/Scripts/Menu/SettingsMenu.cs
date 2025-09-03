using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] GameObject graphicPanel;
    [SerializeField] GameObject audioPanel;
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject optionPanel;

    [SerializeField] AudioMixer audioMixer;
    [SerializeField] TMP_Dropdown resolutionDropdown;
    Resolution[] resolutions;


    private void Start()
    {
        graphicPanel.SetActive(false);
        audioPanel.SetActive(false);
        optionPanel.SetActive(false);
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();

        int currentResolutionIndex = 0;
        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height + " @ " + resolutions[i].refreshRateRatio + " Hz";
            options.Add(option);

            if (resolutions[i].width == Screen.currentResolution.width && resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();
    }

    public void OpenGraphicPanel()
    {
        graphicPanel.SetActive(true);
        audioPanel.SetActive(false);
    }

    public void OpenAudioPanel()
    {
        graphicPanel.SetActive(false);
        audioPanel.SetActive(true);
    }

    public void BackButton()
    {
        graphicPanel.SetActive(false);
        audioPanel.SetActive(false);
        optionPanel.SetActive(false);
        pausePanel.SetActive(true);

    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }

    public void SetVolume(float volume)
    {
        audioMixer.SetFloat("volume",volume);
    }

    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
    }


}
