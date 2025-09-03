using FPS.Audio;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum KeyType
{
    OldKey,
    BedroomKey,
    FirstFloorKey,
    SecondFloorKey,
    Basement,
    Broken
}

public class KeyManagement : MonoBehaviour, I_Interact
{
    Door[] doorTypes;
    AudioManager audioManager;

    [SerializeField] KeyType typeKey;
    [SerializeField] string keyName;
    [SerializeField] AudioClip pickupClip;



    private void Start()
    {
        audioManager = FindAnyObjectByType<AudioManager>();
        doorTypes = GameObject.FindObjectsByType<Door>(FindObjectsSortMode.None);
    }

    public void Interact()
    {
        audioManager.PlaySfxEffect(pickupClip, 0.3f);
        foreach (Door door in doorTypes)
        {
            if(!door.HasKey && door.DoorTypeKey == typeKey)
            {
                door.HasKey = true;
            }
        }
        Destroy(this.gameObject);
    }

}
