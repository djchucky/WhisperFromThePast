using UnityEngine;
using UnityEngine.Rendering;

public class Health : MonoBehaviour, I_Damageable
{
    public float _Health { get; set; }
    [SerializeField] float health = 100f;
    [SerializeField] float glitchDuration = 0.6f;
    
    [SerializeField] Volume volume;
    

    private void Start()
    {
        _Health = health;
        volume = FindAnyObjectByType<Volume>();
    }


    public void Damage(float damageAmount)
    {
        health -= damageAmount;
        Debug.Log($" Health of {this.gameObject.name} is: {health}");
        TriggerGlitchEffect();

        if (health <= 0)
        {
            volume.weight = 1f;
            Destroy(this.gameObject, 0.1f);
        }

    }

    private void TriggerGlitchEffect()
    {
        if (volume != null)
        {
            volume.weight = 0.6f;
            Invoke("ResetVolume", glitchDuration);

        }

    }

    private void ResetVolume()
    {
        if( volume != null )
        {
            volume.weight = 1f;
        }
    }

}
