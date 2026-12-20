using System.Drawing;

namespace GamingAndAnimationClass.Entities
{
    /// <summary>
    /// Represents a falling meteoroid obstacle that awards points when destroyed.
    /// </summary>
    public class Meteor : GameObject
    {
        public int Damage { get; private set; }
        public int ScoreValue { get; private set; }

        public Meteor(Image image, Point location, Size size, int speed, int damage, int scoreValue = 5)
            : base(image, location, size, speed)
        {
            Damage = damage;
            ScoreValue = scoreValue;
        }

        public override void Move(int maxWidth, int maxHeight)
        {
            Sprite.Top += Speed;
            if (Sprite.Top > maxHeight)
            {
                IsActive = false;
            }
        }
    }
}
