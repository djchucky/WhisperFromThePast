using FPS.Audio;
using System.Collections;
using TMPro;
using UnityEngine;

public class TimerLibraryPuzzle : MonoBehaviour
{
    private LibraryPuzzleManager libraryPuzzleManager;
    [SerializeField] AI_Mover aiMover;
    private AudioManager audioManager;
    private AudioSource[] audioSources;

    [Header("UI")]
    [SerializeField] TextMeshProUGUI timerText;

    [Space(10)]
    [Header("Set Timers for Scary Moments Songs")]
    [SerializeField] float timerFirstSoundCap;
    [SerializeField] float timerSecondSoundCap;
    [SerializeField] float timerThirdSoundCap;
    [SerializeField] float remainingTime;

    [Header("Target For Knocking Door")]
    [SerializeField] GameObject moveTarget;

    [Header("Distance From Door")]
    [SerializeField] float distanceFromDoor = 0.5f;

    [Space(10)]
    [Header("Settings Player and Camera")]
    [SerializeField] GameObject player;
    [SerializeField] AudioClip suspenceClip;
    [SerializeField] GameObject lightRoom;
    [SerializeField] GameObject timerCanvas;

    private void OnEnable()
    {       
        audioSources = aiMover.GetComponents<AudioSource>();
        libraryPuzzleManager = FindAnyObjectByType<LibraryPuzzleManager>();
        audioManager = FindAnyObjectByType<AudioManager>();
        StartCoroutine(StartCountDown());
    }

    IEnumerator StartCountDown()
    {
        while (remainingTime > 0 && !libraryPuzzleManager.IsPuzzleCompleted)
        {
            // Aggiorna il timer
            remainingTime -= Time.deltaTime;
            UpdateTimerText();

            // Controlla se è il momento di eseguire un'azione
            if (remainingTime <= timerFirstSoundCap && !audioSources[0].enabled)
            {
                TriggerFirstSound();
            }

            // Controlla se l'AI ha raggiunto la destinazione
            if (Vector3.Distance(aiMover.GetComponent<Transform>().position, moveTarget.transform.position) < distanceFromDoor)
            {
                TriggerSecondSound();
            }

            yield return null;
        }

        // Se il puzzle è stato completato prima dello scadere del tempo
        if (libraryPuzzleManager.IsPuzzleCompleted && remainingTime > 0)
        {
            // Ferma tutti i suoni e disabilita l'AI
            StopAllSoundsAndDisableAI();
            timerText.gameObject.SetActive(false);
            TriggerCinematic();
        }
        else
        {
            // Il tempo è scaduto e il puzzle non è stato completato
            HandleTimeUp();
        }
    }

    private void UpdateTimerText()
    {
        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void TriggerFirstSound()
    {
        aiMover.MoveTo(moveTarget.transform.position);  // Muovi l'AI verso il target
        audioSources[0].enabled = true;  // Attiva il primo suono
        Debug.Log("TriggerFirstSound: AI is moving towards the target.");
    }

    private void TriggerSecondSound()
    {
        aiMover.StopMovement();  // Ferma l'AI quando arriva vicino alla porta
        audioSources[1].enabled = true;  // Attiva il secondo suono
        Debug.Log("TriggerSecondSound: AI stopped at the target.");
    }

    private void TriggerCinematic()
    {
        CinematicTrigger cinematicTrigger = GameObject.Find("PuzzeCompleteSequence").GetComponent<CinematicTrigger>();
        cinematicTrigger.PlayCinematic();  // Attiva la cinematica finale
        Debug.Log("TriggerCinematic: Cinematic sequence started.");
    }

    private void HandleTimeUp()
    {
        // Assicurati che il timer non scenda sotto lo zero e imposta il testo finale
        remainingTime = 0;
        timerText.text = "00:00";
        libraryPuzzleManager.ClosePuzzle();
        libraryPuzzleManager.gameObject.layer = 2;
        libraryPuzzleManager.enabled = false;

        // Ferma tutti i suoni
        StopAllSoundsAndDisableAI();
        aiMover.gameObject.SetActive(true);
        
        // Fai muovere l'AI verso il giocatore finché non arriva a una certa distanza
        StartCoroutine(MoveAITowardsPlayer());
    }

    private void StopAllSoundsAndDisableAI()
    {
        foreach (AudioSource audioSource in audioSources)
        {
            audioSource.enabled = false;  // Ferma tutti i suoni
        }
        aiMover.gameObject.SetActive(false);
        
    }

    private IEnumerator MoveAITowardsPlayer()
    {
        lightRoom.SetActive(false);
        yield return new WaitForSeconds(1f);
       //Audio Suspence
        audioManager.PlaySfxEffect(suspenceClip, 1f);

        yield return new WaitForSeconds(5.5f);
       
        // Apri le porte come indicato nel puzzle manager
        LibraryPuzzleManager libraryPuzzleManager = FindAnyObjectByType<LibraryPuzzleManager>();
        libraryPuzzleManager.OpenDoors();
        audioSources[2].enabled = true;

        yield return new WaitForSeconds(2f);

        while (Vector3.Distance(aiMover.transform.position, player.transform.position) > 1.5f)
        {
            aiMover.MoveTo(player.transform.position);  // Continua a muovere l'AI verso il giocatore
            Debug.Log("AI is moving towards the player.");
            yield return null;  // Aspetta un frame
        }

        GameManager gameManager = FindAnyObjectByType<GameManager>();
        gameManager.GameOverJumpscare();
        timerCanvas.SetActive(false);
        aiMover.GetComponent<Transform>().gameObject.SetActive(false);
        yield return new WaitForSeconds(5f);       
        gameManager.SetIsAlive(false);
        gameManager.SetGameOver(true);
        
    }

}
