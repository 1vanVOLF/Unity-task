using UnityEngine;

[RequireComponent(typeof(Collider))]
public abstract class Pickup : MonoBehaviour
{
  void Reset()
  {
    GetComponent<Collider>().isTrigger = true;
  }

  void OnTriggerEnter(Collider other)
  {
    var player = other.GetComponent<PlayerController>();
    if(player == null)
      return;

    Apply(player);
    gameObject.SetActive(false);
  }

  protected abstract void Apply(PlayerController player);
}