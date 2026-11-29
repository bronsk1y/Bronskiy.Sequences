using System;

namespace Bronskiy.Sequences.Core
{
    internal static class Validators
    {
        internal static void ThrowIfRangeFromEnd(Range range)
        {
            if (range.Start.IsFromEnd || range.End.IsFromEnd)
            {
                throw new ArgumentException("Indices counted from the end are not supported.", nameof(range));
            }
        }

        internal static void ThrowIfIndicesOverflow(int start, int count, int step)
        {
            if (count == 0)
            {
                return;
            }

            long last = start + (long)(count - 1) * step;
            if (last > int.MaxValue || last < int.MinValue)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "The generated indices exceed the range of System.Int32.");
            }
        }
    }
}
