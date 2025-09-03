using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_Data : MonoBehaviour
{
    [SerializeField][TextArea] private string actionString;
    public string ActionString { get { return actionString; } set { actionString = value; } }

    [SerializeField] private string interactText;
    public string InteractText { get { return interactText; } set { interactText = value; } }

    private bool shouldTrigger = true;
    public bool ShouldTrigger { get {  return shouldTrigger; } set {  shouldTrigger = value; } }

}
