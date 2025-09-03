using UnityEngine;

public class PlayerHealth : MonoBehaviour , I_Damageable
{
    private GameManager gameManager;
    public float _Health { get; set; }

    [SerializeField] float health = 100f;
    public float Health { get { return health; } }

    public delegate void PlayerHealthDelegate();

    public static event PlayerHealthDelegate OnHealthHalf;

    private void Start()
    {
        _Health = health;
         gameManager = FindFirstObjectByType<GameManager>();
    }

    public void Damage(float damage)
    {       
        health -= damage;
        if (OnHealthHalf != null)
        {
            OnHealthHalf();

        }

        Debug.Log($" Health of {this.gameObject.name} is: {health}");

        if (health <= 0 && gameManager.IsAlive())
        {           
            if(gameManager != null)
            {
                gameManager.GameOverJumpscare();
                gameManager.SetIsAlive(false );
                gameManager.SetGameOver(true);
            }
        }

    }
}
