using FPS.Audio;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using TMPro;
using UnityEngine;

public class TriggerBox : MonoBehaviour
{
    QuestGiver questGiver;
    AudioManager audioManager;


    [SerializeField] Quest quest;
    [SerializeField] AudioClip audioClip; // Audio generale
    [SerializeField] AudioClip jumpScareAudioClip; // Audio per il jumpscare
    [SerializeField] float audioVolume = 0.8f;
    [SerializeField] float triggerSoundWaitTime = 0.2f;
    [SerializeField] float triggerJumpScareTime = 0.3f;
    

    [Header("Dialogue Text")]
    [Space(10)]


    bool hasTriggered = false;

    private List<I_Observer> observers = new List<I_Observer>();

    private void Start()
    {
        questGiver = FindAnyObjectByType<QuestGiver>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    public void RegisterObserver(I_Observer observer)
    {
        observers.Add(observer);
    }

    public void UnregisterObserver(I_Observer observer)
    {
        observers.Remove(observer);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;

            if(TryGetComponent<VoiceSequenceManager>(out var voiceSequenceManager))
            {
                voiceSequenceManager.StartCoroutine(voiceSequenceManager.TriggerSequence());
            }
            

            if (quest != null)
            {
                questGiver.QuestCompleted();
                questGiver._quest = quest;
                questGiver.UpdateQuest(quest);
            }

            if (audioClip != null || quest == null)
            {
                StartCoroutine(TriggerSound(triggerSoundWaitTime));
            }

            StartCoroutine(TriggerJumpscare(triggerJumpScareTime));
        }
    }

    IEnumerator TriggerSound(float time)
    {
        yield return new WaitForSeconds(time);

        if (quest == null && transform.GetChild(0).TryGetComponent<AudioSource>(out AudioSource audioSource))
        {
            audioSource.Play();
            
            
        }
        else
        {
            audioManager.PlaySfxEffect(audioClip, audioVolume);

        }
    }

    IEnumerator TriggerJumpscare(float time)
    {
        yield return new WaitForSeconds(time);

        // Avvia l'audio del jumpscare
        if (jumpScareAudioClip != null)
        {
            audioManager.PlaySfxEffect(jumpScareAudioClip, audioVolume);
        }

        // Notifica gli observer che il jumpscare è avvenuto
        NotifyObservers();
    }

    private void NotifyObservers()
    {
        for (int i = observers.Count - 1; i >= 0; i--) // Loop backwards
        {
            observers[i].OnNotified();
        }
    }

    private void OnDestroy()
    {
        foreach (I_Observer observer in observers)
        {
            UnregisterObserver(observer);
        }
    }
}
