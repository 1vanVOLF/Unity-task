using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreOrb : Pickup
{
    public int Points = 10;

    protected override void Apply(PlayerController player)
    {
        player.AddScore(Points);
    }
}
