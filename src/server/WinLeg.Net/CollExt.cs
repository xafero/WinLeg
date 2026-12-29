using System.Collections.Generic;

namespace WinLeg.Net
{
    public static class CollExt
    {
        public static bool TryDequeue<T>(Queue<T> queue, out T value)
        {
            if (queue.Count >= 1)
            {
                value = queue.Dequeue();
                return true;
            }
            value = default;
            return false;
        }
    }
}