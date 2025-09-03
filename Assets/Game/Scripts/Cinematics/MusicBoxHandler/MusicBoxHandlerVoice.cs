using System.Collections;
using TMPro;
using UnityEngine;

public class MusicBoxHandlerVoice : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioSource voiceAudiosource;
    [SerializeField] private AudioClip musicBoxCinematicClips;

    [Header("Text Area")]
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private string[] voiceLines;

    [SerializeField] GameObject voiceSubtitleCanvas;

    public void StartDialogueMusicBoxCinematic()
    {
        StartCoroutine(StartScene());
    }

    IEnumerator StartScene()
    {
        voiceSubtitleCanvas.SetActive(true);

        yield return new WaitForSeconds(8f);
        subtitleText.text = voiceLines[0];
        voiceAudiosource.clip = musicBoxCinematicClips; voiceAudiosource.Play();

        yield return new WaitForSeconds(4f);
        subtitleText.text = voiceLines[1];

        yield return new WaitForSeconds(3.5f);
        subtitleText.text = "";
        voiceSubtitleCanvas.SetActive(false);


    }
}
