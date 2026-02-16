using OpenTK;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System;
using System.IO;

public class Shader : IDisposable
{
    public int ProgramID { get; private set; }
    private bool disposed = false;

    public Shader(string vertexPath, string fragmentPath)
    {
        // Read shader source code
        string vertexSource;
        string fragmentSource;

        try
        {
            vertexSource = File.ReadAllText(vertexPath);
            fragmentSource = File.ReadAllText(fragmentPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERROR: Failed to read shader files: {ex.Message}");
            throw;
        }

        // Create and compile vertex shader
        int vertexShader = GL.CreateShader(ShaderType.VertexShader);
        GL.ShaderSource(vertexShader, vertexSource);
        GL.CompileShader(vertexShader);
        CheckCompileErrors(vertexShader, "VERTEX");

        // Create and compile fragment shader
        int fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(fragmentShader, fragmentSource);
        GL.CompileShader(fragmentShader);
        CheckCompileErrors(fragmentShader, "FRAGMENT");

        // Create shader program and link
        ProgramID = GL.CreateProgram();
        GL.AttachShader(ProgramID, vertexShader);
        GL.AttachShader(ProgramID, fragmentShader);
        GL.LinkProgram(ProgramID);
        CheckCompileErrors(ProgramID, "PROGRAM");

        // Delete individual shaders (no longer needed)
        GL.DeleteShader(vertexShader);
        GL.DeleteShader(fragmentShader);

        Console.WriteLine("Shaders compiled successfully!");
    }

    public void Use()
    {
        GL.UseProgram(ProgramID);
    }

    public void SetMatrix4(string name, Matrix4 matrix)
    {
        int location = GL.GetUniformLocation(ProgramID, name);
        GL.UniformMatrix4(location, false, ref matrix);
    }

    public void SetVector3(string name, Vector3 value)
    {
        int location = GL.GetUniformLocation(ProgramID, name);
        GL.Uniform3(location, value);
    }

    public void SetFloat(string name, float value)
    {
        int location = GL.GetUniformLocation(ProgramID, name);
        GL.Uniform1(location, value);
    }

    public void SetInt(string name, int value)
    {
        int location = GL.GetUniformLocation(ProgramID, name);
        GL.Uniform1(location, value);
    }

    private void CheckCompileErrors(int shader, string type)
    {
        if (type != "PROGRAM")
        {
            GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);
            if (success == 0)
            {
                GL.GetShaderInfoLog(shader, out string infoLog);
                Console.WriteLine($"ERROR: Shader compilation error ({type}):\n{infoLog}");
                throw new Exception($"Shader compilation failed: {type}");
            }
        }
        else
        {
            GL.GetProgram(shader, GetProgramParameterName.LinkStatus, out int success);
            if (success == 0)
            {
                GL.GetProgramInfoLog(shader, out string infoLog);
                Console.WriteLine($"ERROR: Shader linking error:\n{infoLog}");
                throw new Exception("Shader linking failed");
            }
        }
    }

    public void Delete()
    {
        Dispose();
    }

    public void Dispose()
    {
        if (!disposed)
        {
            GL.DeleteProgram(ProgramID);
            disposed = true;
        }
        GC.SuppressFinalize(this);
    }
}