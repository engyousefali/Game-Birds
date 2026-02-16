using OpenTK.Graphics.OpenGL4;
using System;

namespace SpaceShooter.BufferObjects
{
    public class EBO : IDisposable
    {
        public int ID { get; private set; }

        public EBO(uint[] indices)
        {
            ID = GL.GenBuffer();
            Bind();
            GL.BufferData(BufferTarget.ElementArrayBuffer,
                         indices.Length * sizeof(uint),
                         indices,
                         BufferUsageHint.StaticDraw);
        }

        public void Bind()
        {
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ID);
        }

        public void Unbind()
        {
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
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