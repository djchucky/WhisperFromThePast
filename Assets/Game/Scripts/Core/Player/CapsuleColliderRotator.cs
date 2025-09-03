using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CapsuleColliderRotator : MonoBehaviour
{
    private CapsuleCollider capsuleCollider;
    private Animator animator;


    private void Start()
    {
        capsuleCollider = GetComponent<CapsuleCollider>();
        //animator = GetComponentInParent<Animator>();
    }

    public void RotateCapsuleY()
    {
        capsuleCollider.direction = 1;
        capsuleCollider.center = new Vector3(0, 0.55f, 0);
    }

    public void RotateCapsuleZ()
    {
        capsuleCollider.direction = 2;
        capsuleCollider.center = new Vector3(0, 0.22f, 0);
    }
}
