using FPS.Audio;
using FPS.Movement;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NoteController : MonoBehaviour,I_Interact
{
    Mover playerMover;
    AudioManager audioManager;


    [SerializeField] NoteScriptableObject noteObject;

    bool isOpen = false;

    [Header("UI Canvas")]
    [SerializeField] GameObject noteCanvas;
    [SerializeField] TMP_Text noteTextAreaUi;

    void Start()
    {
        playerMover = GameObject.Find("Player").GetComponent<Mover>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    public void Interact()
    {
        if(!isOpen)
        {
            ShowLetter();
        }
        else
        {
            CloseLetter();
        }

    }

    private void ShowLetter()
    {
        audioManager.PlaySfxEffect(noteObject.openLetter,0.3f);
        DisablePlayer(true);
        noteTextAreaUi.text = noteObject.NoteText;
        noteCanvas.SetActive(true);
        isOpen = true;
    }

    private void CloseLetter()
    {
        audioManager.PlaySfxEffect(noteObject.closeLetter,0.3f);
        DisablePlayer(false);
        noteTextAreaUi.text = null;
        noteCanvas.SetActive(false);
        isOpen = false;

    }

    private void DisablePlayer(bool disable)
    {
        playerMover.CanMove = !disable;
    }
}
