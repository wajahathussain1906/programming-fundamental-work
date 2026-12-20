using System.Drawing;

namespace GamingAndAnimationClass.Interfaces
{
    /// <summary>
    /// Interface for any game object that participates in collision detection.
    /// </summary>
    public interface ICollidable
    {
        bool IsActive { get; set; }
        Rectangle GetBounds();
    }
}
