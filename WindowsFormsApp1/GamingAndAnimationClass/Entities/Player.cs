using System;
using System.Drawing;
using System.Windows.Forms;
using EZInput;
using Point = System.Drawing.Point;

namespace GamingAndAnimationClass.Entities
{
    /// <summary>
    /// Represents the player's spaceship, including its health bar and firing cooldown.
    /// </summary>
    public class Player : GameObject
    {
        public int Health { get; private set; }
        public int MaxHealth { get; private set; }
        public ProgressBar HealthBar { get; private set; }

        private int fireCooldownCounter;
        private readonly int fireCooldownTicks;

        public Player(Image image, Point location, Size size, int speed, int maxHealth, int fireCooldownTicks = 6)
            : base(image, location, size, speed)
        {
            MaxHealth = maxHealth;
            Health = maxHealth;
            this.fireCooldownTicks = fireCooldownTicks;
            fireCooldownCounter = fireCooldownTicks;

            HealthBar = new ProgressBar
            {
                Maximum = maxHealth,
                Minimum = 0,
                Value = maxHealth,
                Width = size.Width,
                Height = 10,
                Step = 10,
                Left = location.X,
                Top = location.Y + size.Height + 4
            };
        }

        public override void Move(int maxWidth, int maxHeight)
        {
            if (Keyboard.IsKeyPressed(Key.LeftArrow) || Keyboard.IsKeyPressed(Key.A))
            {
                Sprite.Left = Math.Max(10, Sprite.Left - Speed);
            }

            if (Keyboard.IsKeyPressed(Key.RightArrow) || Keyboard.IsKeyPressed(Key.D))
            {
                Sprite.Left = Math.Min(maxWidth - Sprite.Width - 10, Sprite.Left + Speed);
            }

            // Keep the health bar centered right below the player ship
            if (HealthBar != null)
            {
                HealthBar.Left = Sprite.Left;
                HealthBar.Top = Sprite.Bottom + 4;
            }
        }

        public override void Update(int maxWidth, int maxHeight)
        {
            base.Update(maxWidth, maxHeight);

            if (fireCooldownCounter < fireCooldownTicks)
            {
                fireCooldownCounter++;
            }
        }

        /// <summary>
        /// Checks whether the player wants to fire and cooldown has elapsed.
        /// </summary>
        public bool WantsToFire()
        {
            if (Keyboard.IsKeyPressed(Key.Space) && fireCooldownCounter >= fireCooldownTicks)
            {
                fireCooldownCounter = 0;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Spawns a player laser bullet from the top center of the ship.
        /// </summary>
        public Bullet CreateBullet(Image bulletImage)
        {
            int bulletWidth = 10;
            int bulletHeight = 28;
            Point location = new Point(
                Sprite.Left + (Sprite.Width / 2) - (bulletWidth / 2),
                Sprite.Top - bulletHeight
            );

            return new Bullet(bulletImage, location, new Size(bulletWidth, bulletHeight), speed: 18, isPlayerBullet: true, damage: 1);
        }

        public void TakeDamage(int amount)
        {
            Health = Math.Max(0, Health - amount);
            if (HealthBar != null)
            {
                HealthBar.Value = Health;
            }

            if (Health <= 0)
            {
                IsActive = false;
            }
        }

        public override void Destroy(Control.ControlCollection controls)
        {
            base.Destroy(controls);

            if (HealthBar != null)
            {
                if (controls != null && controls.Contains(HealthBar))
                {
                    controls.Remove(HealthBar);
                }
                HealthBar.Dispose();
                HealthBar = null;
            }
        }
    }
}
