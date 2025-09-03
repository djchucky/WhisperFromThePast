using FPS.Audio;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class Cabinet : MonoBehaviour , I_Interact
{

    public enum CabinetType { Drawer , Cabinet_Door};


    [SerializeField] CabinetType type;
    private Animator animator;
    private string openTrigger = "Open";
    private string closeTrigger = "Close";
    private AudioManager audioManager;
    private bool isOpen = false;
    private bool isMoving = false;

    [Header("Audio Settings")]
    [SerializeField] AudioClip openClip;
    [SerializeField] AudioClip closeClip;


    void Start()
    {
        animator = GetComponent<Animator>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    public void Interact()
    {
        if (isOpen && !isMoving)
        {
            isOpen = false;
            animator.SetTrigger(closeTrigger);
        }

        else if (!isOpen && !isMoving)
        {
            isOpen = true;
            animator.SetTrigger(openTrigger);
        }
    }

    public void OpenSfxEffect()
    {
        audioManager.PlaySfxEffect(openClip, 1f);
    }

    public void StartMoving()
    {
        isMoving = true;
    }

    public void CloseSfxEffect()
    {
        audioManager.PlaySfxEffect(closeClip, 1f);
    }

    public void EndMoving()
    {
        isMoving = false;
    }
}
