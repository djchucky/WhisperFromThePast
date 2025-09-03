using FPS.Audio;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class IntroHandler : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioSource voiceAudiosource;
    [SerializeField] private AudioClip[] introVoiceClips;

    [Header("Text Area")]
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private string[] voiceLines;

    [Header("Place and Date")]
    [SerializeField] private GameObject placeText;
    [SerializeField] private GameObject dateText;

    [Header("Panels")]
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject gameTitle;
    [SerializeField] private GameObject menu;



    private void Start()
    {
        StartCoroutine(StartIntroScene());
    }

    IEnumerator StartIntroScene()
    {
        yield return new WaitForSeconds(7f);
        placeText.SetActive(true);

        yield return new WaitForSeconds(1f);
        dateText.SetActive(true);

        yield return new WaitForSeconds(3f);
        placeText.SetActive(false);
        dateText.SetActive(false);
        
        yield return new WaitForSeconds(1.5f);
        subtitleText.text = voiceLines[0];
        voiceAudiosource.clip = introVoiceClips[0];
        voiceAudiosource.Play();
        yield return new WaitForSeconds(2f);
        subtitleText.text = "";

        yield return new WaitForSeconds(2.5f);
        subtitleText.text = voiceLines[1];
        voiceAudiosource.clip = introVoiceClips[1];
        voiceAudiosource.Play();
        yield return new WaitForSeconds(3f);
        subtitleText.text = "";

        yield return new WaitForSeconds(4.5f);
        subtitleText.text = voiceLines[2];
        voiceAudiosource.clip = introVoiceClips[2];
        voiceAudiosource.Play();
        yield return new WaitForSeconds(5f);
        subtitleText.text = "";

        yield return new WaitForSeconds(3f);
        subtitleText.text = voiceLines[3];
        voiceAudiosource.clip = introVoiceClips[3];
        voiceAudiosource.Play();
        yield return new WaitForSeconds(8f);
        subtitleText.text = "";

        yield return new WaitForSeconds(2f);
        Cursor.visible = true;
        panel.SetActive(false);

        yield return new WaitForSeconds(0.3f);
        gameTitle.SetActive(true);

        yield return new WaitForSeconds(1.2f);
        menu.SetActive(true);






    }
}
