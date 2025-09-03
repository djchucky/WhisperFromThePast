using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VoiceSequenceManager : MonoBehaviour
{
    [SerializeField] private GameObject voiceSubtitleCanvas;
    [SerializeField] private TMP_Text subtitleText; // Campo per mostrare i sottotitoli
    [SerializeField] private AudioSource voiceAudioSource; // AudioSource per riprodurre i clip
    [SerializeField] private string[] voiceLines; // Array di sottotitoli
    [SerializeField] private AudioClip[] clips; // Array di clip audio corrispondenti
    [SerializeField] private float[] durations; // Durate di ogni sottotitolo (in secondi)

    private void Start()
    {
        if (voiceLines.Length != clips.Length || voiceLines.Length != durations.Length)
        {
            Debug.LogError("Gli array voiceLines, clips e durations devono avere la stessa lunghezza!");
            return;
        }

    }

    public IEnumerator TriggerSequence()
    {
        // Attiva il canvas dei sottotitoli
        voiceSubtitleCanvas.SetActive(true);

        for (int i = 0; i < voiceLines.Length; i++)
        {
            yield return new WaitForSeconds(1f);
            // Mostra il sottotitolo e riproduce l'audio
            voiceAudioSource.clip = clips[i];
            voiceAudioSource.Play();
            yield return new WaitForSeconds(0.8f);
            subtitleText.text = voiceLines[i];

            // Attendi la durata specificata per questo elemento
            yield return new WaitForSeconds(durations[i]);

            // Cancella il sottotitolo
            subtitleText.text = "";
        }

        // Disattiva il canvas dei sottotitoli alla fine
        voiceSubtitleCanvas.SetActive(false);
    }
}
