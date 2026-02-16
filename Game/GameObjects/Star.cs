using OpenTK;
using OpenTK.Mathematics;

namespace SpaceShooter.GameObjects
{
    public class Star
    {
        public Vector2 Position { get; set; }

        public Star(float x, float y)
        {
            Position = new Vector2(x, y);
        }
    }
}