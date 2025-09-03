using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigTransform : MonoBehaviour
{
    Mover player;

    private void Start()
    {
        player = FindAnyObjectByType<Mover>();
    }


    void Update()
    {
        transform.position = player.GetComponent<Transform>().position;
        
    }
}
