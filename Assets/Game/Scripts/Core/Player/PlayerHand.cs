using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHand : MonoBehaviour
{
    
    private bool isHandFull;
    [SerializeField] bool hasBookInHand = false;


    private void Update()
    {
       isHandFull = HasItemInHand();
       hasBookInHand = HasBookInHand(); 
    }

    public bool HasItemInHand()
    {
        return transform.childCount > 0;
    }

    public bool HasBookInHand()
    {
        return transform.childCount > 0 && GetComponentInChildren<Book>() != null;
    }
}
