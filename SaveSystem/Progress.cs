using System.Collections.Generic;

namespace Gameplay
{
    public static class Progress
    {
        // Convert old zero-based positions to stable level IDs before inserting levels.
        public static HashSet<string> Migrate(string[] oldOrder, IEnumerable<int> completed)
        {
            var ids = new HashSet<string>();
            foreach (int index in completed)
                if (index >= 0 && index < oldOrder.Length) ids.Add(oldOrder[index]);
            return ids;
        }
    }
}
