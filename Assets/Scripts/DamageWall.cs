using UnityEngine;

// Attach to the red walls. The player takes damage every second of contact,
// same rule as Lava, just under a clearer name for solid obstacles.
public class DamageWall : MonoBehaviour, IDamageSource
{
  public float DamagePerSecond = 10f;

  float IDamageSource.DamagePerSecond => DamagePerSecond;
}
