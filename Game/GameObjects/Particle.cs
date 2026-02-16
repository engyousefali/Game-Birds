using OpenTK;
using OpenTK.Mathematics;

namespace SpaceShooter.GameObjects
{
    public enum ParticleType
    {
        Trail,      // Blue
        Explosion   // Orange
    }

    public class Particle
    {
        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; set; }
        public float Life { get; set; }
        public ParticleType Type { get; set; }

        public Particle(Vector2 position, Vector2 velocity, ParticleType type)
        {
            Position = position;
            Velocity = velocity;
            Life = 1.0f;
            Type = type;
        }

        public void Update(float deltaTime)
        {
            Position += Velocity * deltaTime * 60.0f;
            Life -= deltaTime;
        }

        public Vector3 GetColor()
        {
            if (Type == ParticleType.Trail)
                return new Vector3(0.2f * Life, 0.6f * Life, 1.0f * Life);
            else
                return new Vector3(1.0f * Life, 0.5f * Life, 0.0f);
        }
    }
}