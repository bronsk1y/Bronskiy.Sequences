# Contributing

Thanks for choosing Bronskiy.Sequences! There are many ways to contribute, the main ones being submitting bug reports and feature requests or writing code.

## Scope of Contributions

By contributing to Bronskiy.Sequences, you state that your contribution meets the requirements of the scope below:

| In scope | Out of scope |
| :--- | :--- |
| Bug fixes and improvements | Unnecessary code changes (with no effect on behavior, performance or documentation) |
| Performance and memory usage optimizations | External NuGet dependencies (with no use cases in the current architecture) and heavy code additions |
| XML documentation clarifications and enhancements | Inaccurate or misleading wording and information |
| Sequence generation and related algorithms | Algorithms unrelated to sequence generation |
| Unit tests and benchmarks | Tests that do not verify the library's behavior |
| README, usage examples and documentation clarifications | Documentation unrelated to the library |
| Build, CI and project configuration improvements | Changes that break supported build environments |
| Public API additions that follow the existing design | Breaking changes without prior discussion |

## How to report a bug

To report a bug, please use the template below:

````markdown
### Description

A clear and concise description of the bug.

### Steps to Reproduce

Provide a minimal code sample that reproduces the issue:

```csharp
// Your code here
```

### Expected Behavior

A description of what you expected to happen.

### Actual Behavior

A description of what actually happened (include exception messages and stack traces, if any).

### Environment

- Bronskiy.Sequences version:
- .NET version:
- Operating system:

### Additional Context

Any other information that may help (related issues, possible cause, suggested fix).
````

## Pull Requests

To open a pull request, follow the steps below:

1. Fork the repository and create a new branch from `master` with a name relevant to your changes.
2. Ensure your code meets the technical requirements of the package (targeting **.NET 8.0 or higher**) and follows the structure of the existing codebase (including the XML documentation).
3. Before opening a pull request, make sure to test your additions using unit tests.
4. Submit your pull request against `master` and describe the changes that were made.

## Code of Conduct
   
