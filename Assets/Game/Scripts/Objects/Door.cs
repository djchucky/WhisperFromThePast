using FPS.Audio;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum DoorType
{
    Classic,
    SlidingDoor
}

public enum DoorSide
{
    Left,
    Right
}

public enum DoorState
{
    Unlocked,
    Locked
}

[RequireComponent(typeof(UI_Data))]


public class Door : MonoBehaviour, I_Interact
{
    private AudioManager audioManager;
    private Animator animator;
    private UI_Data uiController;
    private bool isDoorMoving = false;

    [SerializeField] private float moveDoorX = 0.5f;
    [SerializeField] private float moveDoorZ = 0.5f;
    [SerializeField] private DoorType doorType;
    [SerializeField] private DoorSide doorSide;
    [SerializeField] private DoorState doorStatus;
    public DoorState DoorStatus { get { return doorStatus; } set { doorStatus = value; } }
    [SerializeField] private KeyType doorTypeKey;
    public KeyType DoorTypeKey { get { return doorTypeKey; } set { doorTypeKey = value; } }

    [Header("Audio Clips")]
    [SerializeField] private AudioClip[] doorAudios;
    [SerializeField] private AudioClip[] slidingDoorAudios;
    [SerializeField] private float volumeAudio = 0.3f;

    [Header("UI Canvas")]
    [SerializeField][TextArea] private string textLockedDoor = "The door is locked. I need a key to unlock it";
    [SerializeField][TextArea] private string textUnlockedDoor = "The door is unlocked.";

    private bool isOpen = false;
    public bool IsOpen { get { return isOpen; } }
    private bool hasKey = false;
    public bool HasKey { get { return hasKey; } set { hasKey = value; } }
    private bool isDoorUnlockedButNotOpened = false;

    [SerializeField] private bool canOpen = true;
    public bool CanOpen { get { return canOpen; } set { canOpen = value; } }


    private void Start()
    {
        animator = GetComponent<Animator>();
        uiController = GetComponent<UI_Data>();
        audioManager = FindFirstObjectByType<AudioManager>();

        textLockedDoor = "The door is locked. I need a key to unlock it";
        textUnlockedDoor = "The door is unlocked.";

        if (uiController == null)
        {
            Debug.LogError("Ui_Data is null");
        }

        if (audioManager == null)
        {
            Debug.LogError("AudioManager is null");
            return;
        }
    }

    public void Interact()
    {
        
        CheckDoorStatus();
    }

    private void CheckDoorStatus()
    {
        switch (doorStatus)
        {
            case DoorState.Locked:
                HandleLockedDoor();
                break;
            case DoorState.Unlocked:
                HandleOpenDoor();
                break;
        }
    }

    private void HandleLockedDoor()
    {
        // Controllo: Il giocatore non ha alcuna chiave
        if (!hasKey)
        {
            PlaySound(doorAudios[2]); // Suono porta bloccata
            uiController.ActionString = textLockedDoor; // Messaggio "La porta è bloccata"
            return;
        }

        // Controllo: Il giocatore ha una chiave, ma non è quella corretta
        if (hasKey && DoorTypeKey != doorTypeKey)
        {
            PlaySound(doorAudios[2]); // Suono porta bloccata
            uiController.ActionString = "This key doesn't fit."; // Messaggio di errore chiave
            return;
        }

        // Controllo: Il giocatore ha la chiave corretta
        if (hasKey && DoorTypeKey == doorTypeKey && DoorStatus == DoorState.Locked)
        {
            PlaySound(doorAudios[3]); // Suono di sblocco
            DoorStatus = DoorState.Unlocked; // Cambia stato della porta
            isDoorUnlockedButNotOpened = true; // La porta è sbloccata ma non ancora aperta
            uiController.ActionString = textUnlockedDoor; // Messaggio "La porta è sbloccata"
        }
    }

    private void HandleOpenDoor()
    {
        if (isDoorUnlockedButNotOpened && hasKey && canOpen)
        {          
            // Se la porta è sbloccata ma non aperta, richiede ulteriore interazione
            uiController.ActionString = textUnlockedDoor; // "La porta è sbloccata"
            isDoorUnlockedButNotOpened = false; // Reset dello stato, la porta ora può essere aperta
            OpenDoor();
            return; // Aspetta l'ulteriore interazione
        }

        // Porta già aperta
        if (isOpen && !isDoorMoving)
        {
            CloseDoor();
        }
        else if (!isOpen && !isDoorMoving && canOpen)
        {
            OpenDoor();
        }
    }

    public void OpenDoor()
    {
        isOpen = true;
        uiController.ShouldTrigger = false;
        uiController.InteractText = "Close the door";

        switch (doorType)
        {
            case DoorType.Classic:
                if (TryGetComponent<Animator>(out Animator animator))
                    animator.SetTrigger("Open");                  
                break;
            case DoorType.SlidingDoor:
                PlaySound(slidingDoorAudios[0]);
                MoveSlidingDoor(moveDoorX,moveDoorZ, 1.8f);              
                break;
        }
        
    }

    public void CloseDoor()
    {
        isOpen = false;
        uiController.InteractText = "Open the door";

        switch (doorType)
        {
            case DoorType.Classic:              
                if(TryGetComponent<Animator>(out Animator animator))
                animator.SetTrigger("Close");
                break;
            case DoorType.SlidingDoor:
                PlaySound(slidingDoorAudios[1]);
                MoveSlidingDoor(-moveDoorX,-moveDoorZ,1.8f);
                break;
        }
       
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioManager != null && clip != null)
        {
            audioManager.PlaySfxEffect(clip, volumeAudio);
        }
    }

    private void MoveSlidingDoor(float moveX, float moveZ, float duration)
    {
        if(!isDoorMoving)
        {
            isDoorMoving = true;
            StartCoroutine(SlideDoor(moveX,moveZ,duration));
        }
    }

    private IEnumerator SlideDoor(float moveX, float moveZ, float duration)
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + new Vector3(-moveX, 0, -moveZ);
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(startPos, endPos, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = endPos;
        isDoorMoving = false;
        // Ensure final position is exact
    }

    public void OnDoorOpened()
    {
        PlaySound(doorAudios[0]); // Suona l'audio di apertura
    }


    public void OnDoorClosed()
    {

        PlaySound(doorAudios[1]); // Suona l'audio di chiusura
    }

    public void StartDoorMoving()
    {
        isDoorMoving = true;
    }

    public void StopDoorMoving()
    {
        isDoorMoving = false;
    }

}
