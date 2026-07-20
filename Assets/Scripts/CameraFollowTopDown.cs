using UnityEngine;

// Put this on the Main Camera, tilted/rotated to look straight down (or at an
// angle) over the level. It just keeps the camera centered above the player.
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
