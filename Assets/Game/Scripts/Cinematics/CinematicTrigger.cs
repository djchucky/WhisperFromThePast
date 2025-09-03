using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class CinematicTrigger : MonoBehaviour
{
    bool hasTriggered = false;

    public void PlayCinematic()
    {
        if (!hasTriggered)
        {
            GetComponent<PlayableDirector>().Play();
            hasTriggered = true;
        }
    }
}
