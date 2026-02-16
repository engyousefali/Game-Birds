using OpenTK;
using OpenTK.Mathematics;

namespace SpaceShooter.GameObjects
{
    public class Projectile
    {
        public Vector2 Position { get; set; }
        public bool Active { get; set; }

        public Projectile(float x, float y)
        {
            Position = new Vector2(x, y);
            Active = true;
        }

        public void Update(float speed)
        {
            Position = new Vector2(Position.X, Position.Y + speed);
        }

        public Matrix4 GetModelMatrix()
        {
            return Matrix4.CreateTranslation(new Vector3(Position.X, Position.Y, 0.0f));
        }
    }
}