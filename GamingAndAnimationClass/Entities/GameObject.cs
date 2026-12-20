using System.Drawing;
using System.Windows.Forms;
using GamingAndAnimationClass.Interfaces;

namespace GamingAndAnimationClass.Entities
{
    /// <summary>
    /// Base class for all visible objects in the space shooter game.
    /// </summary>
    public abstract class GameObject : IMovable, ICollidable
    {
        public PictureBox Sprite { get; protected set; }
        public int Speed { get; set; }
        public bool IsActive { get; set; }

        protected GameObject(Image image, Point location, Size size, int speed)
        {
            Speed = speed;
            IsActive = true;

            Sprite = new PictureBox
            {
                Image = image,
                Location = location,
                Size = size,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent
            };
        }

        /// <summary>
        /// Updates the game object on each timer tick.
        /// </summary>
        public virtual void Update(int maxWidth, int maxHeight)
        {
            if (!IsActive) return;
            Move(maxWidth, maxHeight);
        }

        /// <summary>
        /// Moves the object according to its specific behavior.
        /// </summary>
        public abstract void Move(int maxWidth, int maxHeight);

        /// <summary>
        /// Returns the bounding rectangle used for collision detection.
        /// </summary>
        public virtual Rectangle GetBounds()
        {
            return Sprite.Bounds;
        }

        /// <summary>
        /// Deactivates and removes the object's PictureBox from the form.
        /// </summary>
        public virtual void Destroy(Control.ControlCollection controls)
        {
            IsActive = false;

            if (Sprite != null)
            {
                if (controls != null && controls.Contains(Sprite))
                {
                    controls.Remove(Sprite);
                }
                Sprite.Dispose();
                Sprite = null;
            }
        }
    }
}
