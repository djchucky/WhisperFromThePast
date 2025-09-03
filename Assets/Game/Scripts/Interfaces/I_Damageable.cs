using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface I_Damageable
{
    float _Health { get; set; }

    void Damage(float damageAmount);
}
