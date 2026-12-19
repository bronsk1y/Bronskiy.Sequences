using Bronskiy.Sequences.Core;
using System;
using System.Collections.Generic;

namespace Bronskiy.Sequences
{
    /// <summary>
    /// Generates sequences of values using automatic type inference.
    /// </summary>
    public static class Sequence
    {
        /// <summary>
        /// Generates a sequence of the specified length by invoking a function for each element.
        /// </summary>
        /// <param name="count">The number of elements in the sequence.</param>
        /// <param name="func">The function that creates each element's value.</param>
        /// <returns>A lazily evaluated sequence containing <paramref name="count"/> elements.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is less than zero.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Generate<T>(int count, Func<T> func)
        {
            return Sequence<T>.Generate(count, func);
        }

        /// <summary>
        /// Generates a sequence of the specified length, passing each element's index to the function.
        /// </summary>
        /// <param name="count">The number of elements in the sequence.</param>
        /// <param name="func">The function that creates a value from an element's index; indices start at zero.</param>
        /// <returns>A lazily evaluated sequence containing <paramref name="count"/> elements.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is less than zero.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Generate<T>(int count, Func<int, T> func)
        {
            return Sequence<T>.Generate(count, func);
        }

        /// <summary>
        /// Generates a sequence by computing values for indices in the specified range.
        /// </summary>
        /// <param name="range">The range of indices to generate values for. The start is inclusive and the end is exclusive. If the start is less than the end, the indices increase by one; if the start is greater than the end, they decrease by one. Endpoints are treated as absolute zero-based indices; indices counted from the end (<c>^n</c>) are not supported.</param>
        /// <param name="func">The function that creates a value from an index.</param>
        /// <returns>A lazily evaluated sequence; it is empty if the range's start value is equal to its end value.</returns>
        /// <exception cref="ArgumentException">An endpoint of <paramref name="range"/> is counted from the end.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Generate<T>(Range range, Func<int, T> func)
        {
            return Sequence<T>.Generate(range, func);
        }

        /// <summary>
        /// Generates a sequence by computing values for indices in the specified range using the given step.
        /// </summary>
        /// <param name="range">The range of indices to generate values for. The start is inclusive and the end is exclusive; endpoints are treated as absolute zero-based indices, and indices counted from the end (<c>^n</c>) are not supported.</param>
        /// <param name="step">The increment between indices. A positive step generates increasing indices; a negative step generates decreasing indices.</param>
        /// <param name="func">The function that creates a value from an index.</param>
        /// <returns>A lazily evaluated sequence; it is empty if the step moves away from the range's end.</returns>
        /// <exception cref="ArgumentException">An endpoint of <paramref name="range"/> is counted from the end.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="step"/> is zero.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Generate<T>(Range range, int step, Func<int, T> func)
        {
            return Sequence<T>.Generate(range, step, func);
        }

        /// <summary>
        /// Generates a sequence of <paramref name="count"/> elements by computing values for sequential indices starting from <paramref name="start"/>.
        /// </summary>
        /// <param name="start">The value of the first integer index in the sequence.</param>
        /// <param name="count">The number of sequential values to generate.</param>
        /// <param name="func">The function that creates a value from an index.</param>
        /// <returns>A lazily evaluated sequence containing <paramref name="count"/> elements; it is empty if <paramref name="count"/> is zero.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> or <paramref name="count"/> is less than zero, or the last index exceeds <see cref="int.MaxValue"/>.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Generate<T>(int start, int count, Func<int, T> func)
        {
            return Sequence<T>.Generate(start, count, func);
        }

        /// <summary>
        /// Generates a sequence of values for a specified number of indices, starting at <paramref name="start"/> and advancing by <paramref name="step"/>.
        /// </summary>
        /// <param name="start">The value of the first integer index in the sequence.</param>
        /// <param name="count">The number of values to generate.</param>
        /// <param name="step">The increment between indices; may be positive or negative, but not zero.</param>
        /// <param name="func">The function that creates a value from an index.</param>
        /// <returns>A lazily evaluated sequence containing <paramref name="count"/> elements; it is empty if <paramref name="count"/> is zero.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> or <paramref name="count"/> is less than zero, <paramref name="step"/> is zero, or the last index is outside the range of <see cref="int"/>.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Generate<T>(int start, int count, int step, Func<int, T> func)
        {
            return Sequence<T>.Generate(start, count, step, func);
        }

        /// <summary>
        /// Generates a sequence that contains one repeated value of type <typeparamref name="T"/>.
        /// </summary>
        /// <param name="count">The number of times to repeat the value in the generated sequence.</param>
        /// <param name="value">The value to be repeated.</param>
        /// <returns>A lazily evaluated sequence; empty if <paramref name="count"/> is zero.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is less than zero.</exception>
        public static IEnumerable<T> Repeat<T>(int count, T value)
        {
            return Sequence<T>.Repeat(count, value);
        }

