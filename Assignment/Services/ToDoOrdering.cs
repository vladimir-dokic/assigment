using System;
using System.Collections.Generic;
using Assignment.Models;

namespace Assignment.Services
{
    public static class ToDoOrdering
    {
        /// <summary>
        /// Index at which an item with the given priority has to be inserted into a list that is already
        /// ordered by priority: right after the last item whose priority is the same or higher (lower number).
        /// That is "after the last item of the same priority and before the first of the next one";
        /// priority 3 therefore ends up at the end, and items of equal priority keep their submit order.
        /// </summary>
        public static int GetInsertIndex(IReadOnlyList<ToDoItem> items, int priority)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));

            int index = items.Count;
            while (index > 0 && items[index - 1].Priority > priority)
                index--;

            return index;
        }
    }
}
