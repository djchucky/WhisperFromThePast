using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FPS.Audio
{
    public class AudioManager : MonoBehaviour
    {
        [Header("----Audio Source----")]
        [SerializeField] AudioSource musicSource;
        [Space (10)]
        [SerializeField] public AudioSource sfxSource;
        [Space(10)]
        [SerializeField] AudioSource footStep;


        public void PlaySfxEffect(AudioClip clip , float volume)
        {
            sfxSource.volume = volume;
            sfxSource.PlayOneShot(clip);           
        }

        public void PlayFootstep(bool isWalking)
        {
            if(isWalking)
            {
                footStep.enabled = true;
            }
            else
            {
                footStep.enabled = false;
            }
        }


    }
}
