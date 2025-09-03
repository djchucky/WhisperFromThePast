using UnityEngine;

public class PlayerHealthUI : MonoBehaviour
{
    PlayerHealth playerHealth;

    [SerializeField] GameObject fullLife;
    [SerializeField] GameObject halfLife;

    private void Awake()
    {
        playerHealth = FindAnyObjectByType<PlayerHealth>();
    }

    private void OnEnable()
    {
        PlayerHealth.OnHealthHalf += ChangeHealth;
    }

    private void OnDisable()
    {
        PlayerHealth.OnHealthHalf -= ChangeHealth;
    }
    void Start()
    {
        halfLife.SetActive(false);
        fullLife.SetActive(true);
    }

    private void ChangeHealth()
    {
        if (playerHealth.Health <= 50)
        {
            halfLife.SetActive(true);
            fullLife.SetActive(false);
        }

        else if (playerHealth.Health  <= 0)
        {
            halfLife.SetActive(false);
        }
            
    }
}