        /// <summary>
        /// Generates a sequence of the specified length in which each element is computed from the preceding one.
        /// </summary>
        /// <param name="count">The number of elements in the sequence.</param>
        /// <param name="seed">The first element of the sequence.</param>
        /// <param name="next">The function that computes an element from the preceding element.</param>
        /// <returns>A lazily evaluated sequence containing <paramref name="count"/> elements; <paramref name="next"/> is invoked at most <c>count - 1</c> times.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is less than zero.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="next"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Iterate<T>(int count, T seed, Func<T, T> next)
        {
            return Sequence<T>.Iterate(count, seed, next);
        }

        /// <summary>
        /// Generates a sequence of the specified length in which each element is computed from the preceding one and its index.
        /// </summary>
        /// <param name="count">The number of elements in the sequence.</param>
        /// <param name="seed">The first element of the sequence.</param>
        /// <param name="next">
        /// The function that computes an element from the preceding element and its zero-based index.
        /// </param>
        /// <returns>
        /// A lazily evaluated sequence containing <paramref name="count"/> elements;
        /// <paramref name="next"/> is invoked at most <c>count - 1</c> times.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is less than zero.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="next"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Iterate<T>(int count, T seed, Func<int, T, T> next)
        {
            return Sequence<T>.Iterate(count, seed, next);
        }


        /// <summary>
        /// Generates a sequence starting with <paramref name="seed"/> and continues while
        /// <paramref name="condition"/> returns <see langword="true"/>.
        /// </summary>
        /// <param name="seed">The first element of the sequence.</param>
        /// <param name="condition">
        /// A function that determines whether the current element is included in the sequence.
        /// It is evaluated for each element; when it returns <see langword="false"/>, enumeration ends.
        /// </param>
        /// <param name="next">The function that computes the next element from the current element.</param>
        /// <returns>A lazily evaluated sequence containing elements while <paramref name="condition"/> returns <see langword="true"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="condition"/> or <paramref name="next"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Iterate<T>(T seed, Func<T, bool> condition, Func<T, T> next)
        {
            return Sequence<T>.Iterate(seed, condition, next);
        }
    }

    /// <summary>
    /// Generates sequences of values of type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type of the sequence elements.</typeparam>
    public static class Sequence<T>
    {
        /// <summary>
        /// Generates a sequence of the specified length by invoking a function for each element.
        /// </summary>
        /// <param name="count">The number of elements in the sequence.</param>
        /// <param name="func">The function that creates each element's value.</param>
        /// <returns>A lazily evaluated sequence containing <paramref name="count"/> elements.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is less than zero.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Generate(int count, Func<T> func)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            ArgumentNullException.ThrowIfNull(func);

            var result = Methods<T>.Enumerate(count, func);
            return result;
        }

        /// <summary>
        /// Generates a sequence of the specified length, passing each element's index to the function.
        /// </summary>
        /// <param name="count">The number of elements in the sequence.</param>
        /// <param name="func">The function that creates a value from an element's index; indices start at zero.</param>
        /// <returns>A lazily evaluated sequence containing <paramref name="count"/> elements.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is less than zero.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Generate(int count, Func<int, T> func)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            ArgumentNullException.ThrowIfNull(func);

