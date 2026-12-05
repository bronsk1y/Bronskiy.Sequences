using System;
using System.Collections.Generic;

namespace Bronskiy.Sequences.Core
{
    internal static class Methods<T>
    {
        internal static IEnumerable<T> Enumerate(int count, T value)
        {
            for (int i = 0; i < count; i++)
            {
                yield return value;
            }
        }

        internal static IEnumerable<T> Enumerate(int count, Func<T> func)
        {
            for (int i = 0; i < count; i++)
            {
                yield return func();
            }
        }

        internal static IEnumerable<T> Enumerate(int count, Func<int, T> func)
        {
            for (int i = 0; i < count; i++)
            {
                yield return func(i);
            }
        }

        internal static IEnumerable<T> Enumerate(Range range, Func<int, T> func)
        {
            int start = range.Start.Value;
            int end = range.End.Value;

            if (start < end)
            {
                for (int i = start; i < end; i++)
                {
                    yield return func(i);
                }
            }
            else
            {
                for (int i = start; i > end; i--)
                {
                    yield return func(i);
                }
            }
        }

        internal static IEnumerable<T> Enumerate(Range range, int step, Func<int, T> func)
        {
            long start = range.Start.Value;
            long end = range.End.Value;

            if (step > 0)
            {
                for (long i = start; i < end; i += step)
                {
                    yield return func((int)i);
                }
            }
            else
            {
                for (long i = start; i > end; i += step)
                {
                    yield return func((int)i);
                }
            }
        }

        internal static IEnumerable<T> Enumerate(int start, int count, Func<int, T> func)
        {
            for (int i = 0; i < count; i++)
            {
                yield return func(i + start);
            }
        }

        internal static IEnumerable<T> Enumerate(int start, int count, int step, Func<int, T> func)
        {
            for (int i = 0; i < count; i++)
            {
                long value = start + (long)i * step;
                yield return func((int)value);
            }
        }

        internal static IEnumerable<T> EnumerateIterate(int count, T seed, Func<T, T> next)
        {
            if (count == 0)
            {
                yield break;
            }

            T current = seed;
            yield return current;

            for (int i = 1; i < count; i++)
            {
                current = next(current);
                yield return current;
            }
        }

        internal static IEnumerable<T> EnumerateIterate(int count, T seed, Func<int, T, T> next)
        {
            if (count == 0)
            {
                yield break;
            }

            T current = seed;
            yield return current;

            for (int i = 1; i < count; i++)
            { 
                current = next(i - 1, current);
                yield return current;
            }
        }

        internal static IEnumerable<T> EnumerateIterate(T seed, Func<T, bool> condition, Func<T, T> func)
        {
            for (T current = seed; condition(current); current = func(current))
            {
                yield return current;
            }
        }
    }
}
