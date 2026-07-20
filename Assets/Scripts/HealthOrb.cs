using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthOrb : Pickup
{
    public float HealAmount = 25f;

    protected override void Apply(PlayerController player)
    {
        player.Heal(HealAmount);
    }
}
