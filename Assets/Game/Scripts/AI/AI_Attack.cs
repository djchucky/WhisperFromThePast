using System.Collections;
using UnityEngine;

public class AI_Attack : MonoBehaviour
{
    private bool isAttacking = false;
    private PlayerHealth player;

    [SerializeField] float distanceToAttack = 3f;
    [SerializeField] float attackDamage = 5f;
    [SerializeField] float attackRate = 2f;

    private Coroutine attackCoroutine;

    private void Start()
    {
        player = FindFirstObjectByType<PlayerHealth>();
    }

    private void Update()
    {
        CheckDistance();
    }

    private void CheckDistance()
    {
        Vector3 playerPosition = player.GetComponent<Transform>().position;
        float distanceToPlayer = Vector3.Distance(transform.position, playerPosition);

        if (distanceToPlayer < distanceToAttack)
        {
            if (!isAttacking && player.Health > 0)
            {
                isAttacking = true;
                Debug.Log("AI is Attacking Player");
                attackCoroutine = StartCoroutine(StartAttack());
            }
        }
        else
        {
            if (isAttacking)
            {
                isAttacking = false;
                Debug.Log("AI Stopped Attacking Player");
                if (attackCoroutine != null)
                {
                    StopCoroutine(attackCoroutine);
                    attackCoroutine = null;
                }
            }
        }
    }

    IEnumerator StartAttack()
    {
        while (isAttacking)
        {
            yield return new WaitForSeconds(attackRate);
            player.Damage(attackDamage);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distanceToAttack);
    }
}
