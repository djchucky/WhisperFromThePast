using FPS.Audio;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.Video;

public class TvController : MonoBehaviour, I_Observer, I_Interact
{
    [SerializeField] TriggerBox triggerBox;
    [SerializeField] float timeToControl = 2f;
    [SerializeField] GameObject triggerBoxObject;

    [Header("Audio")]
    [SerializeField] AudioClip thunderSFX;

    [Space(10)]
    [Header("Ghost Prefab")]
    [SerializeField] GameObject monsterGirl;
    [SerializeField] Transform spawnPos;
    private GameObject spawnedMonsterGirl;

    [Space(10)]
    [Header("Candles")]
    [SerializeField] GameObject[] candles;

    [SerializeField] Door mainDoor;


    private MeshRenderer mesh;
    private VideoPlayer videoPlayer;
    private GameObject lightTV;
    private AudioSource audioSource;
    private AudioManager audioManager;
    private GameObject player;
     

    private bool hasTriggered;
    private bool isOn = false;

    private void OnEnable()
    {
        triggerBox.RegisterObserver(this);
    }

    private void OnDisable()
    {
        triggerBox.UnregisterObserver(this);
    }


    private void Start()
    {
        Initialize();
    }

    public void Interact()
    {
        if (hasTriggered)
        {
            SwitchTV();
        }
    }

    private void Initialize()
    {
        mesh = transform.GetChild(1).GetComponent<MeshRenderer>();
        videoPlayer = GetComponentInChildren<VideoPlayer>();
        lightTV = transform.GetChild(1).transform.GetChild(0).gameObject;
        audioSource = GetComponentInChildren<AudioSource>();
        audioManager = FindAnyObjectByType<AudioManager>();
        player = GameObject.Find("Player");
        triggerBoxObject.SetActive(false);

        if (mesh == null || videoPlayer == null)
        {
            Debug.LogError("Components in tv are null");
        }

        if (player == null)
        {
            Debug.LogError("player is null");
        }

        mesh.enabled = false;
        lightTV.SetActive(false);

        SwitchCandles(false);
    }

    public void OnNotified()
    {
        StartCoroutine(TurnOnTV());
    }

    IEnumerator TurnOnTV()
    {
        yield return new WaitForSeconds(timeToControl);
        hasTriggered = true;
        isOn = true;
        SwitchTV();
        yield return new WaitForSeconds(2.5f);
        SwitchTV();
        yield return new WaitForSeconds(1f);
        SwitchTV();
        yield return new WaitForSeconds(3f);
        SwitchTV();
        yield return new WaitForSeconds(1f);
        SwitchTV();
        yield return new WaitForSeconds(1.5f);
        SwitchTV();
        yield return new WaitForSeconds(3f);
        SwitchTV();
        yield return new WaitForSeconds(0.5f);
        SwitchTV();
        yield return new WaitForSeconds(1f);
        SwitchTV();
        yield return new WaitForSeconds(1.5f);
        SwitchTV();
        yield return new WaitForSeconds(4f);
        SwitchTV();
        yield return new WaitForSeconds(1.5f);
        SwitchTV();
        audioManager.PlaySfxEffect(thunderSFX, 1f);
        SpawnMonster();
        yield return new WaitForSeconds(3f);
        DestroyImmediate(spawnedMonsterGirl);
        SwitchCandles(true);
        LockDoor();
        triggerBoxObject.gameObject.SetActive(true);

    }

    private void SwitchTV()
    {
        isOn = !isOn;
        mesh.enabled = isOn;
        lightTV.SetActive(isOn); ;

        if (isOn)
        {
            videoPlayer.Play();
            audioSource.Play();
        }
        else
        {
            videoPlayer.Pause();
            audioSource.Pause();
        }

    }

    private void SpawnMonster()
    {
        spawnedMonsterGirl = Instantiate(monsterGirl, spawnPos.transform.position, spawnPos.rotation);

    }

    private void SwitchCandles(bool state)
    {
        foreach (GameObject candle in candles)
        {
            candle.SetActive(state);
        }
    }

    private void LockDoor()
    {
        mainDoor.CloseDoor();
        mainDoor.DoorStatus = DoorState.Locked;
        mainDoor.DoorTypeKey = KeyType.Basement;
        mainDoor.CanOpen = false;
    }
}
