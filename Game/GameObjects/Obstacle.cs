using OpenTK;
using OpenTK.Mathematics;
using System;

namespace SpaceShooter.GameObjects
{
    public class Obstacle
    {
        public Vector2 Position { get; set; }
        public float Speed { get; set; }
        public float Size { get; set; }
        public float Angle { get; set; }
        public float RotationSpeed { get; set; }
        public bool Active { get; set; }

        private static Random random = new Random();

        public Obstacle(float x, float y, float speed, float size)
        {
            Position = new Vector2(x, y);
            Speed = speed;
            Size = size;
            Angle = 0.0f;
            RotationSpeed = -30.0f + (float)random.NextDouble() * 60.0f;
            Active = true;
        }

        public void Update(float deltaTime)
        {
            if (Active)
            {
                Position = new Vector2(Position.X, Position.Y - Speed);
                Angle += RotationSpeed * deltaTime;
            }
        }

        public Matrix4 GetModelMatrix()
        {
            Matrix4 model = Matrix4.Identity;
            model *= Matrix4.CreateTranslation(new Vector3(Position.X, Position.Y, 0.0f));
            model *= Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(Angle));
            model *= Matrix4.CreateScale(Size, Size, 1.0f);
            return model;
        }
    }
}