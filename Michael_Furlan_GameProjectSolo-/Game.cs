using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace 2DMohawkGame
{
    public partial class Form1 : Form
    {
        // Player
        private Rectangle player;
        private float velY = 0;
        private const int playerSize = 20;
        private const float gravity = 0.6f;
        private const float jumpForce = -11f;
        private const int moveSpeed = 4;

        // Input
        private bool moveLeft = false;
        private bool moveRight = false;
        private bool onGround = false;

        // Platforms (3 platforms)
        private List<Rectangle> platforms = new List<Rectangle>();

        // Game state
        private bool won = false;
        private Timer gameTimer;

        public Form1()
        {
            InitializeComponent();

            // Form setup
            this.Text = "Simple Jump Game";
            this.ClientSize = new Size(400, 400);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.BackColor = Color.Black;

            // Create 3 platforms (start on left, then two more to the right)
            platforms.Add(new Rectangle(20, 340, 90, 20));   // starting platform
            platforms.Add(new Rectangle(150, 260, 90, 20));  // middle
            platforms.Add(new Rectangle(280, 180, 90, 20));  // near the right

            // Start player on the first platform
            ResetPlayer();

            // Game loop (~60 FPS)
            gameTimer = new Timer();
            gameTimer.Interval = 16;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();

            // Input
            this.KeyDown += OnKeyDown;
            this.KeyUp += OnKeyUp;
            this.Paint += OnPaint;
        }

        private void ResetPlayer()
        {
            player = new Rectangle(50, 320, playerSize, playerSize);
            velY = 0;
            onGround = false;
            won = false;
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (won) return;

            if (e.KeyCode == Keys.A) moveLeft = true;
            if (e.KeyCode == Keys.D) moveRight = true;

            // Jump only when on ground
            if (e.KeyCode == Keys.Space && onGround)
            {
                velY = jumpForce;
                onGround = false;
            }
        }

        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A) moveLeft = false;
            if (e.KeyCode == Keys.D) moveRight = false;
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (won) return;

            // Horizontal movement
            if (moveLeft) player.X -= moveSpeed;
            if (moveRight) player.X += moveSpeed;

            // Keep player inside left/right bounds a little
            if (player.X < 0) player.X = 0;
            if (player.X > 380) player.X = 380;

            // Apply gravity
            velY += gravity;
            player.Y += (int)velY;

            // Check platform collisions
            onGround = false;
            foreach (var plat in platforms)
            {
                // Only land on top of platform
                if (player.IntersectsWith(plat) && velY >= 0 &&
                    player.Bottom - (int)velY <= plat.Top + 5)
                {
                    player.Y = plat.Top - playerSize;
                    velY = 0;
                    onGround = true;
                    break;
                }
            }

            // Fell off the bottom → reset
            if (player.Y > 400)
            {
                ResetPlayer();
            }

            // Reached the right side → win
            if (player.X >= 370)
            {
                won = true;
            }

            this.Invalidate(); // force redraw
        }

        private void OnPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Draw platforms
            using (SolidBrush platBrush = new SolidBrush(Color.Gray))
            {
                foreach (var plat in platforms)
                {
                    g.FillRectangle(platBrush, plat);
                }
            }

            // Draw player (blue square)
            using (SolidBrush playerBrush = new SolidBrush(Color.DodgerBlue))
            {
                g.FillRectangle(playerBrush, player);
            }

            // Win message
            if (won)
            {
                using (Font font = new Font("Arial", 24, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(Color.Lime))
                {
                    string msg = "YOU WIN!";
                    SizeF size = g.MeasureString(msg, font);
                    g.DrawString(msg, font, textBrush,
                        (400 - size.Width) / 2,
                        (400 - size.Height) / 2);
                }
            }
        }
    }
}