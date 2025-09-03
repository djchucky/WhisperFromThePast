using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AI_Mover : MonoBehaviour
{
    private NavMeshAgent navMesh;
    private Animator anim;

    
    void Start()
    {
        navMesh = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
    }

    public void MoveTo(Vector3 pos)
    {
        navMesh.isStopped = false;
        navMesh.SetDestination(pos);
        UpdateAnimation(true);
    }

    public void StopMovement()
    {
        navMesh.isStopped = true;
        UpdateAnimation(false);
    }

    private void UpdateAnimation(bool isWalking)
    {
        anim.SetBool("isWalking", isWalking);

    }
}
