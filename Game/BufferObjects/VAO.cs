using OpenTK.Graphics.OpenGL4;
using System;

namespace SpaceShooter.BufferObjects
{
    public class VAO : IDisposable
    {
        public int ID { get; private set; }

        public VAO()
        {
            ID = GL.GenVertexArray();
        }

        public void Bind()
        {
            GL.BindVertexArray(ID);
        }

        public void Unbind()
        {
            GL.BindVertexArray(0);
        }

        public void LinkAttrib(VBO vbo, int layout, int numComponents,
                              VertexAttribPointerType type, int stride, int offset)
        {
            vbo.Bind();
            GL.VertexAttribPointer(layout, numComponents, type, false,
                                  stride * sizeof(float), offset * sizeof(float));
            GL.EnableVertexAttribArray(layout);
            vbo.Unbind();
        }

        public void Delete()
        {
            GL.DeleteVertexArray(ID);
        }

        public void Dispose()
        {
            Delete();
        }
    }
}