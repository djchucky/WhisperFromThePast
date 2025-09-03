using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using FPS.Movement;
using Unity.VisualScripting;


[CreateAssetMenu(fileName = "Note", menuName = "ScriptableObjects/CreateLetterScriptable", order = 1)]

public class NoteScriptableObject : ScriptableObject
{
    [Space(10)]
    [SerializeField][TextArea] private string noteText;
    public string NoteText { get { return noteText; } }

    [Header("Audio")]
    [SerializeField] public AudioClip openLetter;
    [SerializeField] public AudioClip closeLetter;

 
}
