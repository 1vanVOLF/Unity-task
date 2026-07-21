using UnityEngine;

public class CameraFollowTopDown : MonoBehaviour
{
  public Transform Target;
  public Vector3 Offset = new Vector3(0f, 12f, -0.001f);
  public float SmoothTime = 0.15f;

  Vector3 velocity;

  void LateUpdate()
  {
    if(Target == null)
      return;

    Vector3 targetPos = Target.position + Offset;
    transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, SmoothTime);
  }
}
