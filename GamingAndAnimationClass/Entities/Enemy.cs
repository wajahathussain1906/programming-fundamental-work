using System;
using System.Drawing;

namespace GamingAndAnimationClass.Entities
{
    /// <summary>
    /// Represents an enemy spacecraft that patrols horizontally and fires downward.
    /// </summary>
    public class Enemy : GameObject
    {
        public int Health { get; private set; }
        public int MaxHealth { get; private set; }
        public int ScoreValue { get; private set; }
        public bool MovingRight { get; private set; }

        private int fireTimer;
        private readonly int fireInterval;

        public Enemy(Image image, Point location, Size size, int speed, int health, int fireInterval, int initialFireOffset, bool startMovingRight, int scoreValue = 20)
            : base(image, location, size, speed)
        {
            MaxHealth = health;
            Health = health;
            this.fireInterval = fireInterval;
            fireTimer = initialFireOffset;
            MovingRight = startMovingRight;
            ScoreValue = scoreValue;
        }

        public override void Move(int maxWidth, int maxHeight)
        {
            if (MovingRight)
            {
                Sprite.Left += Speed;
                if (Sprite.Right >= maxWidth - 10)
                {
                    MovingRight = false;
                }
            }
            else
            {
                Sprite.Left -= Speed;
                if (Sprite.Left <= 10)
                {
                    MovingRight = true;
                }
            }
        }

        public override void Update(int maxWidth, int maxHeight)
        {
            base.Update(maxWidth, maxHeight);
            if (IsActive)
            {
                fireTimer++;
            }
        }

        public bool ShouldFire()
        {
            if (!IsActive) return false;

            if (fireTimer >= fireInterval)
            {
                fireTimer = 0;
                return true;
            }
            return false;
        }

        public Bullet CreateBullet(Image bulletImage, int bulletSpeed, int damage)
        {
            int bulletWidth = 10;
            int bulletHeight = 26;
            Point location = new Point(
                Sprite.Left + (Sprite.Width / 2) - (bulletWidth / 2),
                Sprite.Bottom
            );

            return new Bullet(bulletImage, location, new Size(bulletWidth, bulletHeight), bulletSpeed, isPlayerBullet: false, damage: damage);
        }

        public void TakeDamage(int amount)
        {
            Health = Math.Max(0, Health - amount);
            if (Health <= 0)
            {
                IsActive = false;
            }
        }
    }
}
