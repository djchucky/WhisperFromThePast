using FPS.Audio;
using FPS.Core;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicBox : MonoBehaviour, I_Interact
{
    private bool hasActivated = false;
    private AudioSource audioSource;
    [SerializeField] private float checkTime = 5f; // Tempo in secondi per attivare l'evento

    private void Start()
    {
        audioSource = GetComponentInChildren<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError("AudioSource non trovato nell'oggetto MusicBox.");
        }
    }

    public void Interact()
    {
        InteractEvent();
    }

    private void InteractEvent()
    {
        if (!hasActivated && audioSource != null)
        {
            hasActivated = true;
            audioSource.Play();
            StartCoroutine(StartEvent());
        }
    }
    private IEnumerator StartEvent()
    {
        Debug.Log("Inizio evento Cinematic Music Box");

        // Aspetta finché l'AudioSource non raggiunge il tempo specificato
        while (audioSource.isPlaying && audioSource.time < checkTime)
        {
            yield return null; // Aspetta il prossimo frame
        }

        // Controlla che l'AudioSource sia ancora in riproduzione per sicurezza
        if (audioSource.isPlaying)
        {
            Debug.Log("Tempo specificato raggiunto. Avvio evento.");

            // Disattiva la torcia
            Flashlight flashlight = FindAnyObjectByType<Flashlight>();
            if (flashlight != null)
            {
                flashlight.canTurn = false;
                flashlight.gameObject.SetActive(false);
            }
            else
            {
                Debug.LogWarning("Flashlight non trovato. Assicurati che esista una torcia nella scena.");
            }

            // Avvia la sequenza cinematica
            TriggerCinematic();
            yield return new WaitForSeconds(18f);
            SceneManager.LoadSceneAsync(3);
        }
        else
        {
            Debug.LogWarning("L'AudioSource ha smesso di riprodurre prima di raggiungere il tempo specificato.");
        }
    }

    private void TriggerCinematic()
    {
        CinematicTrigger cinematicTrigger = GameObject.Find("Cinematics/MusicBoxCinematic/MusicBoxSequence")?.GetComponent<CinematicTrigger>();
        if (cinematicTrigger != null)
        {
            cinematicTrigger.PlayCinematic();
            MusicBoxHandlerVoice musicBoxHandlerVoice = FindAnyObjectByType<MusicBoxHandlerVoice>();
            musicBoxHandlerVoice.StartDialogueMusicBoxCinematic();
        }
        else
        {
            Debug.LogError("CinematicTrigger non trovato: verifica il percorso dell'oggetto.");
        }
    }

}
