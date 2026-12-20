using System.Drawing;

namespace GamingAndAnimationClass.Entities
{
    /// <summary>
    /// Represents a laser bullet fired by either the player or an enemy.
    /// </summary>
    public class Bullet : GameObject
    {
        public bool IsPlayerBullet { get; private set; }
        public int Damage { get; private set; }

        public Bullet(Image image, Point location, Size size, int speed, bool isPlayerBullet, int damage)
            : base(image, location, size, speed)
        {
            IsPlayerBullet = isPlayerBullet;
            Damage = damage;
        }

        public override void Move(int maxWidth, int maxHeight)
        {
            if (IsPlayerBullet)
            {
                // Player lasers travel upward
                Sprite.Top -= Speed;
                if (Sprite.Bottom < 0)
                {
                    IsActive = false;
                }
            }
            else
            {
                // Enemy lasers travel downward
                Sprite.Top += Speed;
                if (Sprite.Top > maxHeight)
                {
                    IsActive = false;
                }
            }
        }
    }
}
