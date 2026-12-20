using System;

namespace GamingAndAnimationClass.Interfaces
{
    /// <summary>
    /// Interface for any game object that can move on the screen.
    /// </summary>
    public interface IMovable
    {
        int Speed { get; set; }
        void Move(int maxWidth, int maxHeight);
    }
}
