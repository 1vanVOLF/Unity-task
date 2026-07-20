using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SpeedBoostOrb : Pickup
{
    public float Duration = 4f;

    protected override void Apply(PlayerController player)
    {
        player.ApplySpeedBoost(Duration);
    }
}