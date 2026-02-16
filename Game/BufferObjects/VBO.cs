using OpenTK.Graphics.OpenGL4;
using System;

namespace SpaceShooter.BufferObjects
{
    public class VBO : IDisposable
    {
        public int ID { get; private set; }

        public VBO(float[] vertices)
        {
            ID = GL.GenBuffer();
            Bind();
            GL.BufferData(BufferTarget.ArrayBuffer,
                         vertices.Length * sizeof(float),
                         vertices,
                         BufferUsageHint.StaticDraw);
        }

        // For dynamic data (particles, stars)
        public VBO()
        {
            ID = GL.GenBuffer();
        }

        public void UpdateData(float[] vertices)
        {
            Bind();
            GL.BufferData(BufferTarget.ArrayBuffer,
                         vertices.Length * sizeof(float),
                         vertices,
                         BufferUsageHint.DynamicDraw);
        }

        public void Bind()
        {
            GL.BindBuffer(BufferTarget.ArrayBuffer, ID);
        }

        public void Unbind()
        {
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        }

        public void Delete()
        {
            GL.DeleteBuffer(ID);
        }

        public void Dispose()
        {
            Delete();
        }
    }
}