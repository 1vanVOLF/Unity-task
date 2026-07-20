using UnityEngine;

public class Lava : MonoBehaviour, IDamageSource
{
  public float DamagePerSecond = 5f;

  float IDamageSource.DamagePerSecond => DamagePerSecond;
}
