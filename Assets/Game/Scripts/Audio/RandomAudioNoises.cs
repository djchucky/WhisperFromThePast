using FPS.Audio;
using System.Collections;
using UnityEngine;

public class RandomAudioNoises : MonoBehaviour
{
    AudioManager audioManager;
    GameManager gameManager;
    
    [SerializeField] AudioSource[] noisesAudioSource;

    [Range(5,20)]
    [SerializeField] int minSec = 5;
    [Range(5, 20)]
    [SerializeField] int maxSec = 10;

    private void Start()
    {
        audioManager = GetComponentInParent<AudioManager>();
        noisesAudioSource = GetComponentsInChildren<AudioSource>();
        gameManager = FindAnyObjectByType<GameManager>();

        StartCoroutine(TriggerNoise());
    }



    IEnumerator TriggerNoise()
    {
        while (gameManager.IsAlive())
        {
            int randomNumber = Random.Range(0, noisesAudioSource.Length);
            int randomSeconds = Random.Range(minSec, maxSec);

            yield return new WaitForSeconds(randomSeconds);

            TriggerRandomNoise(randomNumber);

        }
    }

    private void TriggerRandomNoise(int NoiseNumber)
    {
        noisesAudioSource[NoiseNumber].Play();
    }

}
