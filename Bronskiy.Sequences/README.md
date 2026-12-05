## About

This library provides a generator that generates lazily evaluated sequences from functions. This library targets **.NET 8 and higher**.

## Key Features

- Generate values with or without passing an index to the factory function.
- Generate values for a specified count, starting index, or `Range`.
- Repeat a value a specified number of times.
- Generate values by iterating from a seed with or without an index.
- Generate values while a condition remains true.

## How to Use

### Generate values from indices

Generate values for indices in a range:

```csharp
IEnumerable<int> squares = Sequence<int>.Generate(new Range(0, 5), index => index * index);
// 0, 1, 4, 9, 16
```

### Generate values without indices

```csharp
IEnumerable<Guid> ids = Sequence<Guid>.Generate(3, Guid.NewGuid);
// 3 generated GUIDs
```

### Generate a specified number of values from a starting index

Generate values with a positive or negative step:

```csharp
IEnumerable<int> oddNumbers = Sequence<int>.Generate(1, 5, 2, index => index);
// 1, 3, 5, 7, 9
```

### Repeat a value

```csharp
IEnumerable<string> values = Sequence<string>.Repeat(3, "Hello");
// "Hello" repeated 3 times
```

### Iterate from a seed

Generate a fixed number of values where each element is computed from the preceding one:

```csharp
IEnumerable<int> powersOfTwo = Sequence<int>.Iterate(5, 1, value => value * 2);
// 1, 2, 4, 8, 16
```

### Iterate from a seed with an index

Generate values using both the preceding value and its index:

```csharp
IEnumerable<int> sequence = Sequence<int>.Iterate(5, 1, (index, value) => value + index);
// 1, 2, 4, 7, 11
```

### Iterate while a condition is true

Continue generating values until the condition becomes false:

```csharp
IEnumerable<int> sequence = Sequence<int>.Iterate(2, value => value <= 11, value => value + 3);
// 2, 5, 8, 11
```

## Main Types

The main type is:

- **`Sequence<T>`**

## Feedback & Contributing

You can report a bug or contribute at [the GitHub repository](https://github.com/bronsk1y/Bronskiy.Sequences).
