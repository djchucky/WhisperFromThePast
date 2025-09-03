using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class CinematicControl : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] GameObject interactCanvas;
 
    void Start()
    {
        GetComponent<PlayableDirector>().played += DisableMainCamera;
        GetComponent<PlayableDirector>().stopped += EnableMainCamera;
    }

    private void DisableMainCamera(PlayableDirector pd)
    {
        player.GetComponent<PlayerRaycast>().enabled = false;
        interactCanvas.SetActive(false);
        player.GetComponent<Mover>().enabled = false;

    }

    private void EnableMainCamera(PlayableDirector pd)
    {
        player.GetComponent<PlayerRaycast>().enabled = true;
        interactCanvas.SetActive(true);
        player.GetComponent<Mover>().enabled = true;
    }


}
