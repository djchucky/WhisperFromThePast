using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AI_Spawner : MonoBehaviour, I_Observer
{
    [SerializeField] GameObject ghostGirl;
    private GameObject ghostGirlSpawned;
    [SerializeField] TriggerBox triggerBox;
    [SerializeField] Transform spawnPos;
    [SerializeField] Transform targetToReach;
    [SerializeField] GameObject player;

    [SerializeField] float distanceFromTarget = 5f;

    [Space(10)]
    [Header("Audio")]
    [SerializeField] AudioClip ghostGirlAudio;

    private bool canChase = false;


    private void OnEnable()
    {
        triggerBox.RegisterObserver(this);
    }

    private void OnDisable()
    {
        triggerBox.UnregisterObserver(this);
    }

    private void Update()
    {
        ReachTarget();
        ChasePlayer();
    }

    private void ChasePlayer()
    {
        if (canChase && ghostGirlSpawned != null)
        {
            // Calcola la direzione verso il giocatore, ignorando la componente Y
            Vector3 directionToPlayer = player.transform.position - ghostGirlSpawned.transform.position;
            directionToPlayer.y = 0;  // Imposta la direzione Y a zero per evitare inclinazioni

            Rotate(directionToPlayer);
            ghostGirlSpawned.GetComponent<AI_Mover>().MoveTo(player.transform.position);
        }
    }

    private void Rotate(Vector3 directionToPlayer)
    {
        // Se la direzione è diversa da zero (evita errori di direzione nulla)
        if (directionToPlayer.magnitude > 0.01f)  // Assicurati che non sia un vettore zero
        {
            // Crea la rotazione target in base alla direzione calcolata
            Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);

            // Applica direttamente la rotazione se il personaggio è distante
            float angleDifference = Quaternion.Angle(ghostGirlSpawned.transform.rotation, targetRotation);

            // Applica la rotazione solo se l'angolo è abbastanza significativo per evitare piccole oscillazioni
            if (angleDifference > 0.1f) // Aggiungi una piccola tolleranza
            {
                // Ruota gradualmente verso il target
                ghostGirlSpawned.transform.rotation = Quaternion.Slerp(
                    ghostGirlSpawned.transform.rotation,
                    targetRotation,
                    Time.deltaTime * 15f // Aumenta la velocità di rotazione se necessario
                );
            }
        }
    }

    private void ReachTarget()
    {
        if (ghostGirlSpawned != null)
        {
            float distance = Vector3.Distance(ghostGirlSpawned.transform.position, targetToReach.transform.position);
            if (distance < distanceFromTarget)
            {
                ghostGirlSpawned.GetComponent<AI_Mover>().StopMovement();               
                StartCoroutine(Chase());               
            }
        }
    }

    public void OnNotified()
    {
        TriggerMonster();
    }

    private void TriggerMonster()
    {
        StartCoroutine(SpawnMonster());
    }

    IEnumerator SpawnMonster()
    {
        ghostGirlSpawned = Instantiate(ghostGirl, spawnPos.position, spawnPos.rotation);
        yield return new WaitForSeconds(0.5f);
        GetGhostObject();
        yield return new WaitForSeconds(0.5f);
        ghostGirlSpawned.GetComponent<AI_Mover>().MoveTo(targetToReach.position);

    }

    IEnumerator Chase()
    {
        ghostGirlSpawned.GetComponent<Animator>().SetBool("isWalking",false);
        ghostGirlSpawned.GetComponent<Animator>().SetTrigger("backScary");
        yield return new WaitForSeconds(5f);
        canChase = true;
        
    }

    private void GetGhostObject()
    {
        ghostGirlSpawned.GetComponent<AudioSource>().clip = ghostGirlAudio;
        ghostGirlSpawned.GetComponent<AudioSource>().enabled = true;
        ghostGirlSpawned.GetComponent<AudioSource>().Play();
        ghostGirlSpawned.GetComponent<Animator>().enabled = false;
        ghostGirlSpawned.GetComponent<Animator>().enabled = true;
    }
}
