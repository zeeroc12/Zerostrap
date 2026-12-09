using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zerostrap.Utility
{
    internal sealed class FixedSizeList<T>(int size) : List<T>
    {
        public int MaxSize { get; } = size;

        public new void Add(T item)
        {
            if (Count >= MaxSize)
                RemoveAt(Count - 1);
            base.Add(item);
        }
    }
}