            var result = Methods<T>.Enumerate(count, func);
            return result;
        }

        /// <summary>
        /// Generates a sequence by computing values for indices in the specified range.
        /// </summary>
        /// <param name="range">The range of indices to generate values for. The start is inclusive and the end is exclusive. If the start is less than the end, the indices increase by one; if the start is greater than the end, they decrease by one. Endpoints are treated as absolute zero-based indices; indices counted from the end (<c>^n</c>) are not supported.</param>
        /// <param name="func">The function that creates a value from an index.</param>
        /// <returns>A lazily evaluated sequence; it is empty if the range's start value is equal to its end value.</returns>
        /// <exception cref="ArgumentException">An endpoint of <paramref name="range"/> is counted from the end.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Generate(Range range, Func<int, T> func)
        {
            Validators.ThrowIfRangeFromEnd(range);
            ArgumentNullException.ThrowIfNull(func);

            var result = Methods<T>.Enumerate(range, func);
            return result;
        }

        /// <summary>
        /// Generates a sequence by computing values for indices in the specified range using the given step.
        /// </summary>
        /// <param name="range">The range of indices to generate values for. The start is inclusive and the end is exclusive; endpoints are treated as absolute zero-based indices, and indices counted from the end (<c>^n</c>) are not supported.</param>
        /// <param name="step">The increment between indices. A positive step generates increasing indices; a negative step generates decreasing indices.</param>
        /// <param name="func">The function that creates a value from an index.</param>
        /// <returns>A lazily evaluated sequence; it is empty if the step moves away from the range's end.</returns>
        /// <exception cref="ArgumentException">An endpoint of <paramref name="range"/> is counted from the end.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="step"/> is zero.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Generate(Range range, int step, Func<int, T> func)
        {
            Validators.ThrowIfRangeFromEnd(range);
            ArgumentOutOfRangeException.ThrowIfZero(step);
            ArgumentNullException.ThrowIfNull(func);

            var result = Methods<T>.Enumerate(range, step, func);
            return result;
        }

        /// <summary>
        /// Generates a sequence of <paramref name="count"/> elements by computing values for sequential indices starting from <paramref name="start"/>.
        /// </summary>
        /// <param name="start">The value of the first integer index in the sequence.</param>
        /// <param name="count">The number of sequential values to generate.</param>
        /// <param name="func">The function that creates a value from an index.</param>
        /// <returns>A lazily evaluated sequence containing <paramref name="count"/> elements; it is empty if <paramref name="count"/> is zero.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> or <paramref name="count"/> is less than zero, or the last index exceeds <see cref="int.MaxValue"/>.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Generate(int start, int count, Func<int, T> func)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(start);
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            ArgumentNullException.ThrowIfNull(func);
            Validators.ThrowIfIndicesOverflow(start, count, 1);

            var result = Methods<T>.Enumerate(start, count, func);
            return result;
        }

        /// <summary>
        /// Generates a sequence of values for a specified number of indices, starting at <paramref name="start"/> and advancing by <paramref name="step"/>.
        /// </summary>
        /// <param name="start">The value of the first integer index in the sequence.</param>
        /// <param name="count">The number of values to generate.</param>
        /// <param name="step">The increment between indices; may be positive or negative, but not zero.</param>
        /// <param name="func">The function that creates a value from an index.</param>
        /// <returns>A lazily evaluated sequence containing <paramref name="count"/> elements; it is empty if <paramref name="count"/> is zero.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> or <paramref name="count"/> is less than zero, <paramref name="step"/> is zero, or the last index is outside the range of <see cref="int"/>.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Generate(int start, int count, int step, Func<int, T> func)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(start);
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            ArgumentOutOfRangeException.ThrowIfZero(step);
            ArgumentNullException.ThrowIfNull(func);
            Validators.ThrowIfIndicesOverflow(start, count, step);

            var result = Methods<T>.Enumerate(start, count, step, func);
            return result;
        }

        /// <summary>
        /// Generates a sequence that contains one repeated value of type <typeparamref name="T"/>.
        /// </summary>
        /// <param name="count">The number of times to repeat the value in the generated sequence.</param>
        /// <param name="value">The value to be repeated.</param>
        /// <returns>A lazily evaluated sequence; empty if <paramref name="count"/> is zero.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is less than zero.</exception>
        public static IEnumerable<T> Repeat(int count, T value)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);

            var result = Methods<T>.Enumerate(count, value);
            return result;
        }

        /// <summary>
        /// Generates a sequence of the specified length in which each element is computed from the preceding one.
        /// </summary>
        /// <param name="count">The number of elements in the sequence.</param>
        /// <param name="seed">The first element of the sequence.</param>
        /// <param name="next">The function that computes an element from the preceding element.</param>
        /// <returns>A lazily evaluated sequence containing <paramref name="count"/> elements; <paramref name="next"/> is invoked at most <c>count - 1</c> times.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is less than zero.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="next"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Iterate(int count, T seed, Func<T, T> next)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            ArgumentNullException.ThrowIfNull(next);

            var result = Methods<T>.EnumerateIterate(count, seed, next);
            return result;
        }

        /// <summary>
        /// Generates a sequence of the specified length in which each element is computed from the preceding one and its index.
        /// </summary>
        /// <param name="count">The number of elements in the sequence.</param>
        /// <param name="seed">The first element of the sequence.</param>
        /// <param name="next">
        /// The function that computes an element from the preceding element and its zero-based index.
        /// </param>
        /// <returns>
        /// A lazily evaluated sequence containing <paramref name="count"/> elements;
        /// <paramref name="next"/> is invoked at most <c>count - 1</c> times.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is less than zero.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="next"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Iterate(int count, T seed, Func<int, T, T> next)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            ArgumentNullException.ThrowIfNull(next);

            var result = Methods<T>.EnumerateIterate(count, seed, next);
            return result;
        }


        /// <summary>
        /// Generates a sequence starting with <paramref name="seed"/> and continues while
        /// <paramref name="condition"/> returns <see langword="true"/>.
        /// </summary>
        /// <param name="seed">The first element of the sequence.</param>
        /// <param name="condition">
        /// A function that determines whether the current element is included in the sequence.
        /// It is evaluated for each element; when it returns <see langword="false"/>, enumeration ends.
        /// </param>
        /// <param name="func">The function that computes the next element from the current element.</param>
        /// <returns>A lazily evaluated sequence containing elements while <paramref name="condition"/> returns <see langword="true"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="condition"/> or <paramref name="func"/> is <see langword="null"/>.</exception>
        public static IEnumerable<T> Iterate(T seed, Func<T, bool> condition, Func<T, T> func)
        {
            ArgumentNullException.ThrowIfNull(func);
            ArgumentNullException.ThrowIfNull(condition);

            var result = Methods<T>.EnumerateIterate(seed, condition, func);
            return result;
        }
    }
}