using UnityEngine;


public class DamageWall : MonoBehaviour, IDamageSource
{
  public float DamagePerSecond = 10f;

  float IDamageSource.DamagePerSecond => DamagePerSecond;
}
