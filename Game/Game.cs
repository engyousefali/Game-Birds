using OpenTK;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using SpaceShooter.BufferObjects;
using SpaceShooter.GameObjects;
using System;
using System.Collections.Generic;
using OpenTK.Input;
using TKKeys = OpenTK.Windowing.GraphicsLibraryFramework.Keys;


namespace SpaceShooter
{
    public class Game : GameWindow
    {
        // Game state
        private Vector2 shipPosition;
        private float shipSpeed = 0.01f;
        private int lives = 3;
        private int score = 0;
        private int highScore = 0;
        private bool gameOver = false;

        // OpenGL objects - Spaceship
        private VAO shipVAO ;
        private VBO shipVBO;
        private EBO shipEBO;

        // OpenGL objects - Obstacles
        private VAO obstacleVAO;
        private VBO obstacleVBO;
        private EBO obstacleEBO;

        // OpenGL objects - Projectiles
        private VAO projectileVAO;
        private VBO projectileVBO;
        private EBO projectileEBO;

        // OpenGL objects - UI (lives)
        private VAO uiVAO;
        private VBO uiVBO;
        private EBO uiEBO;

        // OpenGL objects - Dynamic (particles, stars)
        private VAO pointsVAO;
        private VBO pointsVBO;

        // Shader
        private Shader shader;

        // Game objects
        private List<Obstacle> obstacles = new List<Obstacle>();
        private List<Projectile> projectiles = new List<Projectile>();
        private List<Particle> particles = new List<Particle>();
        private List<Star> stars = new List<Star>();

        // Timing
        private float deltaTime;

        // Spawning
        private float spawnTimer = 0.0f;
        private float spawnInterval = 1.5f;
        private float obstacleSpeed = 0.008f;

        // Shooting
        private float cooldownTimer = 0.0f;
        private const float cooldownTime = 0.2f;
        private const float projectileSpeed = 0.02f;

        // Collision radii
        private const float shipRadius = 0.08f;
        private const float obstacleRadius = 0.05f;
        private const float projectileRadius = 0.01f;

        private Random random = new Random();

        public Game(int width, int height, string title)
            : base(GameWindowSettings.Default,
                   new NativeWindowSettings()
                   {
                       ClientSize = new Vector2i(width, height),
                       Title = title,
                       StartVisible = true,
                       StartFocused = true,
                       API = ContextAPI.OpenGL,
                       Profile = ContextProfile.Core,
                       APIVersion = new Version(3, 3)
                   })
        {
            CenterWindow(new Vector2i(width, height));
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            Console.WriteLine("Loading game...");

            // OpenGL settings
            GL.ClearColor(0.031f, 0.027f, 0.071f, 1.0f);
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            // Load shaders
            shader = new Shader("Shaders/default.vert", "Shaders/default.frag");

            // Initialize game state
            shipPosition = new Vector2(0.0f, -0.6f);

            // Initialize stars
            for (int i = 0; i < 200; i++)
            {
                float x = -1.0f + (float)random.NextDouble() * 2.0f;
                float y = -1.0f + (float)random.NextDouble() * 2.0f;
                stars.Add(new Star(x, y));
            }

            // Setup OpenGL buffers
            SetupSpaceship();
            SetupObstacles();
            SetupProjectiles();
            SetupUI();
            SetupPoints();

            Console.WriteLine("Game loaded! Use A/D to move, SPACE to shoot, R to restart");
        }

        private void SetupSpaceship()
        {
            float[] vertices = {
                // Position (X, Y, Z)    // Color (R, G, B)
                // Main body
                0.0f, 0.08f, 0.0f,      0.3f, 0.8f, 1.0f,   // 0: Tip
                -0.04f, -0.02f, 0.0f,   0.2f, 0.6f, 0.9f,   // 1: Left upper
                0.04f, -0.02f, 0.0f,    0.2f, 0.6f, 0.9f,   // 2: Right upper
                -0.03f, -0.08f, 0.0f,   0.1f, 0.4f, 0.7f,   // 3: Left lower
                0.03f, -0.08f, 0.0f,    0.1f, 0.4f, 0.7f,   // 4: Right lower
                // Left wing
                -0.04f, -0.02f, 0.0f,   0.8f, 0.3f, 0.3f,   // 5
                -0.12f, -0.04f, 0.0f,   1.0f, 0.5f, 0.5f,   // 6
                -0.08f, -0.08f, 0.0f,   0.9f, 0.4f, 0.4f,   // 7
                // Right wing
                0.04f, -0.02f, 0.0f,    0.8f, 0.3f, 0.3f,   // 8
                0.12f, -0.04f, 0.0f,    1.0f, 0.5f, 0.5f,   // 9
                0.08f, -0.08f, 0.0f,    0.9f, 0.4f, 0.4f    // 10
            };

            uint[] indices = {
                0, 1, 2,    // Main body upper
                1, 2, 3,    // Middle
                2, 3, 4,    // Lower
                5, 6, 7,    // Left wing
                8, 9, 10    // Right wing
            };

            shipVAO = new VAO();
            shipVAO.Bind();

            shipVBO = new VBO(vertices);
            shipEBO = new EBO(indices);

            shipVAO.LinkAttrib(shipVBO, 0, 3, VertexAttribPointerType.Float, 6, 0);
            shipVAO.LinkAttrib(shipVBO, 1, 3, VertexAttribPointerType.Float, 6, 3);

            shipVAO.Unbind();
        }

