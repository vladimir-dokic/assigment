using System;

namespace Assignment.Models
{
    public class ToDoItem
    {
        public const int MinPriority = 1;
        public const int MaxPriority = 3;

        public ToDoItem(string name, int priority)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.", nameof(name));

            if (priority < MinPriority || priority > MaxPriority)
                throw new ArgumentOutOfRangeException(nameof(priority), "Priority must be 1, 2 or 3.");

            Name = name;
            Priority = priority;
        }

        public string Name { get; }

        public int Priority { get; }
    }
}
