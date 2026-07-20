using UnityEngine;
using UnityEngine.EventSystems;

// Put this on a UI Image ("JoystickBackground") that has a child UI Image
// ("JoystickHandle"). Both need "Raycast Target" enabled and the background
// needs a Canvas Group / Image large enough to comfortably catch a thumb.
[RequireComponent(typeof(RectTransform))]
public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
  public RectTransform Background;
  public RectTransform Handle;
  public float HandleRange = 100f;

  Vector2 inputVector = Vector2.zero;

  public void OnPointerDown(PointerEventData eventData)
  {
    OnDrag(eventData);
  }

  public void OnDrag(PointerEventData eventData)
  {
    Vector2 localPoint;
    if(RectTransformUtility.ScreenPointToLocalPointInRectangle(
         Background, eventData.position, eventData.pressEventCamera, out localPoint))
    {
      localPoint = Vector2.ClampMagnitude(localPoint, HandleRange);
      Handle.anchoredPosition = localPoint;
      inputVector = localPoint / HandleRange;
    }
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    inputVector = Vector2.zero;
    Handle.anchoredPosition = Vector2.zero;
  }

  // x = left/right, y = forward/back, both in range [-1, 1]
  public Vector2 GetDirection()
  {
    return inputVector;
  }
}
