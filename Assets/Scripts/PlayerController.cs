using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
  public float MoveSpeed = 5f;
  public float Acceleration = 25f;   // how fast we reach MoveSpeed - keeps movement smooth
  public float SpeedBoostMultiplier = 1.8f;

  public float MaxHealth = 100f;
  public float Health = 100f;

  public int Score { get; private set; }

  Rigidbody rigidBody;
  Vector3 desiredVelocity;
  float speedBoostTimer;

  void Awake()
  {
    rigidBody = GetComponent<Rigidbody>();
    rigidBody.freezeRotation = true;
    Health = MaxHealth;
  }

  // Called every frame from Game.cs with a normalized 2D input vector:
  // x = left/right, y = forward/back.
  public void Move(Vector2 direction)
  {
    direction = Vector2.ClampMagnitude(direction, 1f);
    float speed = MoveSpeed * (speedBoostTimer > 0f ? SpeedBoostMultiplier : 1f);
    desiredVelocity = new Vector3(direction.x, 0f, direction.y) * speed;
  }

  void FixedUpdate()
  {
    if(speedBoostTimer > 0f)
      speedBoostTimer -= Time.fixedDeltaTime;

    Vector3 velocity = rigidBody.velocity;
    Vector3 targetVelocity = new Vector3(desiredVelocity.x, velocity.y, desiredVelocity.z);
    velocity = Vector3.MoveTowards(velocity, targetVelocity, Acceleration * Time.fixedDeltaTime);
    rigidBody.velocity = velocity;

    // Face the movement direction, purely cosmetic, feel free to remove.
    if(desiredVelocity.sqrMagnitude > 0.01f)
    {
      Quaternion targetRot = Quaternion.LookRotation(desiredVelocity.normalized, Vector3.up);
      transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, 720f * Time.fixedDeltaTime);
    }
  }

  void OnCollisionStay(Collision collisionInfo)
  {
    var damageSource = collisionInfo.gameObject.GetComponent<IDamageSource>();
    if(damageSource == null)
      return;

    //OnCollisionStay is called during the physics update, so use fixedDeltaTime
    Health = Mathf.Max(0f, Health - damageSource.DamagePerSecond * Time.fixedDeltaTime);
  }

  public void TakeDamage(float amount)
  {
    Health = Mathf.Max(0f, Health - amount);
  }

  public void Heal(float amount)
  {
    Health = Mathf.Min(MaxHealth, Health + amount);
  }

  public void AddScore(int amount)
  {
    Score += amount;
  }

  public void ApplySpeedBoost(float duration)
  {
    speedBoostTimer = duration;
  }
}