        private void SetupObstacles()
        {
            float[] vertices = {
                0.0f, 0.05f, 0.0f,     0.9f, 0.2f, 0.2f,   // Top
                -0.04f, 0.0f, 0.0f,    0.8f, 0.3f, 0.1f,   // Left
                0.0f, -0.05f, 0.0f,    0.7f, 0.2f, 0.1f,   // Bottom
                0.04f, 0.0f, 0.0f,     0.9f, 0.3f, 0.2f    // Right
            };

            uint[] indices = {
                0, 1, 2,
                0, 2, 3
            };

            obstacleVAO = new VAO();
            obstacleVAO.Bind();

            obstacleVBO = new VBO(vertices);
            obstacleEBO = new EBO(indices);

            obstacleVAO.LinkAttrib(obstacleVBO, 0, 3, VertexAttribPointerType.Float, 6, 0);
            obstacleVAO.LinkAttrib(obstacleVBO, 1, 3, VertexAttribPointerType.Float, 6, 3);

            obstacleVAO.Unbind();
        }

        private void SetupProjectiles()
        {
            float[] vertices = {
                0.0f, 0.03f, 0.0f,      0.0f, 1.0f, 0.0f,   // Top
                -0.01f, 0.0f, 0.0f,     0.0f, 0.8f, 0.0f,   // Left
                0.01f, 0.0f, 0.0f,      0.0f, 0.8f, 0.0f    // Right
            };

            uint[] indices = { 0, 1, 2 };

            projectileVAO = new VAO();
            projectileVAO.Bind();

            projectileVBO = new VBO(vertices);
            projectileEBO = new EBO(indices);

            projectileVAO.LinkAttrib(projectileVBO, 0, 3, VertexAttribPointerType.Float, 6, 0);
            projectileVAO.LinkAttrib(projectileVBO, 1, 3, VertexAttribPointerType.Float, 6, 3);

            projectileVAO.Unbind();
        }

        private void SetupUI()
        {
            float[] vertices = {
                -0.025f, 0.025f, 0.0f,  1.0f, 0.2f, 0.2f,
                0.025f, 0.025f, 0.0f,   1.0f, 0.2f, 0.2f,
                0.025f, -0.025f, 0.0f,  1.0f, 0.2f, 0.2f,
                -0.025f, -0.025f, 0.0f, 1.0f, 0.2f, 0.2f
            };

            uint[] indices = {
                0, 1, 2,
                0, 2, 3
            };

            uiVAO = new VAO();
            uiVAO.Bind();

            uiVBO = new VBO(vertices);
            uiEBO = new EBO(indices);

            uiVAO.LinkAttrib(uiVBO, 0, 3, VertexAttribPointerType.Float, 6, 0);
            uiVAO.LinkAttrib(uiVBO, 1, 3, VertexAttribPointerType.Float, 6, 3);

            uiVAO.Unbind();
        }

        private void SetupPoints()
        {
            pointsVAO = new VAO();
            pointsVAO.Bind();

            pointsVBO = new VBO();

            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);
            GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 3 * sizeof(float));
            GL.EnableVertexAttribArray(1);

