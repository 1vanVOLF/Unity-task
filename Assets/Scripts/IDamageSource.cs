// Implemented by any object that damages the player while in contact with it
// (lava pits, red damage walls, future hazards, etc.)
public interface IDamageSource
{
  float DamagePerSecond { get; }
}
