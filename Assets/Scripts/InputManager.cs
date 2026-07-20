using UnityEngine;

// High-level interface hides implementation details, making it easy to swap
// or combine input systems/devices without touching game logic.
// Movement is now 2D (top-down): x = left/right, y = forward/back.
public interface IGameInput
{
  //System actions
  bool IsPausePressed();

  //Player controls
  Vector2 GetMovementVector();
}

// --- Keyboard / WASD or Arrow keys -----------------------------------------
public class GameInputKeyboard : IGameInput
{
  public bool IsPausePressed()
  {
    return Input.GetKeyDown(KeyCode.Escape);
  }

  public Vector2 GetMovementVector()
  {
    // GetAxisRaw already supports both WASD and Arrow keys out of the box
    // (see Project Settings > Input Manager, default "Horizontal"/"Vertical").
    float x = Input.GetAxisRaw("Horizontal");
    float y = Input.GetAxisRaw("Vertical");
    return new Vector2(x, y);
  }
}

// --- On-screen virtual joystick (mobile) ------------------------------------
public class GameInputVirtualJoystick : IGameInput
{
  readonly VirtualJoystick joystick;

  public GameInputVirtualJoystick(VirtualJoystick joystick)
  {
    this.joystick = joystick;
  }

  public bool IsPausePressed()
  {
    return false; // pause is handled by a dedicated UI button on mobile
  }

  public Vector2 GetMovementVector()
  {
    return joystick != null ? joystick.GetDirection() : Vector2.zero;
  }
}

// --- Gyroscope / device tilt (mobile) ---------------------------------------
public class GameInputGyroscope : IGameInput
{
  public float Sensitivity = 2.5f;
  public float DeadZone = 0.05f;

  readonly bool supported;

  public GameInputGyroscope()
  {
    supported = SystemInfo.supportsGyroscope;
    if(supported)
      Input.gyro.enabled = true;
  }

  public bool IsPausePressed()
  {
    return false;
  }

  public Vector2 GetMovementVector()
  {
    if(!supported)
      return Vector2.zero;

    // Input.acceleration reflects the device's tilt relative to gravity and is
    // the standard, stable way to turn "tilting the phone" into a movement
    // vector (it is fused from the same sensors the gyroscope uses).
    Vector3 tilt = Input.acceleration;
    Vector2 dir = new Vector2(tilt.x, tilt.y) * Sensitivity;

    if(dir.magnitude < DeadZone)
      return Vector2.zero;

    return Vector2.ClampMagnitude(dir, 1.0f);
  }
}

// --- Adaptive composite: merges all available input methods ----------------
// Priority: joystick (if actively touched) > gyroscope tilt > keyboard.
// This lets the same build work in the Editor (keyboard) and on a phone
// (joystick and/or gyroscope) without any manual switching.
public class GameInputComposite : IGameInput
{
  readonly GameInputKeyboard keyboard = new GameInputKeyboard();
  readonly GameInputVirtualJoystick joystick;
  readonly GameInputGyroscope gyroscope = new GameInputGyroscope();

  public GameInputComposite(VirtualJoystick joystickUI)
  {
    joystick = new GameInputVirtualJoystick(joystickUI);
  }

  public bool IsPausePressed()
  {
    return keyboard.IsPausePressed();
  }

  public Vector2 GetMovementVector()
  {
    Vector2 fromJoystick = joystick.GetMovementVector();
    if(fromJoystick.sqrMagnitude > 0.01f)
      return fromJoystick;

    Vector2 fromGyro = gyroscope.GetMovementVector();
    if(fromGyro.sqrMagnitude > 0.01f)
      return fromGyro;

    return keyboard.GetMovementVector();
  }
}
