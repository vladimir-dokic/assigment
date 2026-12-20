using System;
using System.Windows.Media;

namespace Assignment.Services
{
    /// <summary>Maps a To-Do priority to its colour: 1 = red, 2 = yellow, 3 = green.</summary>
    public static class PriorityColors
    {
        public static Brush GetBrush(int priority)
        {
            switch (priority)
            {
                case 1: return Brushes.Red;
                case 2: return Brushes.Yellow;
                case 3: return Brushes.Green;
                default:
                    throw new ArgumentOutOfRangeException(nameof(priority), "Priority must be 1, 2 or 3.");
            }
        }
    }
}