            pointsVAO.Unbind();
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);

            deltaTime = (float)args.Time;

            if (!gameOver)
            {
                HandleInput();
                UpdateGame();
            }
            else
            {
                if (KeyboardState.IsKeyDown(TKKeys.R))
                {
                    RestartGame();
                }
            }

            if (KeyboardState.IsKeyDown(TKKeys.Escape))
            {
                Close();
            }
        }

        private void HandleInput()
        {
            cooldownTimer -= deltaTime;

            // Movement
            if (KeyboardState.IsKeyDown(TKKeys.A))
                shipPosition.X -= shipSpeed;
            if (KeyboardState.IsKeyDown(TKKeys.D))
                shipPosition.X += shipSpeed;

            // Shooting
            if (KeyboardState.IsKeyDown(TKKeys.Space) && cooldownTimer <= 0)
            {
                projectiles.Add(new Projectile(shipPosition.X, shipPosition.Y + 0.1f));
                cooldownTimer = cooldownTime;
            }

            // Boundary checking
            float shipHalfWidth = 0.12f;
            if (shipPosition.X - shipHalfWidth < -1.0f)
                shipPosition.X = -1.0f + shipHalfWidth;
            if (shipPosition.X + shipHalfWidth > 1.0f)
                shipPosition.X = 1.0f - shipHalfWidth;
        }

        private void UpdateGame()
        {
            // Spawn obstacles
            spawnTimer += deltaTime;
            if (spawnTimer >= spawnInterval)
            {
                spawnTimer = 0.0f;
                float randomX = -0.8f + (float)random.NextDouble() * 1.6f;
                obstacles.Add(new Obstacle(randomX, 1.1f, obstacleSpeed, 1.0f));
            }

            // Update obstacles
            foreach (var obstacle in obstacles)
            {
                obstacle.Update(deltaTime);
                if (obstacle.Position.Y < -1.2f && obstacle.Active)
                {
                    score += 10;
                    obstacle.Active = false;
                }
            }

            // Update projectiles
            foreach (var proj in projectiles)
            {
                if (proj.Active)
                {
                    proj.Update(projectileSpeed);
                    if (proj.Position.Y > 1.2f)
                        proj.Active = false;
                }
            }

            // Update stars
            foreach (var star in stars)
            {
                star.Position = new Vector2(star.Position.X, star.Position.Y - 0.003f);
                if (star.Position.Y < -1.0f)
                    star.Position = new Vector2(star.Position.X, 1.0f);
            }

            // Update particles
            foreach (var particle in particles)
            {
                particle.Update(deltaTime);
            }

            // Trail particles
            if (random.Next(10) == 0)
            {
                Vector2 trailPos = new Vector2(
                    shipPosition.X + (-0.01f + (float)random.NextDouble() * 0.02f),
                    shipPosition.Y - 0.05f);
                Vector2 trailVel = new Vector2(0.0f, -0.01f);
                particles.Add(new Particle(trailPos, trailVel, ParticleType.Trail));
            }

            // Collisions
            CheckCollisions();

            // Remove inactive
            obstacles.RemoveAll(o => !o.Active);
            projectiles.RemoveAll(p => !p.Active);
            particles.RemoveAll(p => p.Life <= 0);
        }

        private void CheckCollisions()
        {
            // Ship vs Obstacles
            foreach (var obstacle in obstacles)
            {
                if (obstacle.Active &&
                    CircleCollision(shipPosition, shipRadius,
                                  obstacle.Position, obstacleRadius * obstacle.Size))
                {
                    lives--;
                    obstacle.Active = false;
                    CreateExplosion(obstacle.Position);
                    Console.WriteLine($"HIT! Lives: {lives} Score: {score}");

                    if (lives <= 0)
                    {
                        gameOver = true;
                        if (score > highScore)
                            highScore = score;
                        Console.WriteLine($"GAME OVER! Score: {score} High Score: {highScore}");
                    }
                }
            }

            // Projectiles vs Obstacles
            foreach (var proj in projectiles)
            {
                if (proj.Active)
                {
                    foreach (var obstacle in obstacles)
                    {
                        if (obstacle.Active &&
                            CircleCollision(proj.Position, projectileRadius,
                                          obstacle.Position, obstacleRadius * obstacle.Size))
                        {
                            proj.Active = false;
                            obstacle.Active = false;
                            score += 20;
                            CreateExplosion(obstacle.Position);
                        }
                    }
                }
            }
        }

        private bool CircleCollision(Vector2 pos1, float r1, Vector2 pos2, float r2)
        {
            float distance = Vector2.Distance(pos1, pos2);
            return distance < (r1 + r2);
        }

        private void CreateExplosion(Vector2 position)
        {
            for (int i = 0; i < 20; i++)
            {
                float angle = (float)random.NextDouble() * MathF.PI * 2.0f;
                float speed = 0.01f + (float)random.NextDouble() * 0.02f;
                Vector2 velocity = new Vector2(MathF.Cos(angle) * speed,
                                              MathF.Sin(angle) * speed);
                particles.Add(new Particle(position, velocity, ParticleType.Explosion));
            }
        }

        private void RestartGame()
        {
            gameOver = false;
            lives = 3;
            score = 0;
            shipPosition = new Vector2(0.0f, -0.6f);
            obstacles.Clear();
            projectiles.Clear();
            particles.Clear();
            spawnTimer = 0.0f;
            spawnInterval = 1.5f;
            obstacleSpeed = 0.008f;
            Console.WriteLine($"Game Restarted! High Score: {highScore}");
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);

            // Clear screen
            if (gameOver)
                GL.ClearColor(0.176f, 0.027f, 0.027f, 1.0f);
            else
                GL.ClearColor(0.031f, 0.027f, 0.071f, 1.0f);

            GL.Clear(ClearBufferMask.ColorBufferBit);

            shader.Use();

            RenderStarsAndParticles();
            RenderSpaceship();
            RenderObstacles();
            RenderProjectiles();
            RenderUI();

            SwapBuffers();
        }

        private void RenderStarsAndParticles()
        {
            List<float> vertexData = new List<float>();

            // Add stars
            foreach (var star in stars)
            {
                vertexData.AddRange(new float[] {
                    star.Position.X, star.Position.Y, 0.0f,
                    1.0f, 1.0f, 1.0f
                });
            }

            // Add particles
            foreach (var particle in particles)
            {
                Vector3 color = particle.GetColor();
                vertexData.AddRange(new float[] {
                    particle.Position.X, particle.Position.Y, 0.0f,
                    color.X, color.Y, color.Z
                });
            }

            if (vertexData.Count > 0)
            {
                pointsVBO.UpdateData(vertexData.ToArray());

                Matrix4 identity = Matrix4.Identity;
                shader.SetMatrix4("model", identity);

                pointsVAO.Bind();
                GL.PointSize(2.0f);
                GL.DrawArrays(PrimitiveType.Points, 0, stars.Count + particles.Count);
            }
        }

        private void RenderSpaceship()
        {
            Matrix4 model = Matrix4.CreateTranslation(new Vector3(shipPosition.X, shipPosition.Y, 0.0f));
            shader.SetMatrix4("model", model);

            shipVAO.Bind();
            GL.DrawElements(PrimitiveType.Triangles, 15, DrawElementsType.UnsignedInt, 0);
        }

        private void RenderObstacles()
        {
            obstacleVAO.Bind();
            foreach (var obstacle in obstacles)
            {
                if (obstacle.Active)
                {
                    shader.SetMatrix4("model", obstacle.GetModelMatrix());
                    GL.DrawElements(PrimitiveType.Triangles, 6, DrawElementsType.UnsignedInt, 0);
                }
            }
        }

        private void RenderProjectiles()
        {
            projectileVAO.Bind();
            foreach (var proj in projectiles)
            {
                if (proj.Active)
                {
                    shader.SetMatrix4("model", proj.GetModelMatrix());
                    GL.DrawElements(PrimitiveType.Triangles, 3, DrawElementsType.UnsignedInt, 0);
                }
            }
        }

        private void RenderUI()
        {
            uiVAO.Bind();
            for (int i = 0; i < lives; i++)
            {
                Matrix4 model = Matrix4.CreateTranslation(new Vector3(-0.9f + i * 0.06f, 0.9f, 0.0f));
                shader.SetMatrix4("model", model);
                GL.DrawElements(PrimitiveType.Triangles, 6, DrawElementsType.UnsignedInt, 0);
            }
        }

        protected override void OnUnload()
        {
            base.OnUnload();

            shipVAO.Delete();
            shipVBO.Delete();
            shipEBO.Delete();

            obstacleVAO.Delete();
            obstacleVBO.Delete();
            obstacleEBO.Delete();

            projectileVAO.Delete();
            projectileVBO.Delete();
            projectileEBO.Delete();

            uiVAO.Delete();
            uiVBO.Delete();
            uiEBO.Delete();

            pointsVAO.Delete();
            pointsVBO.Delete();

            shader.Delete();

            Console.WriteLine("Game cleaned up.");
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);
            GL.Viewport(0, 0, e.Width, e.Height);
        }
    }
}